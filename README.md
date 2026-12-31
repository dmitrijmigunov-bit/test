# test

Прототип сетевого слоя и моста координат на C# для Unity под пакеты Lineage 2 Interlude.

## Что уже есть в репозитории
- Чтение и запись пакетов в little-endian (`L2PacketBuffer.cs`)
- Асинхронный TCP-клиент с разборкой фреймов (`L2TcpClient.cs`)
- Конвертация координат (L2 Z-up в Unity Y-up) и отправка `MoveBackwardToLocation` (`L2WorldBridge.cs`)
- Базовый диспетчер пакетов спавна, таргета и удаления сущностей (`L2PacketDispatcher.cs`)
- Описание сборки Unity (`L2UnityClient.asmdef`)

## PICO spatial features
Мост L2-координат в пространственные функции PICO реализован в
`Assets/Scripts/L2/Spatial/PicoSpatialBridge.cs` поверх официального
[PICO Unity SDK](https://github.com/Pico-Developer/PICO-Unity-SDK) (пакет
`com.bytedance.pico.xr`, namespace `ByteDance.PICO.XR`):

- **Spatial anchors** — `PXR_MixedReality.CreateSpatialAnchorAsync(position, rotation)`
  создаёт якорь, его handle/UUID сохраняются, компонент `PXR_SpatialAnchor`
  привязывается к мосту; `ProjectWorldToSpatialAnchor` проецирует L2-координату
  в локальную систему якоря.
- **Hand tracking** — `PXR_HandTracking.GetJointLocations(HandType, ref HandJointLocations)`
  и `PXR_HandTracking.GetActiveInputDevice()`.
- **Guardian boundary** — `PXR_Boundary.GetConfigured()` и
  `PXR_Boundary.GetDimensions(BoundaryType.PlayArea)`.

Вызовы PXR_* заключены в `#if ENABLE_PICO_XR_SDK`; define задан для Android в
`ProjectSettings/ProjectSettings.asset` (`PICO_SPATIALIZER;ENABLE_PICO_XR_SDK`).

### PICO project config
- `Packages/manifest.json` — git-зависимость `com.bytedance.pico.xr`
  (`https://github.com/Pico-Developer/PICO-Unity-SDK.git?path=/XR#main`);
  legacy-пакет `com.pico.xr.unity.sdk` удалён.
- `Assets/Resources/PXR_ProjectSetting.asset` — включены `handTracking` и `spatialAnchor`.
- `Assets/XR/XRGeneralSettingsPerBuildTarget.asset`, `Assets/XR/Loaders/PXR_Loader.asset`,
  `Assets/XR/Settings/PXR_Settings.asset` — PICO XR Management loader для Android.
- `L2UnityClient.asmdef` — ссылка на asmdef `ByteDance.PICO.XR`.

## Чего ещё нет в коде
- Конвертер ассетов UE2 (`.utx`, `.ukx`, `.usx`, `.unr`)
- Шифрование Blowfish/XOR и полный хендшейк логина / `EnterWorld`
- Клиентская интерполяция движения