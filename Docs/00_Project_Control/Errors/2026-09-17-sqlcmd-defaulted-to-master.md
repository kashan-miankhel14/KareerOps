# Error: SQL migration verification queried the master database

**Date:** 2026-09-17  
**Status:** Resolved  
**Area:** Database

## Symptom

A SQL Server migration-history query returned `Invalid object name 'KareerOps.__EFMigrationsHistory'`.

## Evidence

The query ran through `sqlcmd` without its `-d KareerOps` database argument, so SQL Server used the default `master` database.

## Root cause

The database name was included in the table reference instead of selected as the connection database. The EF migration-history table is created inside the KareerOps database.

## Correction

Use `sqlcmd ... -d KareerOps -Q "SELECT MigrationId FROM __EFMigrationsHistory ..."`.

## Verification

The corrected command lists the Phase 4 migration from `KareerOps.__EFMigrationsHistory` on 2026-09-17.

## Prevention

Every SQL Server operational query must explicitly select its target database with `-d`.
