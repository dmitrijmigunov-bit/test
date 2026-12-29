# test

Prototype Unity client bridge for Lineage 2 Interlude packets with PICO spatial anchoring.

## Implemented features
- Little-endian L2 packet reader/writer (`L2PacketBuffer.cs`)
- Async TCP framing client (`L2TcpClient.cs`)
- Coordinate conversion and movement packet sender (`L2WorldBridge.cs`)
- Entity spawn/target packet dispatcher (`L2PacketDispatcher.cs`)
- Spatial anchor projection bridge for PICO XR (`PicoSpatialBridge.cs`)
