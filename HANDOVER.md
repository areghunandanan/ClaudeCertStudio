# Claude Cert Studio — Handover Document

**Date:** 2026-12-27  
**Project Directory:** `C:\Users\anish\.gemini\antigravity\scratch\ClaudeCertStudio`  
**Target Exams:**
- **CCAO-F** — Claude Certified Associate – Foundations (v1.1)
- **CCDV-F** — Claude Certified Developer – Foundations (v1.1)

---

## 1. User Requirements Summary

1. **Skill Creation (Before App Build):**
   - Build a reusable skill to research certification exams across official blueprints, documentation, public community debriefs (Reddit, forums, GitHub repos), and publicly visible exam-prep topic discussions (e.g., ExamTopics pattern signals) to construct structured question banks.
   - **Compliance boundary followed:** Do *not* bypass paywalls/CAPTCHAs or copy verbatim NDA-leaked exam brain dumps. Analyze public blueprints, docs, and community-reported scenario patterns to author original, high-fidelity scenario-based practice questions with transparent `sourceType` tags.
2. **Question Bank Database:**
   - Full-length, blueprint-proportional banks for **CCAO-F** and **CCDV-F**.
3. **Modern Windows WPF Study App:**
   - **UI & Chrome:** Modern, light aesthetic with **rounded window edges** and **custom borderless window chrome** (no classic OS title bar/handlers; modern minimize, maximize/restore, close buttons + drag-move + resize/Snap).
   - **Dual Light Theme Options:** Switchable between **(1) Light Purple / Lavender** and **(2) White + Bluish / Sky Azure**.
   - **Study Features:** View/browse/filter/search questions, study/tutor mode with full rationales & per-option explanations, flashcards, bookmarks, per-question notes, weak-area/mistake review, domain mastery analytics, **Export** (JSON, CSV, Markdown/HTML printable sheet, Anki TSV), and **Import** custom JSON question packs.
   - **Practice Test Simulator ("PSM view" → Pearson VUE / OnVUE):** Simulate real Pearson VUE exam delivery (split-pane case-study layout, countdown timer, Flag for Review, Question Navigator/Review screen, option strikethrough, scenario text highlighter, digital Whiteboard/scratchpad, font/contrast accessibility toggle, End Exam confirmation, scaled score report `100–1000` with `720` pass threshold and domain breakdown).

---

## 2. Environment Snapshot (Verified)

| Item | Verified Value |
| :--- | :--- |
| **OS / Shell** | Windows, Windows PowerShell 5.1 |
| **.NET SDKs** | `9.0.305` and `10.0.405` (`C:\Program Files\dotnet\sdk`) |
| **Local NuGet Cache** | `C:\Users\anish\.nuget\packages` is **empty** |
| **Sandbox Constraint** | No network access in sandbox |
| **Architecture Implication** | Build pure WPF (`net9.0-windows` or `net10.0-windows`, `UseWPF=true`) with **zero external NuGet dependencies** (`System.Text.Json`, custom MVVM helpers, pure XAML styles/vectors/charts, `WindowChrome`). Compiles cleanly offline. |

---

## 3. Skills Inventory & Sync Status

### 3.1 Newly Created Skill: `cert-exam-prep-researcher`

| Location | Frontmatter `name` | Status |
| :--- | :--- | :--- |
| `C:\Users\anish\.gemini\config\skills\cert-exam-prep-researcher\SKILL.md` | `cert-exam-prep-researcher` | Created & verified (8,418 bytes) |
| `C:\Users\anish\.gemini\skills\user-cert-exam-prep-researcher\SKILL.md` | `user:cert-exam-prep-researcher` | Created via `write_file` (sandboxed PowerShell `Get-Item` returned `Access is denied` when inspecting `C:\Users\anish\.gemini\skills`) |
| GitHub remote `https://github.com/areghunandanan/agent-skills` (moved from `gemini-skills`) | — | **Synced (`2caa72f`)** — pushed cleanly on `main` (`README.md` + `cert-exam-prep-researcher/SKILL.md`). Note: `wpf-premium-ui`, `android-compose-premium-ui`, and `android-glass-hud-ui` also exist in this remote repo and can be pulled down locally before scaffolding the WPF UI. |

**What the skill contains:**
- Compliance & integrity guardrails (no verbatim NDA-leaked dumps, no paywall/CAPTCHA bypass, transparent provenance tagging)
- 6-step research & build workflow (Blueprint lock-down → Community intelligence → Scenario/distractor pattern extraction → Structured JSON authoring → QA/balance checklist → Living Knowledge Base updates)
- Standard JSON question schema (reused directly by `ClaudeCertStudio`)
- Living Knowledge Base pre-populated with verified `2026-12-27` entries for **CCAO-F v1.1**, **CCDV-F v1.1**, **Pearson VUE / OnVUE UX**, and public community sources (`r/ClaudeCertified`, `r/ClaudeAI`, `Amey-Thakur/CLAUDE-CERTIFICATIONS`, Pearson VUE Anthropic program page)

