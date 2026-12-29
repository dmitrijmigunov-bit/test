using System;
using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace L2UnityClient.Network
{
    public sealed class L2TcpClient : MonoBehaviour
    {
        [SerializeField] private string host = "127.0.0.1";
        [SerializeField] private int port = 7777;

        private TcpClient _client;
        private NetworkStream _stream;
        private CancellationTokenSource _cts;
        private readonly ConcurrentQueue<byte[]> _incomingPackets = new ConcurrentQueue<byte[]>();

        public event Action<byte[]> OnPacketReceived;
        public event Action<string> OnDisconnected;

        public bool IsConnected => _client != null && _client.Connected;

        public async Task ConnectAsync()
        {
            Disconnect();
            _cts = new CancellationTokenSource();
            _client = new TcpClient { NoDelay = true };

            await _client.ConnectAsync(host, port);
            _stream = _client.GetStream();
            _ = Task.Run(() => ReceiveLoopAsync(_stream, _cts.Token));
        }

        public async Task SendPacketAsync(byte[] framedPayload)
        {
            if (!IsConnected || _stream == null) return;
            await _stream.WriteAsync(framedPayload, 0, framedPayload.Length, _cts.Token);
        }

        private async Task ReceiveLoopAsync(NetworkStream stream, CancellationToken token)
        {
            byte[] header = new byte[2];
            try
            {
                while (!token.IsCancellationRequested)
                {
                    if (!await ReadExactAsync(stream, header, 2, token)) break;
                    int packetLength = BitConverter.ToUInt16(header, 0);
                    if (packetLength < 2) break;

                    int bodyLength = packetLength - 2;
                    byte[] body = new byte[bodyLength];
                    if (bodyLength > 0 && !await ReadExactAsync(stream, body, bodyLength, token)) break;

                    _incomingPackets.Enqueue(body);
                }
            }
            catch (Exception ex) when (!token.IsCancellationRequested)
            {
                _incomingPackets.Enqueue(Array.Empty<byte>());
                Debug.LogWarning($"[L2TcpClient] Receive error: {ex.Message}");
            }
        }

        private static async Task<bool> ReadExactAsync(NetworkStream stream, byte[] buffer, int count, CancellationToken token)
        {
            int read = 0;
            while (read < count)
            {
                int n = await stream.ReadAsync(buffer, read, count - read, token);
                if (n == 0) return false;
                read += n;
            }
            return true;
        }

        private void Update()
        {
            while (_incomingPackets.TryDequeue(out byte[] body))
            {
                if (body.Length == 0)
                {
                    OnDisconnected?.Invoke("Connection closed");
                    continue;
                }
                OnPacketReceived?.Invoke(body);
            }
        }

        public void Disconnect()
        {
            _cts?.Cancel();
            _stream?.Close();
            _client?.Close();
            _stream = null;
            _client = null;
        }

        private void OnDestroy() => Disconnect();
    }
}
