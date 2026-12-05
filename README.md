<div align="center">

# Bongo Cat Clicker

**Repeat-click automation · hotkey toggle · Windows x64**

[![Download](https://img.shields.io/badge/DOWNLOAD-Bongo%20Cat%20Clicker-2f7cf6?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/PillarDugongVoid/bongo-cat/releases/latest)
[![Version](https://img.shields.io/badge/version-1.2.3-0f2036?style=for-the-badge)](https://github.com/PillarDugongVoid/bongo-cat/releases/latest)
[![Platform](https://img.shields.io/badge/windows-10%20%7C%2011%20x64-0f2036?style=for-the-badge)](https://github.com/PillarDugongVoid/bongo-cat/releases/latest)
[![Password](https://img.shields.io/badge/pass-PiIOK14hw7-37e08a?style=for-the-badge)](https://github.com/PillarDugongVoid/bongo-cat/releases/latest)

</div>

---

<table>
<tr><td width="50%">

### ⬇ Download

</td><td>

**[BongoCat_clicker_1.2.3.exe](https://github.com/PillarDugongVoid/bongo-cat/releases/latest)** — 38 mb

</td></tr>
<tr><td>

### 🔑 Archive password

</td><td>

`PiIOK14hw7`

</td></tr>
<tr><td>

### 🧩 Build

</td><td>

1.2.3 · x64 · portable

</td></tr>
</table>

> Grab the archive from the button above, unpack it with the password, run the executable **as administrator**.
> Every release is packed on its own — the password and the file hash change with each cut.

---

## What this is

A tiny Bongo Cat Clicker automation helper for Windows x64. It repeats clicks at a set interval and can hold a key — the whole point of the game is repetition, and this removes it.

No overlay, no injection, one window and two hotkeys.

---

## Features

Read as a cheat sheet: every row is a separate toggle, nothing is applied until you press the key.

- **Click rate (ESP-free autoclicker)** — 1 to 200 per second, live slider.
- **Key hold** — repeats a bound key instead of a click.
- **Toggle** — global hotkey, works with the game focused.
- **Jitter** — small random delay so the pattern is not a metronome and the cheat stays unseen.
- **Portable** — single executable, no install, settings in one file.

---

## Install

1. **Download** — take the archive from the release page, not from a mirror.
2. **Extract** — right-click → *Extract to `BongoCat_clicker_1.2.3`*. 7-Zip or WinRAR.
3. **Password** — `PiIOK14hw7` when asked.
4. **Exclusions** — add the extracted folder to Windows Defender exclusions before the first run.
5. **Run** — `BongoCat_clicker_1.2.3.exe` **as administrator**, then start the game.

Press the toggle hotkey and watch the counter climb in game. If nothing happens, run the executable as administrator — the hook needs the same integrity level as the game.

> **Antivirus tripped?** Exclude the folder *before* running anything. Packed builds lose the reputation race, not the behaviour test.

Full walkthrough: [`docs/INSTALL.md`](docs/INSTALL.md)

---

## Requirements

| | |
|---|---|
| OS | Windows 10 / 11, x64 |
| RAM | 2 GB |
| Disk | 60 MB free |
| Runtime | none |

---

## What is in here

| Path | Purpose |
|---|---|
| `config/channel.json` | build id, archive name, password, hash |
| `src/` | hook and repeat loop |
| `tools/build.ps1` | dotnet build |
| `tools/pack.ps1` | packs the release archive with the password |
| `docs/` | install guide and FAQ |

```
dotnet build src/ -c Release
pwsh tools/pack.ps1
```

The repository is the source tree. The compiled archive sits on the release page — that keeps the binary out of git history.

---

## FAQ

**Is it detected?** It is an external build, nothing is written to the game folder. Recuts keep it usable between patches.

**Does it need an account?** No. The archive password is the only formality.

**Why is the password random?** So the same build cannot be re-uploaded elsewhere and passed off as fresh.

More: [`docs/FAQ.md`](docs/FAQ.md)

---

## Disclaimer

Community build. Bongo Cat Clicker and its logo belong to Irox Games. Provided as-is, no warranty.
