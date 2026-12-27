SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227180000_AddChitFunds'
)
BEGIN
    IF OBJECT_ID(N'[wealth].[ChitFunds]', N'U') IS NULL
    BEGIN
        CREATE TABLE [wealth].[ChitFunds] (
            [Id] uniqueidentifier NOT NULL,
            [FamilyMemberId] uniqueidentifier NULL,
            [ChitName] nvarchar(150) NOT NULL,
            [OrganizerName] nvarchar(150) NULL,
            [OrganizerPhone] nvarchar(25) NULL,
            [TotalChitValue] decimal(16,2) NOT NULL DEFAULT 0,
            [TotalMonths] int NOT NULL,
            [MemberCount] int NOT NULL,
            [HasAgentMonth] bit NOT NULL DEFAULT CAST(1 AS bit),
            [AgentMonthNumber] int NULL,
            [BaseMonthlyAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [ShareMethod] nvarchar(30) NOT NULL DEFAULT N'RemainingMembers',
            [StartDate] date NOT NULL,
            [DueDay] int NOT NULL DEFAULT 5,
            [MyTakenMonthNumber] int NULL,
            [MyTakenAmount] decimal(16,2) NULL,
            [Status] nvarchar(20) NOT NULL DEFAULT N'Active',
            [Notes] nvarchar(2048) NULL,
            [FamilyId] nvarchar(64) NOT NULL,
            [CreatedAt] datetime2 NOT NULL,
            [UpdatedAt] datetime2 NULL,
            [CreatedBy] nvarchar(128) NOT NULL,
            [UpdatedBy] nvarchar(128) NULL,
            [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
            [DeletedAt] datetime2 NULL,
            [DeletedBy] nvarchar(128) NULL,
            [RowVersion] rowversion NOT NULL,
            CONSTRAINT [PK_ChitFunds] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_ChitFunds_Members_FamilyMemberId] FOREIGN KEY ([FamilyMemberId])
                REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ChitFunds_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[wealth].[ChitFunds]')
    )
        CREATE INDEX [IX_ChitFunds_FamilyId_IsDeleted]
            ON [wealth].[ChitFunds] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ChitFunds_FamilyId_Status'
          AND object_id = OBJECT_ID(N'[wealth].[ChitFunds]')
    )
        CREATE INDEX [IX_ChitFunds_FamilyId_Status]
            ON [wealth].[ChitFunds] ([FamilyId], [Status]);

    IF OBJECT_ID(N'[wealth].[ChitFundPayments]', N'U') IS NULL
    BEGIN
        CREATE TABLE [wealth].[ChitFundPayments] (
            [Id] uniqueidentifier NOT NULL,
            [ChitFundId] uniqueidentifier NOT NULL,
            [MonthNumber] int NOT NULL,
            [DueDate] date NOT NULL,
            [IsAgentMonth] bit NOT NULL DEFAULT CAST(0 AS bit),
            [WinnerName] nvarchar(150) NULL,
            [IsTakenByMe] bit NOT NULL DEFAULT CAST(0 AS bit),
            [CallAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [PayoutAmount] decimal(16,2) NOT NULL DEFAULT 0,
            [EligibleShareCount] int NOT NULL DEFAULT 0,
            [ShareAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [IsShareOverridden] bit NOT NULL DEFAULT CAST(0 AS bit),
            [PayableAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [PaidAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [PaidDate] date NULL,
            [IsPaid] bit NOT NULL DEFAULT CAST(0 AS bit),
            [Notes] nvarchar(500) NULL,
            [FamilyId] nvarchar(64) NOT NULL,
            [CreatedAt] datetime2 NOT NULL,
            [UpdatedAt] datetime2 NULL,
            [CreatedBy] nvarchar(128) NOT NULL,
            [UpdatedBy] nvarchar(128) NULL,
            [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
            [DeletedAt] datetime2 NULL,
            [DeletedBy] nvarchar(128) NULL,
            [RowVersion] rowversion NOT NULL,
            CONSTRAINT [PK_ChitFundPayments] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_ChitFundPayments_ChitFunds_ChitFundId] FOREIGN KEY ([ChitFundId])
                REFERENCES [wealth].[ChitFunds] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ChitFundPayments_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[wealth].[ChitFundPayments]')
    )
        CREATE INDEX [IX_ChitFundPayments_FamilyId_IsDeleted]
            ON [wealth].[ChitFundPayments] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ChitFundPayments_FamilyId_ChitFundId_MonthNumber'
          AND object_id = OBJECT_ID(N'[wealth].[ChitFundPayments]')
    )
        CREATE UNIQUE INDEX [IX_ChitFundPayments_FamilyId_ChitFundId_MonthNumber]
            ON [wealth].[ChitFundPayments] ([FamilyId], [ChitFundId], [MonthNumber])
            WHERE [IsDeleted] = 0;

    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227180000_AddChitFunds', N'10.0.12');
END;

COMMIT;
GO