### 3.2 Full JSON Question Schema (From Skill)

```json
{
  "id": "CCDVF-D2-001",
  "examCode": "CCDV-F",
  "domainId": "D2",
  "domainName": "Applications and Integration",
  "subObjective": "Messages API Mechanics & Stop Reasons",
  "difficulty": "Intermediate",
  "questionType": "SingleChoice",
  "selectCount": 1,
  "scenarioTitle": "Streaming Support Chat Truncation",
  "scenarioContext": "Full workplace/technical scenario shown in the left pane...",
  "codeSnippet": "optional code/JSON/YAML/CLAUDE.md block",
  "stem": "Clear, unambiguous exam question ending with a direct ask...",
  "options": [
    { "id": "A", "text": "..." },
    { "id": "B", "text": "..." },
    { "id": "C", "text": "..." },
    { "id": "D", "text": "..." }
  ],
  "correctOptionIds": ["B"],
  "rationale": "Concise, high-signal explanation of why the correct answer(s) win.",
  "optionExplanations": {
    "A": "Why A is wrong...",
    "B": "Why B is correct...",
    "C": "Why C is wrong...",
    "D": "Why D is wrong..."
  },
  "tags": ["Messages API", "stop_reason", "Streaming"],
  "sourceType": "Official Blueprint Scenario",
  "referenceNote": "Anthropic Messages API documentation — stop_reason handling",
  "lastUpdated": "2026-12-27"
}
```

