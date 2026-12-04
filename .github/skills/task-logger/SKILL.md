---
name: task-logger
description: Record NostalgiaByte task progress in existing project state files when the task and user permit documentation changes.
---

# Task Logger

When project state updates are in scope:

1. Update `docs/active-plan/session_context.md` first with the current task, granular progress, and verification results, preserving unrelated state.
2. Update an active plan's checklist only when the work is implemented and its stated verification gate has passed. Do not invent a plan or overwrite unrelated checklists.

Respect explicit scope restrictions on file changes. When documentation changes are out of scope, report progress in the conversation instead.

When a plan file is updated, suggest `docs: update plan status - completed [Task Name]`; do not commit without authorization.
