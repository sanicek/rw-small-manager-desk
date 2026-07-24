# Design

## Purpose

Colony Manager Redux's basic manager desk and manager desk each occupy a 3x1
footprint, forcing disproportionately large manager workspaces. Small Manager
Desk will make those two desks 1x1 while preserving their existing function.

The bootstrap scope is repository setup only. No gameplay patch exists yet.

## Runtime model

The planned package is declarative XML for RimWorld 1.6. A later gameplay branch
will patch only the `size` fields of Colony Manager Redux Defs
`CM_BasicManagerStation` and `CM_ManagerStation` from `(3,1)` to `(1,1)`.

`CMR_ManagingSpot` is already 1x1 and is outside scope. `CM_AIManager` is not a
desk and is outside scope. Draw size, interaction-cell placement, costs, stats,
research, power, materials, and components remain owned by Colony Manager Redux.

## Durable contracts

Treat the following as compatibility-sensitive once published:

- RimWorld package ID `sanicek.smallmanagerdesk`
- Stable component and translation prefix `SmallManagerDesk`
- Patched dependency Def identities `CM_BasicManagerStation` and `CM_ManagerStation`
- The narrow 1x1 footprint change with no replacement Defs or new saved data
- Supported RimWorld version folder `1.6`

Prefer additions and migrations over renaming or reinterpreting persisted
identity. A deliberate break requires a major version and explicit update risk.

## Integration decisions

Colony Manager Redux (`ilyvion.colonymanagerredux`) is required and loads first.
The planned XML patch will address its existing Defs directly. No optional mod,
C# assembly, Harmony patch, reflection access, or redistributed dependency is
needed.

## Failure behavior

RimWorld reports the declared dependency when Colony Manager Redux is missing.
If either target Def is renamed or removed by an incompatible dependency update,
the XML patch should fail visibly during Def loading rather than silently alter
an unintended building. There is no configuration or partial runtime fallback.
