---
name: workflow-anchor
description: Load NostalgiaByte's active plan and session state at the start of a session or after context loss.
---

# Workflow Anchor

Read `docs/active-plan/session_context.md` and look for other plan Markdown files in `docs/active-plan/`. Summarize any active feature, current mode, and next unchecked item when present. If there is no separate plan or no pending work, say so without inventing a feature or mode.

Report these as **Active Feature**, **Current Mode**, and **Immediate Task**, using the plan and session state as evidence; mark any missing value as unavailable.

Treat the user's current request as authoritative. If an active plan and session state genuinely disagree about unfinished work, flag the discrepancy and ask before continuing that work; do not treat completed historical checklist items as an active conflict.
