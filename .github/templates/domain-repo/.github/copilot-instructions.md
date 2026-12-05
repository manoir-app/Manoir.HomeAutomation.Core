# MaNoir.Platform - Project Guidelines

## Scope

This repository hosts the `{{DOMAIN_NAME}}` business domain of MaNoir.

It is allowed to contain:

- the domain business logic;
- public contracts of the domain;
- the domain API;
- the domain admin UI;
- a local domain agent only if it is strictly mono-domain.

It must not become the default location for:

- platform-wide transverse primitives;
- Communication Hub ingestion or correlation responsibilities;
- PlatformOps or deployment control logic;
- cross-domain orchestration agents;
- composed front experiences.

## Architecture

This repo owns business truth for `{{DOMAIN_NAME}}`.

Use these rules:

- Domain logic stays in the domain, not in API, UI, or orchestration code.
- Admin UI and API consume the domain through explicit application surfaces.
- If a feature owns runtime control or deployment behavior, it belongs in PlatformOps.
- If a feature only orchestrates several domains, it belongs in an agents family, not here.
- If a concern is shared across all domains, challenge whether it belongs in Core instead.

## Packaging

Keep these rules:

- publish `{{PACKAGE_PREFIX}}.Contracts` when cross-repo public contracts are needed;
- publish `{{PACKAGE_PREFIX}}.Client` only when there is a real external consumption need;
- keep `Domain`, `Api`, `AdminUi`, and local agent implementation internal by default.

Do not publish internal implementation packages for convenience.

## Repository Layout

Prefer this root layout vocabulary:

- `apps/` for executable projects like `{{PACKAGE_PREFIX}}.Api`;
- `packages/` for `{{PACKAGE_PREFIX}}.Domain`, `{{PACKAGE_PREFIX}}.Contracts`, and reusable libraries;
- `apps/{{PACKAGE_PREFIX}}.AdminUi/` for the .NET admin host when a server host exists;
- `ui/` for frontend admin modules such as `{{PACKAGE_PREFIX}}.AdminUi.<Feature>` and shared frontend code;
- `tests/` for test projects.

Do not invent competing root folders such as `bo/`, `pages/`, `frontend/`, or `backend`.

## Plugin catalog manifest (manoir.plugin.yaml)

- `manoir.plugin.yaml` at this repo's root, once created from this template, is the active source manifest. It is not dead and must never be deleted.
- Transformation flow — do not assume, this is what actually happens end to end:

```
this repo's manoir.plugin.yaml (PluginManifest, authored by hand)
        │  CI job "publish-plugin-catalog" in .github/workflows/build.yml
        │  invokes manoir-app/manoir-plugin-action
        ▼
Manoir.PluginCatalog/plugins/<Root>/<Category>/<PluginId>/plugin.yaml (AvailablePlugin, generated)
   + deploy/docker-compose.yml (copied from deployment.artifacts[].path)
   + readme.md (copied from README.md)
```

- It is transformed by the external GitHub Action `manoir-app/manoir-plugin-action` (not vendored inside this repo) into a lightweight `plugin.yaml` (`AvailablePlugin` format) plus companion artifacts, pushed to a dedicated branch in `Manoir.PluginCatalog`.
- Never change this manifest's shape or the publish pipeline without first checking `manoir-plugin-action`'s behavior; a change here likely requires a coordinated change there.
- The action does not currently copy or generate any catalog images; do not assume images are propagated automatically.
- The `catalog.contributions` block of `manoir.plugin.yaml` only produces a lightweight `announcedContributions` summary (kind + labels) in the catalog. It is not parsed by any .NET code. The real admin navigation source of truth is a hand-written `XxxPluginDescriptorProvider.cs` class; keep both in sync manually.
- If you are not sure whether this manifest is still used, whether it is safe to change, or what a given field does, STOP and ask the user to confirm instead of assuming it is dead code.