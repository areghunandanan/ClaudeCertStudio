# Claude Cert Studio

A modern, zero-dependency **Windows WPF** study studio and **Pearson VUE (OnVUE)** practice exam simulator for Anthropic's foundational certifications:
- **CCAO-F** — Claude Certified Associate – Foundations (`v1.1`, **70 questions**, 6 domains)
- **CCDV-F** — Claude Certified Developer – Foundations (`v1.1`, **70 questions**, 8 domains)

## Key Features
- **Modern Custom Window Chrome** — Built with `WindowChrome`, native Windows 11 rounded corners (`DwmSetWindowAttribute`), per-monitor DPI maximize padding (`GetSystemMetricsForDpi`), Lucide-style stroked SVG `Path` icons, no classic title bar, and no stock `MessageBox.Show` dialogs.
- **Two Live Light Themes** — Instant runtime switch between **Lavender Mist** (light purple) and **Sky Azure** (white + crisp blue) using tokenized `DynamicResource` dictionaries.
- **Pearson VUE (OnVUE) Practice Exam Simulator** — Full Mock (70 Qs / 120 min), Half Mock (35 Qs / 60 min), Quick Sprint (15 Qs / 26 min), or single-domain drills. Includes:
  - Split-pane scenario / code viewer + selectable text & highlight scratchpad
  - Option **Strikethrough** elimination tool
  - **Flag for Review** & color-coded **Question Navigator** drawer
  - Hideable countdown timer + optional strict closed-book mode (no pause)
  - Built-in **Digital Whiteboard** (freehand `InkCanvas` drawing + typed notes)
  - Font-size controls (`A−` / `A+`)
  - **Item Review Screen** (All / Flagged / Incomplete filters)
  - **Scaled Score Report** (`100–1000`, `720` pass threshold, domain breakdown bars, full post-exam review)
- **Tutor Study Mode** — Split-pane practice with instant checking, full rationales, per-option explanations, bookmarking, and personal notes saved locally.
- **Question Bank Browser** — Fast virtualized search and filtering by domain, difficulty, bookmarked, weak areas, and multi-select items.
- **Active Recall Flashcards** — Click-to-flip cards with shuffle, *I Know This*, and *Review Again* tracking.
- **Export & Import** — Export full, active-exam, bookmarked, or weak decks to **JSON**, **CSV**, **Markdown**, **Printable HTML (PDF-ready)**, and **Anki TSV**; import custom JSON packs matching the `cert-exam-prep-researcher` schema.
- **Analytics & Persistence** — Local JSON progress tracking in `%AppData%\ClaudeCertStudio\user-state.json`.

## Question Bank Integrity
All **140 questions** (`Data/ccao-f-questions.json` and `Data/ccdv-f-questions.json`) are original, blueprint-aligned scenario items created with the [`cert-exam-prep-researcher`](https://github.com/areghunandanan/agent-skills/tree/main/cert-exam-prep-researcher) skill (no NDA-leaked exam dumps). Verified 0 schema/explanation errors and balanced A/B/C/D/E answer distributions matching official v1.1 domain weights.

## Build & Run
Requires **.NET 9 SDK** (or newer) on Windows — **zero external NuGet packages**:

```powershell
dotnet build ClaudeCertStudio.csproj --configuration Release
.\bin\Release\net9.0-windows\ClaudeCertStudio.exe
```

## Structure
- `Data/` — Official blueprints (`exam-blueprints.json`) + 70 CCAO-F + 70 CCDV-F questions
- `Themes/` — Tokenized dual light themes (`Colors.Lavender.xaml`, `Colors.Azure.xaml`), typography, metrics, icons, and full custom control templates
- `Models/` · `Services/` · `ViewModels/` · `Views/` · `Controls/` · `Converters/`
