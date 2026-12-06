# K55 Kontrol — lightweight iCUE alternative for the Corsair K55 RGB PRO

**English** · [Türkçe](README.tr.md)

> ⬇️ **Download:** [Windows (ZIP)](https://github.com/avsessisozx/K55Kontrol/releases/latest/download/K55Kontrol.zip)

**Control the lighting, G1–G6 macro keys and keyboard memory of the Corsair K55 RGB PRO — without iCUE.**

![K55 Kontrol screenshot](docs/ekran-goruntusu.png)

- About 200 KB, portable, no installer (iCUE is about 800 MB)
- Runs on .NET Framework 4.8, which ships with Windows
- No telemetry, no account, no internet connection
- Interface in English or Turkish (follows your Windows language)

> This project is not affiliated with or endorsed by Corsair. "Corsair", "K55" and "iCUE" are trademarks of
> Corsair Gaming, Inc., used here only to name compatible hardware.

## Download and use

1. Download `K55Kontrol.zip` from the latest [release](../../releases) and unzip it anywhere.
2. Run `K55Kontrol.exe`. It is unsigned, so Windows SmartScreen may warn: **More info → Run anyway**.
3. **Close iCUE.** If both run, both write to the keyboard and colors clash. The app detects iCUE and offers a
   close button; to disable it permanently use Task Manager → Startup.
4. Optional: Settings → "Start with Windows" — the app starts quietly in the system tray.

Supported device: Corsair K55 RGB PRO (USB `1B1C:1BA4`, 5 lighting zones and Windows-lock indicator). Other models are not supported.

## Features

**Lighting**
- Live keyboard preview (in sync with the real keyboard), color picker, brightness and speed
- Effects: Static color, Zone colors, Breathing, Color cycle, Rainbow wave, Off, Keyboard's own mode
- Data-driven effects (run only while selected):
  - **Music:** the sound going to your speakers (not the microphone) split into 5 bands, bass left, treble right
  - **Screen color:** the color of 5 vertical strips of your main screen mirrored to the matching zone
  - **Reactive typing:** the zone of the pressed key lights up (only the key's position is used, nothing is recorded)
  - **System meter:** CPU/RAM usage, NVIDIA GPU temperature or HWiNFO temperatures as a green-to-red bar
- Smooth transitions between profiles and effects
- **Keyboard memory:** write the selected profile (or a hand-set effect) to the keyboard's own memory, so it shows
  when K55 Kontrol is closed, before you log in, or on another computer. Storable effects: static color,
  rainbow wave, color shift, color pulse, color wave, visor, reactive typing, watercolor

**Profiles and automation**
- Create, rename, duplicate and delete profiles
- Per-program profiles: a profile turns on when its program opens and switches back when it closes
- Scheduled profiles (e.g. "Night" from 22:00 to 07:00). Priority: open program > schedule > manual choice
- Turn lights off automatically when the screen locks, the monitor turns off, or the PC is idle

**Keys**
- **G1–G6 macro keys:** send a key combination, type text, open a program or website, media control,
  a K55 Kontrol action (switch profile etc.) or a recorded macro with timing. Assignments are global, with
  optional per-profile overrides (e.g. G1 does something else in the "Gaming" profile)
- Global shortcuts (default Ctrl+Alt+→/←/K/↑/↓/E) with a small on-screen notification; keys are configurable
- System tray menu (choose profile, lights on/off)
- Windows key lock for gaming

Settings live in `%APPDATA%\K55Kontrol\ayarlar.json`. When the app exits, the keyboard returns to its hardware mode,
i.e. the lighting stored in its memory.

## Known limitations
- G keys and data-driven effects work only while K55 Kontrol is running.
- G keys cannot send keys to programs running as administrator (Windows restriction).
- While K55 Kontrol runs, the brightness and Windows-lock keys are handled like iCUE does: brightness steps down each
  press (brightest → … → off → brightest), the lock key toggles the Windows key lock (indicator white when locked).
- Screen color may stay black in some exclusive-fullscreen games.
- CPU temperature needs HWiNFO with "Shared Memory Support" enabled.
- The K55 RGB PRO has no per-key RGB; lighting has 5 zones.

## Build

Requires Visual Studio 2019 or 2022 build tools (MSBuild); no .NET 4.8 targeting pack needed.

    derle.cmd

Outputs go to `bin\`: `K55Kontrol.exe` plus test tools (`ProtokolTesti`, `KaynakTesti`, `TusGozlemi`, `BirimTesti`,
`IsikTesti`, `HafizaTesti`). `BirimTesti.exe` runs on every build without touching the keyboard.
Force the interface language for testing with `K55_DIL=en` or `K55_DIL=tr`.

Source folders: `src\` device protocol, effect engine, data sources, settings, macros · `ui\` WPF interface · `test\` test and observation tools.

## Protocol notes
- Lighting: interface MI_01, usage page 0xFF42, 65-byte reports. Software mode (`08 01 03 00 02`),
  start transaction (`08 0D 00 <endpoint>`), block write (`08 06 …` / `08 07 …`), planar R/G/B data (6 LEDs),
  end transaction (`08 05 01 00`). Responses: `[2]` command echo, `[3]` status (0 = OK). LED 0 is the
  Windows-lock / macro-record indicator, 1–5 are key zones.
- Keyboard memory: in software mode open file `0x6D61` (`08 0D 01 61 6D`), clear (`08 09 01`),
  write (`08 06 01 <length> …`), close (`08 05 01 01`). Layout: `[effect code, 2 bytes LE] [color type] [speed]
  [direction] [00] [color count] [brightness, B, G, R]… [LED count] [LED list]`. Details in `src\DonanimAydinlatmasi.cs`.
- G keys do not send Windows key presses. Reports from interface MI_02 (usage page 0xFF42, usage 2) with
  `report[2] = 0x02` carry a pressed-key bitmap: G1–G5 = `report[19]` bits 0x08–0x80, G6 = `report[20]` bit 0x01.

## Thanks
The lighting protocol structure was learned from the "Corsair V2" protocol documented by
[OpenRGB](https://gitlab.com/CalcProgrammer1/OpenRGB); the code in this project is written from scratch.
G-key reports were decoded by observing the real device.

## License
[MIT](LICENSE)
