using System.Collections.Generic;
using L2UnityClient.Network;
using UnityEngine;

namespace L2UnityClient.Gameplay
{
    public sealed class L2EntityView : MonoBehaviour
    {
        public int ObjectId { get; private set; }
        public string EntityName { get; private set; }

        public void Initialize(int objectId, string entityName)
        {
            ObjectId = objectId;
            EntityName = entityName;
            gameObject.name = $"L2Entity_{objectId}_{entityName}";
        }
    }

    public sealed class L2PacketDispatcher : MonoBehaviour
    {
        [SerializeField] private L2TcpClient tcpClient;
        [SerializeField] private GameObject entityPrefab;

        private readonly Dictionary<int, L2EntityView> _entities = new Dictionary<int, L2EntityView>();
        public int CurrentTargetObjectId { get; private set; }

        private void OnEnable()
        {
            if (tcpClient != null) tcpClient.OnPacketReceived += HandlePacket;
        }

        private void OnDisable()
        {
            if (tcpClient != null) tcpClient.OnPacketReceived -= HandlePacket;
        }

        private void HandlePacket(byte[] payload)
        {
            if (payload == null || payload.Length == 0) return;
            var reader = new L2PacketReader(payload);
            byte opcode = reader.ReadByte();

            switch (opcode)
            {
                case 0x03:
                    HandleSpawnEntity(reader);
                    break;
                case 0x21:
                    int objectId = reader.ReadInt32();
                    int targetId = reader.ReadInt32();
                    if (objectId == CurrentTargetObjectId || CurrentTargetObjectId == 0)
                        CurrentTargetObjectId = targetId;
                    break;
                case 0x12:
                    int deletedId = reader.ReadInt32();
                    if (_entities.TryGetValue(deletedId, out var view))
                    {
                        Destroy(view.gameObject);
                        _entities.Remove(deletedId);
                    }
                    break;
            }
        }

        private void HandleSpawnEntity(L2PacketReader reader)
        {
            if (reader.Remaining < 16) return;
            int x = reader.ReadInt32();
            int y = reader.ReadInt32();
            int z = reader.ReadInt32();
            int objectId = reader.ReadInt32();
            string name = reader.Remaining > 0 ? reader.ReadString() : $"Obj_{objectId}";

            Vector3 unityPos = World.L2CoordinateConverter.L2ToUnity(x, y, z);
            if (!_entities.TryGetValue(objectId, out var view))
            {
                GameObject go = entityPrefab != null
                    ? Instantiate(entityPrefab, unityPos, Quaternion.identity)
                    : new GameObject();
                view = go.GetComponent<L2EntityView>() ?? go.AddComponent<L2EntityView>();
                _entities[objectId] = view;
            }

            view.transform.position = unityPos;
            view.Initialize(objectId, name);
        }
    }
}
