# test

Прототип сетевого слоя и моста координат на C# для Unity под пакеты Lineage 2 Interlude.

## Что уже есть в репозитории
- Чтение и запись пакетов в little-endian (`L2PacketBuffer.cs`)
- Асинхронный TCP-клиент с разборкой фреймов (`L2TcpClient.cs`)
- Конвертация координат (L2 Z-up в Unity Y-up) и отправка `MoveBackwardToLocation` (`L2WorldBridge.cs`)
- Базовый диспетчер пакетов спавна, таргета и удаления сущностей (`L2PacketDispatcher.cs`)
- Описание сборки Unity (`L2UnityClient.asmdef`)

## Чего ещё нет в коде
- Конвертер ассетов UE2 (`.utx`, `.ukx`, `.usx`, `.unr`)
- Шифрование Blowfish/XOR и полный хендшейк логина / `EnterWorld`
- Клиентская интерполяция движения