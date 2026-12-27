BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227150000_AddCreditCardsAndStatements'
)
BEGIN
    IF OBJECT_ID(N'[loans].[CreditCards]', N'U') IS NULL
    BEGIN
        CREATE TABLE [loans].[CreditCards] (
            [Id] uniqueidentifier NOT NULL,
            [FamilyMemberId] uniqueidentifier NULL,
            [BankName] nvarchar(150) NOT NULL,
            [CardName] nvarchar(150) NOT NULL,
            [CardLast4] nvarchar(8) NOT NULL DEFAULT N'',
            [CreditLimit] decimal(16,2) NOT NULL DEFAULT 0,
            [StatementDay] int NOT NULL DEFAULT 1,
            [DueDay] int NOT NULL DEFAULT 20,
            [TotalOutstanding] decimal(16,2) NOT NULL DEFAULT 0,
            [MonthlyEmiAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [MinimumAmountDue] decimal(14,2) NOT NULL DEFAULT 0,
            [CurrentDueDate] date NULL,
            [LastStatementDate] date NULL,
            [RewardPoints] int NULL,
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
            CONSTRAINT [PK_CreditCards] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_CreditCards_Members_FamilyMemberId] FOREIGN KEY ([FamilyMemberId])
                REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_CreditCards_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[loans].[CreditCards]')
    )
        CREATE INDEX [IX_CreditCards_FamilyId_IsDeleted]
            ON [loans].[CreditCards] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_CreditCards_FamilyId_Status_CurrentDueDate'
          AND object_id = OBJECT_ID(N'[loans].[CreditCards]')
    )
        CREATE INDEX [IX_CreditCards_FamilyId_Status_CurrentDueDate]
            ON [loans].[CreditCards] ([FamilyId], [Status], [CurrentDueDate]);

    IF OBJECT_ID(N'[loans].[CreditCardStatements]', N'U') IS NULL
    BEGIN
        CREATE TABLE [loans].[CreditCardStatements] (
            [Id] uniqueidentifier NOT NULL,
            [CreditCardId] uniqueidentifier NOT NULL,
            [StatementDate] date NOT NULL,
            [BillingPeriodStart] date NULL,
            [BillingPeriodEnd] date NULL,
            [PaymentDueDate] date NULL,
            [TotalAmountDue] decimal(16,2) NOT NULL DEFAULT 0,
            [MinimumAmountDue] decimal(14,2) NOT NULL DEFAULT 0,
            [MonthlyEmiAmount] decimal(14,2) NOT NULL DEFAULT 0,
            [PaidAmount] decimal(16,2) NOT NULL DEFAULT 0,
            [PaidDate] date NULL,
            [CreditLimitSnapshot] decimal(16,2) NULL,
            [AvailableCreditSnapshot] decimal(16,2) NULL,
            [Status] nvarchar(20) NOT NULL DEFAULT N'Unpaid',
            [SourceFileName] nvarchar(260) NULL,
            [ParsedSummaryJson] nvarchar(max) NULL,
            [Notes] nvarchar(1000) NULL,
            [FamilyId] nvarchar(64) NOT NULL,
            [CreatedAt] datetime2 NOT NULL,
            [UpdatedAt] datetime2 NULL,
            [CreatedBy] nvarchar(128) NOT NULL,
            [UpdatedBy] nvarchar(128) NULL,
            [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
            [DeletedAt] datetime2 NULL,
            [DeletedBy] nvarchar(128) NULL,
            [RowVersion] rowversion NOT NULL,
            CONSTRAINT [PK_CreditCardStatements] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_CreditCardStatements_CreditCards_CreditCardId] FOREIGN KEY ([CreditCardId])
                REFERENCES [loans].[CreditCards] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_CreditCardStatements_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[loans].[CreditCardStatements]')
    )
        CREATE INDEX [IX_CreditCardStatements_FamilyId_IsDeleted]
            ON [loans].[CreditCardStatements] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_CreditCardStatements_FamilyId_CreditCardId_StatementDate'
          AND object_id = OBJECT_ID(N'[loans].[CreditCardStatements]')
    )
        CREATE INDEX [IX_CreditCardStatements_FamilyId_CreditCardId_StatementDate]
            ON [loans].[CreditCardStatements] ([FamilyId], [CreditCardId], [StatementDate]);

    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227150000_AddCreditCardsAndStatements', N'10.0.12');
END;

COMMIT;
GO
