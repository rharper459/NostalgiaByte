---
name: workflow-anchor
description: Triggers at the start of a session or when context is lost to load the active plan and session state.
---

# Workflow Anchor Protocol

**GOAL**: You must align your internal state with the project's rigid file-based state machine.

## 1. Locate the Truth

You must perform these reads immediately:

1. **Read the Active Plan**: Scan `docs/active-plan/` and find the single `.md` file (e.g., `WORKOUT_ANALYSIS_MASTER.md`).
2. **Read Session State**: Read `docs/active-plan/session_context.md`.

## 2. Report Status

After reading, you must output a summary block:
> **🛡️ Aegis Context Loaded**

> * **Active Feature**: [Title from Plan]
> * **Current Mode**: [Feature | Hotfix] (Derived from Session Context)
> * **Immediate Task**: [The first unchecked box in the Plan OR the active item in Session Context]

## 3. Conflict Check

If `session_context.md` says we are doing Task A, but the Plan says Task A is already `[x]`, **HALT** and ask the user to resolve the state conflict.
