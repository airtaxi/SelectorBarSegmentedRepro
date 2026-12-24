# SelectorBar layout cycle repro

Two minimal WinUI 3 apps that crash with a layout cycle (`AG_E_LAYOUT_CYCLE`, `0x88000FA8`) at startup. Whether they crash depends on the padding, the display scale and the architecture.

| Project | What it shows |
|---|---|
| `SelectorBar` | The WinUI `SelectorBar` with `Padding="-1"`, or with the padding passed as an argument. No third-party packages. |
| `SelectorBarSegmented` | The DevWinUI `SelectorBarSegmented` with its default settings. Its default padding, set by the `SelectorBarSegmentedPadding` resource, is `-1`. |

Setting `Padding="0"` on the control prevents the crash in both apps.

## Related issues

- WinUI: [microsoft/microsoft-ui-xaml#13637](https://github.com/microsoft/microsoft-ui-xaml/issues/13637)
- Proposed WinUI fix: [microsoft/microsoft-ui-xaml#13645](https://github.com/microsoft/microsoft-ui-xaml/pull/13645)
- DevWinUI: [ghost1372/DevWinUI#269](https://github.com/ghost1372/DevWinUI/issues/269)

## Steps

### x64 or ARM64, 125%

1. Set the Windows display scale to 125%.
2. Run the `SelectorBar` app with `Padding="1,1,0,0"`. On ARM64, use `-p:Platform=ARM64`:

   ```
   dotnet run --project SelectorBar -p:Platform=x64 -- "1,1,0,0"
   ```

3. The app crashes at startup.

The x64 build was tested under emulation on an ARM64 device, not on a native x64 device.

### ARM64 only, 175%

1. On an ARM64 device, set the Windows display scale to 175%.
2. Run one of the apps:

   ```
   dotnet run --project SelectorBar -p:Platform=ARM64
   dotnet run --project SelectorBarSegmented -p:Platform=ARM64
   ```

3. The app crashes at startup.

## Reading the error

The exception raised in the app can carry an unrelated message. The debugger output shows the actual error:

```
Microsoft.UI.Xaml.dll!...: 88000FA8 - AG_E_LAYOUT_CYCLE
Layout Iteration Countdown: 0. Launching Arrange Pass.
```
