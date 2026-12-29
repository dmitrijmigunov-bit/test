using System.Threading.Tasks;
using L2UnityClient.Network;
using UnityEngine;

namespace L2UnityClient.World
{
    public static class L2CoordinateConverter
    {
        public const float UnitsPerMeter = 100f;

        public static Vector3 L2ToUnity(int x, int y, int z) =>
            new Vector3(x / UnitsPerMeter, z / UnitsPerMeter, y / UnitsPerMeter);

        public static (int x, int y, int z) UnityToL2(Vector3 pos) => (
            Mathf.RoundToInt(pos.x * UnitsPerMeter),
            Mathf.RoundToInt(pos.z * UnitsPerMeter),
            Mathf.RoundToInt(pos.y * UnitsPerMeter)
        );
    }

    public sealed class L2MovementSender : MonoBehaviour
    {
        [SerializeField] private L2TcpClient tcpClient;
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private Camera worldCamera;

        private void Awake()
        {
            if (worldCamera == null) worldCamera = Camera.main;
        }

        private void Update()
        {
            if (!Input.GetMouseButtonDown(1) || worldCamera == null || tcpClient == null) return;
            Ray ray = worldCamera.ScreenPointToRay(Input.mousePosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, 250f, groundMask)) return;
            _ = SendMoveToAsync(hit.point, transform.position);
        }

        public async Task SendMoveToAsync(Vector3 targetPos, Vector3 originPos)
        {
            var (tx, ty, tz) = L2CoordinateConverter.UnityToL2(targetPos);
            var (ox, oy, oz) = L2CoordinateConverter.UnityToL2(originPos);

            var writer = new L2PacketWriter();
            writer.WriteByte(0x01);
            writer.WriteInt32(tx);
            writer.WriteInt32(ty);
            writer.WriteInt32(tz);
            writer.WriteInt32(ox);
            writer.WriteInt32(oy);
            writer.WriteInt32(oz);
            writer.WriteInt32(1);

            await tcpClient.SendPacketAsync(writer.ToFramedPayload());
        }
    }
}