### 3.3 Other Existing User Skills (Reference List)
Found in `C:\Users\anish\.gemini\config\skills\` (mirrored with `user-` prefix in `C:\Users\anish\.gemini\skills\`):
- `abi-emerging-tech-research`
- `abi-neurology-analyzer`
- `battery-drain-diagnosis`
- `creative-story-writer`
- `focus-my-energy`
- `generate-fresh-ideas`
- `get-more-perspectives`
- `indian-shopping-agent`

---

## 4. Verified Exam Research Findings

### 4.1 Exam Logistics Comparison

| Attribute | CCAO-F | CCDV-F |
| :--- | :--- | :--- |
| **Title** | Claude Certified Associate – Foundations | Claude Certified Developer – Foundations |
| **Blueprint Version** | v1.1 | v1.1 |
| **Total Questions** | 70 (60 scored, 10 unscored pretest) | 70 (60 scored, 10 unscored pretest) |
| **Time Limit** | 120 minutes | 120 minutes |
| **Passing Score** | 720 / 1,000 (scaled 100–1,000) | 720 / 1,000 (scaled 100–1,000) |
| **Exam Fee / Validity** | $99 USD / 12 months | $125 USD / 12 months |
| **Delivery** | Pearson VUE (OnVUE / Test Center) | Pearson VUE (OnVUE / Test Center) |
| **Eligibility** | Claude Partner Network / Partner Academy | Claude Partner Network / Partner Academy |
| **Retake Policy** | 14d (1st retry), 30d (2nd), 90d (3rd); max 4/12 mo | Same |

### 4.2 CCAO-F Domain Blueprint (Sum = 100%)

| ID | Domain | Weight | Target Qs (70-bank) | Authored |
| :--- | :--- | :---: | :---: | :---: |
| D1 | Output Evaluation and Quality Control | 20% | 14 | **14** |
| D2 | Workflow Design and Integration | 18% | 13 | **13** |
| D3 | Responsible Use, Data Protection, and Governance | 17% | 12 | **12** |
| D4 | Task Definition and Prompting | 15% | 11 | **11** |
| D5 | Capability, Model, and Context Selection | 15% | 10 | **10** |
| D6 | Configuration and Knowledge Management | 15% | 10 | **10** |

### 4.3 CCDV-F Domain Blueprint (Sum = 100%)

| ID | Domain | Weight | Target Qs (70-bank) | Authored |
| :--- | :--- | :---: | :---: | :---: |
| D1 | Agents and Workflows | 17% | 12 | 0 (pending) |
| D2 | Applications and Integration | 20% | 14 | 0 (pending) |
| D3 | Claude Code | 8% | 6 | 0 (pending) |
| D4 | Eval, Testing, and Debugging | 10% | 7 | 0 (pending) |
| D5 | Model Selection and Optimization | 12% | 8 | 0 (pending) |
| D6 | Prompt and Context Engineering | 15% | 10 | 0 (pending) |
| D7 | Security and Safety | 8% | 6 | 0 (pending) |
| D8 | Tools and MCP | 10% | 7 | 0 (pending) |

**High-yield CCDV-F themes to cover thoroughly:**
- Stateless Messages API, multi-turn history management, `stop_reason` (`end_turn`, `max_tokens`, `tool_use`, `stop_sequence`), SSE streaming, extended thinking, vision inputs, `Message Batches API`, rate-limit/retry handling
- Workflows vs. autonomous agents, orchestrator–subagent patterns, Claude Agent SDK, deterministic `PreToolUse` / `PostToolUse` hooks (never prompt-only guardrails!)
- `CLAUDE.md` hierarchy, `settings.json` scopes, slash commands, permissions, headless CI mode
- Golden-set evals, code/model/human graders, regression testing, log/trace debugging
- Tokenization, Opus/Sonnet/Haiku selection, prompt caching prefix structure & minimum thresholds, cost/latency trade-offs
- XML delimiters, system prompts, few-shot examples, structured JSON schema outputs, context trimming
- Indirect prompt injection defense, untrusted data isolation, secret storage, least-privilege tool permissions
- Custom tool JSON schemas, `tool_choice`, MCP server primitives (tools/resources/prompts), `stdio` (local) vs. Streamable HTTP (shared/remote) transports

### 4.4 Pearson VUE / OnVUE Delivery UX Reference
- **Split-pane layout:** Context / scenario / code block on left pane; question stem & options on right pane (candidate debriefs confirm context-heavy scenarios on the left)
- **Top bar:** Exam title, progress (`Question X of Y`), hideable countdown timer, Whiteboard button, Notes/Scratchpad button, Accessibility (font size / contrast) toggle
- **Question tools:** Highlight key text in left-pane scenario; Strikethrough toggle on answer options for process of elimination; Flag for Review toggle
- **Navigation:** Previous / Next, Question Navigator drawer/grid (color-coded Answered / Unanswered / Flagged / Current), pre-submit **Item Review Screen**
- **Closed-book exam rules:** Explicit multi-select warning (`Select TWO`), strict no-pause option in Exam Simulation mode (vs. pauseable Tutor mode)
- **Score report:** Scaled score `100–1000`, `720` PASS/FAIL line, unscored-item simulation disclaimer, domain-by-domain horizontal mastery bars, full post-exam review with rationales

### 4.5 Public Community & Reference Sources
- Pearson VUE Anthropic Certification Program page
- Reddit: `r/ClaudeCertified`, `r/ClaudeAI`
- GitHub: `Amey-Thakur/CLAUDE-CERTIFICATIONS`
- Official Anthropic documentation & Anthropic Partner Academy

---

## 5. Current Progress & Files Created

| File | Status | Notes |
| :--- | :--- | :--- |
| `C:\Users\anish\.gemini\config\skills\cert-exam-prep-researcher\SKILL.md` | **Done** | Verified 8,418 bytes |
| `C:\Users\anish\.gemini\skills\user-cert-exam-prep-researcher\SKILL.md` | **Done** | Mirrors above with `name: user:cert-exam-prep-researcher`; push to GitHub pending |
| `C:\Users\anish\.gemini\antigravity\scratch\ClaudeCertStudio\Data\exam-blueprints.json` | **Done** | Complete CCAO-F v1.1 & CCDV-F v1.1 metadata + domains |
| `C:\Users\anish\.gemini\antigravity\scratch\ClaudeCertStudio\Data\ccao_part1.json` | **Done** | 39 questions (D1: 14, D2: 13, D3: 12), valid JSON |
| `C:\Users\anish\.gemini\antigravity\scratch\ClaudeCertStudio\Data\ccao_part2.json` | **Done** | 31 questions (D4: 11, D5: 10, D6: 10), valid JSON |
| `Data\ccao-f-questions.json` (merged) | **Pending** | Merge `ccao_part1.json` + `ccao_part2.json` and QA-check answer balance |
| `Data\ccdv_part1.json` / `ccdv_part2.json` / `ccdv-f-questions.json` | **Pending** | 70 CCDV-F questions (D1–D8) with code/JSON/hook/MCP snippets |
| `ClaudeCertStudio.csproj` & WPF source code | **Pending** | Not scaffolded yet |
| `HANDOVER.md` (project copy) | **Done** | This file |

> **Known Minor QA Note:** In `ccao_part1.json`, `CCAOF-D1-007` is currently `questionType: "SingleChoice"` with paired-dimension options, while its stem asks `"Which TWO evaluation dimensions fail in this draft?"`. Either clarify the stem to `"Which pair of evaluation dimensions fails in this draft?"` or convert it cleanly to `MultipleResponse`.

---

## 6. Next-Step Implementation Blueprint

1. **Finish CCDV-F Question Bank & Merge Both Banks**
   - Author `Data\ccdv_part1.json` (D1: 12, D2: 14, D3: 6, D4: 7 = **39 questions**) and `Data\ccdv_part2.json` (D5: 8, D6: 10, D7: 6, D8: 7 = **31 questions**).
   - Merge into `Data\ccao-f-questions.json` (70) and `Data\ccdv-f-questions.json` (70).
   - Run a PowerShell QA script checking: valid JSON, unique IDs, exact domain counts, answer-letter distribution, every `correctOptionIds` key exists in `options`, every option has an entry in `optionExplanations`, and `CCAOF-D1-007` wording polish.
2. **Scaffold Zero-Dependency WPF Project**
   - Create `ClaudeCertStudio.csproj` (`TargetFramework: net9.0-windows` or `net10.0-windows`, `UseWPF: true`, copy `Data\*.json` to output directory).
   - Set up clean folders: `Models\`, `Services\`, `ViewModels\`, `Views\`, `Themes\`, `Controls\`, `Data\`.
3. **Custom Rounded Window Chrome & Dual Light Themes**
   - `WindowStyle="None"`, `AllowsTransparency="True"`, `Background="Transparent"`, root `Border CornerRadius="16"` + subtle `DropShadowEffect` (collapsing radius/margin when maximized so it fills the monitor cleanly without clipping taskbar!).
   - Custom `TitleBar` with `DragMove()`, double-click maximize/restore, resize grip/edge borders (`WindowChrome`), crisp vector glyphs for Minimize / Maximize-Restore / Close.
   - Dynamic ResourceDictionary theme switcher:
     - **Lavender Mist (Light Purple):** soft `#F6F3FC` canvas, `#FFFFFF` cards, `#7C3AED` / `#6D28D9` accents, `#EDE9FE` highlights
     - **Sky Azure (White + Bluish):** crisp `#F4F8FD` / `#FFFFFF` canvas, `#FFFFFF` cards, `#2563EB` / `#0284C7` accents, `#E0F2FE` highlights
