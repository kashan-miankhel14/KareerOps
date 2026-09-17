-- SQL Server 2025 conceptual starter schema.
-- Split migrations by owning service in implementation. Tenant-owned tables are scoped from the first hosted migration.

IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'identity') EXEC(N'CREATE SCHEMA [identity]');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'billing') EXEC(N'CREATE SCHEMA [billing]');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'profile') EXEC(N'CREATE SCHEMA [profile]');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'opportunity') EXEC(N'CREATE SCHEMA [opportunity]');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'application') EXEC(N'CREATE SCHEMA [application]');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'workflow') EXEC(N'CREATE SCHEMA [workflow]');
IF NOT EXISTS (SELECT 1 FROM sys.schemas WHERE name = N'audit') EXEC(N'CREATE SCHEMA [audit]');
GO

CREATE TABLE [identity].[tenants] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [name] NVARCHAR(200) NOT NULL,
  [status] NVARCHAR(40) NOT NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_tenants_created_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [identity].[workspace_memberships] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [user_id] UNIQUEIDENTIFIER NOT NULL,
  [role] NVARCHAR(40) NOT NULL,
  [status] NVARCHAR(40) NOT NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_memberships_created_at] DEFAULT SYSUTCDATETIME(),
  CONSTRAINT [uq_workspace_memberships_tenant_user] UNIQUE ([tenant_id], [user_id])
);

CREATE TABLE [profile].[candidate_profiles] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [version] INT NOT NULL CONSTRAINT [df_candidate_profiles_version] DEFAULT 1,
  [display_name] NVARCHAR(200) NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_candidate_profiles_created_at] DEFAULT SYSUTCDATETIME(),
  [updated_at] DATETIME2 NOT NULL CONSTRAINT [df_candidate_profiles_updated_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [profile].[evidence] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [evidence_type] NVARCHAR(100) NOT NULL,
  [source] NVARCHAR(200) NOT NULL,
  [description] NVARCHAR(MAX) NOT NULL,
  [status] NVARCHAR(40) NOT NULL,
  [metadata_json] NVARCHAR(MAX) NOT NULL CONSTRAINT [df_evidence_metadata] DEFAULT N'{}',
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_evidence_created_at] DEFAULT SYSUTCDATETIME(),
  CONSTRAINT [ck_evidence_metadata_json] CHECK (ISJSON([metadata_json]) = 1)
);

CREATE TABLE [profile].[claims] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [claim_type] NVARCHAR(100) NOT NULL,
  [subject] NVARCHAR(200) NOT NULL,
  [normalized_value] NVARCHAR(MAX) NULL,
  [status] NVARCHAR(40) NOT NULL,
  [confidence] DECIMAL(5,4) NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_claims_created_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [opportunity].[opportunities] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [title] NVARCHAR(500) NOT NULL,
  [company_name] NVARCHAR(500) NULL,
  [description] NVARCHAR(MAX) NULL,
  [source] NVARCHAR(100) NOT NULL,
  [source_url] NVARCHAR(2048) NULL,
  [published_at] DATETIME2 NULL,
  [expires_at] DATETIME2 NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_opportunities_created_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [application].[applications] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [opportunity_id] UNIQUEIDENTIFIER NOT NULL,
  [status] NVARCHAR(40) NOT NULL,
  [version] INT NOT NULL CONSTRAINT [df_applications_version] DEFAULT 1,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_applications_created_at] DEFAULT SYSUTCDATETIME(),
  [updated_at] DATETIME2 NOT NULL CONSTRAINT [df_applications_updated_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [workflow].[action_items] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [action_type] NVARCHAR(100) NOT NULL,
  [priority] NVARCHAR(40) NOT NULL,
  [title] NVARCHAR(500) NOT NULL,
  [related_entity_type] NVARCHAR(100) NULL,
  [related_entity_id] UNIQUEIDENTIFIER NULL,
  [due_at] DATETIME2 NULL,
  [status] NVARCHAR(40) NOT NULL,
  [deduplication_key] NVARCHAR(500) NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_action_items_created_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [workflow].[approval_requests] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [approval_type] NVARCHAR(100) NOT NULL,
  [target_type] NVARCHAR(100) NOT NULL,
  [target_id] UNIQUEIDENTIFIER NOT NULL,
  [target_version] INT NULL,
  [status] NVARCHAR(40) NOT NULL,
  [expires_at] DATETIME2 NULL,
  [created_at] DATETIME2 NOT NULL CONSTRAINT [df_approval_requests_created_at] DEFAULT SYSUTCDATETIME()
);

CREATE TABLE [audit].[outbox_messages] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NOT NULL,
  [event_type] NVARCHAR(300) NOT NULL,
  [aggregate_type] NVARCHAR(100) NOT NULL,
  [aggregate_id] UNIQUEIDENTIFIER NOT NULL,
  [payload_json] NVARCHAR(MAX) NOT NULL,
  [occurred_at] DATETIME2 NOT NULL,
  [published_at] DATETIME2 NULL,
  CONSTRAINT [ck_outbox_payload_json] CHECK (ISJSON([payload_json]) = 1)
);

CREATE TABLE [billing].[usage_ledger] (
  [id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
  [tenant_id] UNIQUEIDENTIFIER NOT NULL REFERENCES [identity].[tenants]([id]),
  [owner_user_id] UNIQUEIDENTIFIER NULL,
  [metric] NVARCHAR(100) NOT NULL,
  [quantity] DECIMAL(18,6) NOT NULL,
  [unit] NVARCHAR(40) NOT NULL,
  [source_type] NVARCHAR(100) NOT NULL,
  [source_id] UNIQUEIDENTIFIER NULL,
  [occurred_at] DATETIME2 NOT NULL CONSTRAINT [df_usage_ledger_occurred_at] DEFAULT SYSUTCDATETIME()
);

CREATE INDEX [ix_candidate_profiles_tenant_owner] ON [profile].[candidate_profiles] ([tenant_id], [owner_user_id]);
CREATE INDEX [ix_opportunities_tenant_owner] ON [opportunity].[opportunities] ([tenant_id], [owner_user_id]);
CREATE INDEX [ix_applications_tenant_owner] ON [application].[applications] ([tenant_id], [owner_user_id]);
CREATE INDEX [ix_action_items_tenant_owner] ON [workflow].[action_items] ([tenant_id], [owner_user_id]);
CREATE INDEX [ix_usage_ledger_tenant_time] ON [billing].[usage_ledger] ([tenant_id], [occurred_at]);
