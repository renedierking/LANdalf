# Contributing

Thanks for taking the time to contribute!

## Quick Start

- Install the .NET 10 SDK and Node.js 26 LTS.
- Build: `dotnet build LANdalf.slnx`
- Test: `dotnet test` and, in `src/UI`, `npm run check` and `npm test`
- Run API: `dotnet run --project src/API/API.csproj`
- Run UI: `npm ci` and `npm run dev` in `src/UI`

## Development Guidelines

- Keep changes focused and small when possible.
- Add/adjust tests for behavior changes.
- Prefer simple, readable code over clever solutions.
- Follow the repository formatting rules (see `.editorconfig`).

## Pull Requests

A good PR includes:
- What/why summary
- Test coverage notes (`dotnet test`)
- Any docs updates needed (README, comments, etc.)

## Reporting Bugs / Requesting Features

Please open an issue with:
- Expected vs actual behavior
- Reproduction steps
- Logs/screenshots if helpful
- Environment details (OS, Docker vs local, browser for UI)