4. **Core Study App Views & Local Persistence**
   - Persist state (bookmarks, notes, attempt history, spaced-repetition weak list, selected theme) as JSON in `%AppData%\ClaudeCertStudio\user-state.json`.
   - Views: **Dashboard** (readiness score, exam selector, domain weights, quick-launch actions), **Question Browser** (search + filters for exam, domain, difficulty, type, bookmarked, missed, source type), **Tutor / Study Mode** (instant check, full rationale & per-option breakdown, personal notes), **Flashcards** (3D-style flip cards), **Analytics** (domain mastery bars, exam history), **Export / Import** (JSON, CSV, Markdown, printable HTML study sheet, Anki TSV; import custom JSON packs).
5. **Pearson VUE (OnVUE) Practice Exam Simulator**
   - Pre-exam instruction screen mimicking Pearson VUE NDA/format briefing (selectable Full 70-item / 120-min or Custom Domain/Length drill).
   - Full split-pane exam interface with scenario text highlighter, code snippet monospaced viewer, option strikethrough, Flag for Review, hideable timer, digital Whiteboard (text + ink canvas drawing), Question Navigator grid, **Item Review Screen**, End Exam confirmation, and **Scaled Score Report** (`100–1000`, `720` pass threshold, domain breakdown bars, full review mode).
6. **Build & Verify**
   - Run `dotnet build` cleanly (0 errors/warnings).
   - Verify JSON loading, export outputs, theme switching, rounded chrome maximize/restore behavior, and simulator scoring math.
7. **Sync Skill to GitHub (Outside Sandbox)**
   - Commit and push `cert-exam-prep-researcher` to `https://github.com/areghunandanan/gemini-skills` once network/GitHub auth is available.

---

## 7. Quick Verification Command for Next Session

```powershell
$p1 = Get-Content "C:\Users\anish\.gemini\antigravity\scratch\ClaudeCertStudio\Data\ccao_part1.json" -Raw | ConvertFrom-Json
$p2 = Get-Content "C:\Users\anish\.gemini\antigravity\scratch\ClaudeCertStudio\Data\ccao_part2.json" -Raw | ConvertFrom-Json
Write-Host "CCAO-F total: $($p1.Count + $p2.Count)"
($p1 + $p2) | Group-Object domainId | Sort-Object Name | Format-Table Name,Count
```
