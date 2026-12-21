# Changelog

All notable changes to `Pure.RelationalSchema.Storage.PostgreSQL.Migration` are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.1.0-preview.2.0.0] - 2026-12-21

### Changed

- **Breaking:** updated `Pure.RelationalSchema.Storage.PostgreSQL.Creation` to `0.1.0-preview.2.0.0`, which brings `Pure.RelationalSchema.HashCodes` 4.0.0 and `Pure.HashCodes` 3.0.0. Every hash value changes, so the PostgreSQL name of every schema, table, column, index and foreign key changes as well: storage created by an earlier release is not found under the new names, and migrating it creates empty target storage. Storage is not carried over between previews or majors; recreate or re-project it after upgrading (#31 was closed as not planned).
- **Breaking:** index columns are now hashed in order, so reordering the columns of an index changes the `TableHash` of its table. Migrating such a table without an explicit `TableMapping` drops its rows; map the table to keep them.
- **Breaking:** `PostgreSqlMigratedSchema.Equals` now throws `NotSupportedException`, and so do `GetHashCode` and `ToString`, as in Pure.Primitives. Before, `Equals` returned `true` for the same instance and `false` for `null`, and `ToString` ran the whole migration.
- **Breaking:** `SchemaMigration`, `TableMapping` and `ColumnMapping` now throw `NotSupportedException` from `Equals`, `GetHashCode` and `ToString`. Before, `GetHashCode` and `ToString` threw only through the wrapped schema, table or column, and `Equals` returned `true` for the same instance and `false` for `null`. This also affects `==` and `!=` and APIs that call `Equals` internally, such as `List<T>.Contains`.
- Bump `Pure.RelationalSchema.Storage.PostgreSQL.Creation` from 0.1.0-preview.1.0.0 to 0.1.0-preview.2.0.0 (with it `Pure.Primitives` 4.1.0, `Pure.RelationalSchema` 3.0.0 and `Pure.RelationalSchema.HashCodes` 4.0.0).

### Fixed

- Migrating no longer fails with `2BP01 cannot drop table ... because other objects depend on it` when a table replaced through an explicit `TableMapping` is referenced by a foreign key (#25). Every foreign key whose referencing or referenced table is dropped is now dropped first and created again by the creation step, so the rows of the mapped table and of the referencing table are kept.
- Calling `ToString` on a `PostgreSqlMigratedSchema`, or inspecting one in the debugger, no longer runs the migration.

## [0.1.0-preview.1.0.0] - 2026-11-11

### Added

- Support for .NET 11: the package now targets `net8.0`, `net9.0`, `net10.0` and `net11.0`.

### Changed

- Update `Pure.RelationalSchema.Storage.PostgreSQL.Creation` to `0.1.0-preview.1.0.0` and `Pure.RelationalSchema.Migration.Abstractions` to `0.1.0-preview.0.2.0`.
- CI builds and tests with the .NET 11 SDK.

## [0.1.0-preview.0.1.0] - 2026-10-26

### Added

- Schema migration: `PostgreSqlMigratedSchema` lazily migrates the stored data of a source schema to a target schema. One `DO` block drops foreign keys, indexes, tables and columns missing from the target, renames mapped columns and changes their type with a cast, adds new columns filled with the column type's default value, and renames tables and the schema; `PostgreSqlCreatedSchema` then creates the new tables, indexes and foreign keys. A source that was never stored yields empty target storage.
- `TableMapping` and `ColumnMapping` pair changed tables and columns, implementing `ITableMapping` and `IColumnMapping` from `Pure.RelationalSchema.Migration.Abstractions`. Unchanged tables and columns map themselves; invalid or duplicate mappings throw `ArgumentException`.
- `SchemaMigration` implements `ISchemaMigration`, the whole migration as one value; `PostgreSqlMigratedSchema(ISchemaMigration, IDbConnection)` runs it, so migrations can be stored as data and replayed.
