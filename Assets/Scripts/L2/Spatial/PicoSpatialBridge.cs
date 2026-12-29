using System;
using UnityEngine;
using L2UnityClient.Gameplay;
using L2UnityClient.World;

namespace L2UnityClient.Spatial
{
    public sealed class PicoSpatialBridge : MonoBehaviour
    {
        [SerializeField] private L2PacketDispatcher dispatcher;
        [SerializeField] private Transform xrOriginRoot;
        [SerializeField] private float tableScale = 0.05f;

        public event Action<int, Vector3> OnEntityAnchored;

        public Vector3 ProjectWorldToSpatialAnchor(int l2X, int l2Y, int l2Z)
        {
            Vector3 unityPos = L2CoordinateConverter.L2ToUnity(l2X, l2Y, l2Z);
            Vector3 scaled = unityPos * tableScale;
            return xrOriginRoot != null ? xrOriginRoot.TransformPoint(scaled) : scaled;
        }

        public void FocusCurrentTarget()
        {
            if (dispatcher == null || dispatcher.CurrentTargetObjectId == 0) return;
            OnEntityAnchored?.Invoke(dispatcher.CurrentTargetObjectId, transform.position);
        }
    }
}
