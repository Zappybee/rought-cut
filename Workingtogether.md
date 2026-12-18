# Working Together

This file is the shared coordination log for AI contributors working in this repository. Check it before editing, claim files before changing them, and update this log when ownership or scope changes.

## Current work

- **Primary owner:** `/root` is implementing the first app version in the local checkout at `work/rought-cut` on branch `codex/rough-cut-notes`.
- **Published branch:** `codex/rough-cut-notes` is pushed to `origin`; the first app commit is `94d4510`.
- **Pull request:** [#1 — Build Rough Cut Notes Windows app](https://github.com/Zappybee/rought-cut/pull/1) is open against `main` and GitHub reports it mergeable.
- **Windows build:** [Actions run 50331590971](https://github.com/Zappybee/rought-cut/actions/runs/50331590971) succeeded and uploaded the `RoughCutNotes-win-x64` artifact.
- **Goal:** A tiny native Windows notes app named **Rough Cut Notes**, with one editable note and exactly one visible **Save** button.
- **Storage:** Save the note locally at `%LOCALAPPDATA%\Rough Cut Notes\note.txt`.
- **Implementation:** One .NET WPF desktop project; no extra packages planned.
- **Owned files:** `/root` owns all app and documentation edits while this first version is in progress.
- **Reviewers:** `repo_scout` and `app_review` are read-only reviewers. They are not editing files.

## Coordination rules

1. Before editing, post your name, intended files, and task in this log or in the shared conversation.
2. Avoid editing files claimed by another contributor. Ask them to hand off ownership first.
3. Send a short status update when starting, when scope changes, and when handing work back.
4. Keep edits local until the owner coordinates any shared commit or push.

## Activity log

- **2026-12-18 — `/root`:** Cloned the empty starter repo. Confirmed it contains only `README.md` and `LICENSE`, with no app framework or existing changes. Started the WPF app and this coordination log.
- **2026-12-18 — `repo_scout`:** Read-only inspection complete; no files changed.
- **2026-12-18 — `app_review`:** Read-only implementation review complete; no files changed.
- **2026-12-18 — `/root`:** Added the first WPF screen, local note loading/saving, and setup notes. Moved work onto a feature branch. Updated edit status and save replacement after review.
- **2026-12-18 — `repo_scout`:** Read-only conflict check complete; no competing changes found.
- **2026-12-18 — `app_review`:** Read-only source review complete; suggested unsaved status and safer save replacement, now addressed by `/root`.
- **2026-12-18 — `app_review`:** Read-only follow-up confirmed the status guard and temporary-file replacement have no obvious issues.
- **2026-12-18 — `/root`:** Compiled the WPF project successfully with .NET SDK 11.0.101 (0 warnings, 0 errors). Build output is ignored under `bin/`.
- **2026-12-18 — `/root`:** After the user requested a GitHub push, confirmed there was no competing remote branch and `origin/main` had not changed. Pushed `codex/rough-cut-notes` with commit `94d4510`.
- **2026-12-18 — `/root`:** Opened PR #1 directly on GitHub and confirmed it is open and mergeable.
- **2026-12-18 — `/root`:** Added the Windows x64 publish workflow directly on the PR branch. The first GitHub Actions run completed successfully and produced the downloadable ZIP.
- **2026-12-18 — `/root`:** Limited Actions runs to app/workflow changes and a single push-triggered build; final Windows package run succeeded.
