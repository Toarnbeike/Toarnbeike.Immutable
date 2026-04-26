# Toarnbeike.State

Immutable state and mutation engine for building applications with explicit, predictable state transitions.

## Why "State"?

Traditional “data access” libraries focus on reading and writing data.
`Toarnbeike.State` takes a different approach:

> The application is modeled as a single, in-memory state, and all changes to that state are expressed as mutations.

This shifts the focus from *where data is stored* to *how state evolves*.

## Core idea

Instead of:
- mutating entities directly
- relying on implicit side effects
- throwing exceptions

You explicitly:
- Load state through repositories
- Describe changes as mutations
- Apply those mutations inside a controlled unit of work
- Fail fast using Result

## Scope

`Toarnbeike.State` provides:

- Domain modelling building blocks
- In-memory application state (DataStorage)
- Repository abstractions and implementations
- Mutation model (explicit state changes)
- Unit of Work (transactional boundary with rollback)
- Integration points for persistence (e.g. JSON)

It intentionally does not include:

- UI concerns
- Transport (HTTP, messaging)
- Validation frameworks (e.g. FluentValidation)
- Dispatching

## Design principles
### Immutable by default

State is treated as immutable from the outside.
All changes go through controlled mutation flows.

### Explicit mutations

Changes are first-class citizens:
- traceable
- reversible
- composable

### Fail-fast

All operations return `Result`.
The first failure stops execution and triggers rollback.

### Single source of truth

All application data lives in a single in-memory state container.

## Relationship to other Toarnbeike packages

- `Toarnbeike.Results`: Provides the `Result` type used for all operations.
- `Toarnbeike.Results.Ensure`: Used to enforce invariants before mutations are applied.
- `Toarnbeike.Dispatch`: Coordinates application flows (commands/queries). Pipeline behaviour starts and completes a Unit of Work.
- `Toarnbeike.Optional` and `Toarnbeike.Unions`: Used for richer modeling of absence and alternatives within domain logic.

## Conclusion

> Model your application as state, and evolve it through explicit, controlled mutations.