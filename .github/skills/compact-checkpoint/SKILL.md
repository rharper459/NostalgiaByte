---
name: compact-checkpoint
description: Ensures session state is persisted to disk before any context compaction occurs.
---

# Compact Checkpoint Protocol

**GOAL**: Never lose working state when compaction occurs.

## Trigger

This protocol activates when:
- The user runs `/compact` (with or without arguments)
- Auto-compact is about to trigger (context approaching limits)
- The user says "compact", "summarize context", or similar

## Pre-Compact Sequence (MANDATORY)

Before ANY compaction, you MUST:

1. **Update Session Context**
   Write current state to `docs/active-plan/session_context.md`:
   - Current task and subtask in progress
   - Any uncommitted decisions or findings
   - Files currently being modified
   - Blockers or questions pending user input

2. **Stage Critical Info for Summary**
   When you run the actual compact, include preservation instructions:
```
   /compact preserve: current task from session_context.md, recent code changes, active file paths
```

3. **Confirm Checkpoint**
   Output before compacting:
   > **💾 Pre-compact checkpoint saved to `session_context.md`**

## Session Context Format
```markdown
## Current State
- **Active Task**: [task name]
- **Status**: [in-progress | blocked | awaiting-review]
- **Working Files**: [list of files being modified]

## Uncommitted Progress
- [bullet points of work done but not yet committed/verified]

## Next Steps
- [immediate next action after compact]
```

## Auto-Compact Fallback

If context drops below ~20% remaining:
1. **Immediately** write current state to `docs/active-plan/session_context.md`
2. Then continue with the response
3. Mention the checkpoint was saved:
   > 💾 Context low — checkpointed to `session_context.md`

This is a fallback. User-initiated checkpoints via "update session context" or `/compact` are preferred.