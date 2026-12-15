# ♡ MiniOS 98 — Y2K Pastel Retro Desktop Simulation

**MiniOS 98** is an interactive, Y2K-inspired desktop operating system simulation built in **C# Windows Forms (.NET 10.0-windows)** using **custom GDI+ graphics** and native Windows APIs—with **zero external NuGet dependencies**.

Developed for the **Visual Programming** course by **Abiha Talat** (`09-131242-008`, BSE-5B).

---

## ✨ Features

* **Session Lifecycle:** Y2K boot sequence, multi-user login (`Abiha`, `Admin`, `Guest`), and a working **Shut Down / Restart / Log Off** loop.
* **Custom Desktop & Window Manager (`Form1.cs`):**
  * True-transparency pixel icons over cached custom wallpapers (`OnPaintBackground` slicing).
  * Draggable, focus-aware `RetroWindow` frames with minimize, restore, close, and synced taskbar buttons.
  * Classic Win98 3D beveled taskbar with Start Menu, Quick Launch (`♪`, `♡`), floating Volume Widget, and live clock.
* **Productivity Suite:**
  * **My Computer (`FileManager`):** Browse local directories, create/rename folders & files, delete to Recycle Bin, and open `.txt` files directly in Notepad.
  * **Notepad:** New, Open, Save, Save As, and unsaved-changes confirmation.
  * **Calculator:** 4×5 retro keypad with arithmetic, `±`, `%`, backspace, and divide-by-zero protection.
  * **Recycle Bin, Settings & System Information:** Restore/empty deleted files, live theme/wallpaper switching, and live OS/user/hardware stats.
* **Creative & Media:**
  * **MiniPaint:** Pencil, Brush, Eraser, Flood Fill, Shapes, Heart Stamp, 24-color palette, 12-step Undo, and Open/Save PNG.
  * **MiniTunes (MP3/WAV Player):** Native playback powered by `winmm.dll` (`mciSendString`), retro LCD display, progress bar, volume slider, and playlist.
* **MiniOS Arcade:** Launcher with playable **Snake** (Arrow/WASD keys), **Tic-Tac-Toe**, and **Minesweeper**.
* **Extras:**
  * **Mochi Desktop Mascot & Companion Panel:** Draggable animated desktop pet with speech bubbles, 3 pastel skins, 3 sizes, sleep mode, and **5 playable mini-games**.
  * **3D Bubble Screensaver:** Auto-launches after inactivity (or via the **Bubbles** icon) with colliding iridescent soap bubbles.

---

## 🛠️ Tech Stack

* **Language:** C# (.NET 10.0-windows)
* **UI & Graphics:** Windows Forms + Custom GDI+ (`System.Drawing`, `System.Drawing.Drawing2D`)
* **Audio:** Native Windows Multimedia API (`winmm.dll` via P/Invoke)
* **Storage:** Local File System (`System.IO`)

---

## 🚀 How to Run

1. Make sure the **.NET 10 SDK** is installed on Windows.
2. Clone the repository and run:

```powershell
git clone [https://github.com/YOUR_USERNAME/MiniOS-98.git](https://github.com/YOUR_USERNAME/MiniOS-98.git)
cd MiniOS-98
dotnet run