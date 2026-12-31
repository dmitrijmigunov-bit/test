using System;
using System.Threading.Tasks;
using UnityEngine;
using L2UnityClient.Gameplay;
using L2UnityClient.World;
#if ENABLE_PICO_XR_SDK
using ByteDance.PICO.XR;
#endif

namespace L2UnityClient.Spatial
{
    /// <summary>
    /// Bridges L2 world coordinates to PICO spatial features:
    /// spatial anchors (<see cref="PXR_MixedReality"/> / <see cref="PXR_SpatialAnchor"/>),
    /// hand tracking (<see cref="PXR_HandTracking"/>) and the guardian boundary
    /// (<see cref="PXR_Boundary"/>). The PXR_* calls are compiled only when the
    /// ENABLE_PICO_XR_SDK define (set for the Android build target) is active.
    /// </summary>
    public sealed class PicoSpatialBridge : MonoBehaviour
    {
        [SerializeField] private L2PacketDispatcher dispatcher;
        [SerializeField] private Transform xrOriginRoot;
        [SerializeField] private float tableScale = 0.05f;

#if ENABLE_PICO_XR_SDK
        [SerializeField] private PXR_SpatialAnchor spatialAnchor;

        private ulong anchorHandle;
        private Guid anchorUuid;
#endif

        public event Action<int, Vector3> OnEntityAnchored;

#if ENABLE_PICO_XR_SDK
        /// <summary>Handle of the last PICO spatial anchor created by this bridge.</summary>
        public ulong SpatialAnchorHandle => anchorHandle;

        /// <summary>UUID of the last PICO spatial anchor created by this bridge.</summary>
        public Guid SpatialAnchorUuid => anchorUuid;
#endif

        public Vector3 ProjectWorldToSpatialAnchor(int l2X, int l2Y, int l2Z)
        {
            Vector3 unityPos = L2CoordinateConverter.L2ToUnity(l2X, l2Y, l2Z);
            Vector3 scaled = unityPos * tableScale;
            Vector3 projected = xrOriginRoot != null ? xrOriginRoot.TransformPoint(scaled) : scaled;
#if ENABLE_PICO_XR_SDK
            // Once a PICO spatial anchor exists, re-project the table-scaled L2
            // coordinate into the anchor's local frame instead of the raw origin.
            if (spatialAnchor != null && spatialAnchor.Created)
            {
                return spatialAnchor.transform.position
                     + spatialAnchor.transform.rotation * scaled;
            }
#endif
            return projected;
        }

        public void FocusCurrentTarget()
        {
            if (dispatcher == null || dispatcher.CurrentTargetObjectId == 0) return;
            OnEntityAnchored?.Invoke(dispatcher.CurrentTargetObjectId, transform.position);
        }

#if ENABLE_PICO_XR_SDK
        /// <summary>
        /// Creates a PICO spatial anchor at the current bridge pose via
        /// <see cref="PXR_MixedReality.CreateSpatialAnchorAsync(Vector3, Quaternion, System.Threading.CancellationToken)"/>
        /// and stores its handle and UUID.
        /// </summary>
        public async Task<bool> CreateSpatialAnchorAsync()
        {
            var (result, handle, uuid) = await PXR_MixedReality.CreateSpatialAnchorAsync(
                transform.position, transform.rotation);
            if (result != PxrResult.SUCCESS) return false;

            anchorHandle = handle;
            anchorUuid = uuid;
            if (spatialAnchor == null)
            {
                spatialAnchor = gameObject.AddComponent<PXR_SpatialAnchor>();
            }
            spatialAnchor.anchorHandle = handle;
            spatialAnchor.anchorUuid = uuid;
            spatialAnchor.Created = true;
            return true;
        }

        /// <summary>
        /// Reads the current joint state for one hand from PICO hand tracking.
        /// Returns <c>false</c> when hand tracking is unavailable or inactive.
        /// </summary>
        public bool TryGetHandJoints(HandType hand, out HandJointLocations jointLocations)
        {
            jointLocations = default;
            if (!PXR_HandTracking.GetJointLocations(hand, ref jointLocations)) return false;
            return jointLocations.isActive != 0U;
        }

        /// <summary>
        /// True when the PICO guardian boundary is configured and the active input
        /// device is hand tracking.
        /// </summary>
        public bool IsSpatialReady =>
            PXR_Boundary.GetConfigured() &&
            PXR_HandTracking.GetActiveInputDevice() == ActiveInputDevice.HandTrackingActive;

        /// <summary>Dimensions of the PICO guardian play area, in meters.</summary>
        public Vector3 GetPlayAreaDimensions() =>
            PXR_Boundary.GetDimensions(BoundaryType.PlayArea);
#endif
    }
}
