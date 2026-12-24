BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224161026_AddMonthlyBudgetItems'
)
BEGIN
    CREATE TABLE [finance].[MonthlyBudgetItems] (
        [Id] uniqueidentifier NOT NULL,
        [Year] int NOT NULL,
        [Month] int NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Category] nvarchar(40) NOT NULL,
        [SourceEntityId] uniqueidentifier NULL,
        [DueDate] date NULL,
        [DueAmount] decimal(14,2) NOT NULL,
        [IsPaid] bit NOT NULL DEFAULT CAST(0 AS bit),
        [PaidDate] date NULL,
        [AmountPaid] decimal(14,2) NOT NULL,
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
        CONSTRAINT [PK_MonthlyBudgetItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224161026_AddMonthlyBudgetItems'
)
BEGIN
    CREATE INDEX [IX_MonthlyBudgetItems_FamilyId_IsDeleted] ON [finance].[MonthlyBudgetItems] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224161026_AddMonthlyBudgetItems'
)
BEGIN
    CREATE INDEX [IX_MonthlyBudgetItems_FamilyId_Year_Month_Category] ON [finance].[MonthlyBudgetItems] ([FamilyId], [Year], [Month], [Category]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224161026_AddMonthlyBudgetItems'
)
BEGIN
    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224161026_AddMonthlyBudgetItems', N'10.0.12');
END;

COMMIT;
GO

