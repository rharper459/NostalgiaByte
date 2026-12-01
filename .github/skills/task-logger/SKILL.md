---
name: task-logger
description: Updates the project state files (.md) when a task is completed or progress is made.
---

# Task Logger Protocol

**GOAL**: Persist progress to disk so context is never lost.

## Rules for Updating

1. **Session Context**: Always update `docs/active-plan/session_context.md` first.
    - Overwrite the "Checklist" section with the current granular status.
2. **Master Plan**: You are ONLY allowed to mark `[x]` in `docs/active-plan/*.md` if:
    - The code is implemented.
    - The **Verification Gate** defined in the plan has passed.

## Auto-Commit Message

When you update a plan file, suggest a git commit message in this format:
`docs: update plan status - completed [Task Name]`
