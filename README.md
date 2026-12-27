# Claude Cert Studio

Modern Windows WPF study application and **Pearson VUE (OnVUE)** practice exam simulator for:
- **CCAO-F** — Claude Certified Associate – Foundations (`v1.1`)
- **CCDV-F** — Claude Certified Developer – Foundations (`v1.1`)

## Current Contents
- [`HANDOVER.md`](./HANDOVER.md) — Full project handover document, verified exam blueprints, skill sync status, and remaining build plan.
- [`Data/exam-blueprints.json`](./Data/exam-blueprints.json) — Official v1.1 domain structures and weights for both exams.
- [`Data/ccao_part1.json`](./Data/ccao_part1.json) & [`Data/ccao_part2.json`](./Data/ccao_part2.json) — 70 original, blueprint-aligned CCAO-F scenario questions (D1–D6).

## Related Skill
- [`cert-exam-prep-researcher`](https://github.com/areghunandanan/agent-skills/tree/main/cert-exam-prep-researcher) (synced to `areghunandanan/agent-skills`)

## Planned Next Steps
1. Author the 70 CCDV-F questions (D1–D8) and merge both banks.
2. Scaffold the zero-dependency .NET WPF app using the `wpf-premium-ui` skill (custom rounded borderless chrome, Lavender Mist & Sky Azure light themes).
3. Implement Study, Browser, Flashcards, Analytics, Export/Import, and the Pearson VUE exam simulator.
