# Git Hooks

XSSocket uses repository-versioned Git hooks to catch authorship, cleanliness and build issues before changes are shared.

## Install

From the repository root, run:

```bash
git config core.hooksPath .githooks
git config hooks.allowedName "<name>"
git config hooks.allowedEmail "<email>"
```

These settings are local to the clone and are never committed, so the allowed identity stays private.

## Checks

The `pre-commit` hook:

- rejects commits whose author or committer does not match `hooks.allowedName` and `hooks.allowedEmail`;
- rejects whitespace errors in staged files;
- verifies that `dotnet format` would not change staged C# files.

The `pre-push` hook:

- builds the solution in Release configuration;
- uses `--no-restore` so the check is deterministic after dependencies are restored.

Restore dependencies manually when needed:

```bash
dotnet restore XSSocket.sln
```

CI repeats the authorship check on every push and pull request, using the `ALLOWED_AUTHOR_EMAIL` repository secret.

To check or remove the local hook configuration:

```bash
git config --get core.hooksPath
git config --unset core.hooksPath
```
