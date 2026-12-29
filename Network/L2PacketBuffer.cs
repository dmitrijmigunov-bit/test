using System;
using System.Collections.Generic;
using System.Text;

namespace L2UnityClient.Network
{
    public sealed class L2PacketReader
    {
        private readonly byte[] _buffer;
        private int _offset;

        public L2PacketReader(byte[] data)
        {
            _buffer = data ?? throw new ArgumentNullException(nameof(data));
            _offset = 0;
        }

        public int Remaining => _buffer.Length - _offset;
        public byte ReadByte() => _buffer[_offset++];

        public short ReadInt16()
        {
            short val = BitConverter.ToInt16(_buffer, _offset);
            _offset += 2;
            return val;
        }

        public int ReadInt32()
        {
            int val = BitConverter.ToInt32(_buffer, _offset);
            _offset += 4;
            return val;
        }

        public long ReadInt64()
        {
            long val = BitConverter.ToInt64(_buffer, _offset);
            _offset += 8;
            return val;
        }

        public double ReadDouble()
        {
            double val = BitConverter.ToDouble(_buffer, _offset);
            _offset += 8;
            return val;
        }

        public string ReadString()
        {
            var chars = new List<char>();
            while (_offset + 1 < _buffer.Length)
            {
                char ch = (char)BitConverter.ToUInt16(_buffer, _offset);
                _offset += 2;
                if (ch == '\0') break;
                chars.Add(ch);
            }
            return new string(chars.ToArray());
        }
    }

    public sealed class L2PacketWriter
    {
        private readonly List<byte> _data = new List<byte>(256);

        public void WriteByte(byte value) => _data.Add(value);
        public void WriteInt16(short value) => _data.AddRange(BitConverter.GetBytes(value));
        public void WriteInt32(int value) => _data.AddRange(BitConverter.GetBytes(value));
        public void WriteInt64(long value) => _data.AddRange(BitConverter.GetBytes(value));
        public void WriteDouble(double value) => _data.AddRange(BitConverter.GetBytes(value));

        public void WriteString(string value)
        {
            if (!string.IsNullOrEmpty(value))
                _data.AddRange(Encoding.Unicode.GetBytes(value));
            _data.Add(0);
            _data.Add(0);
        }

        public byte[] ToFramedPayload()
        {
            ushort totalLength = (ushort)(_data.Count + 2);
            byte[] framed = new byte[totalLength];
            Buffer.BlockCopy(BitConverter.GetBytes(totalLength), 0, framed, 0, 2);
            _data.CopyTo(0, framed, 2, _data.Count);
            return framed;
        }
    }
}
