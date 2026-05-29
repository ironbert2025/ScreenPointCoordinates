# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

ScreenPointCoordinates — a utility for capturing or displaying screen point coordinates. The repository is in its initial state with no source code yet.



\## Workflow for New Features



Every time the user requests adding a feature:

1\. Create a new branch with the format `feature/feature-name`

2\. Checkout to that branch before writing any code

3\. Work on the feature in that branch

4\. When done, inform the user of the created branch name



\## Branch Naming Rules



\- Use the format: `feature/short-description-in-kebab-case`

\- Never write code directly on `main` or `master`

\- Always confirm the branch name before starting



\## Code Standards



\- **Language**: All code must be in English — variable names, method names, class names, and comments.

\- **Naming**: PascalCase for classes, methods, and properties; camelCase for local variables and parameters; `_camelCase` for private fields.

\- **Comments**: Only when the *why* is non-obvious. Concise, in English.


