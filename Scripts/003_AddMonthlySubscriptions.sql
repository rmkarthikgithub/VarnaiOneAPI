BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227070000_AddMonthlySubscriptions'
)
BEGIN
    IF OBJECT_ID(N'[finance].[MonthlySubscriptions]', N'U') IS NULL
    BEGIN
        CREATE TABLE [finance].[MonthlySubscriptions] (
            [Id] uniqueidentifier NOT NULL,
            [Name] nvarchar(200) NOT NULL,
            [Category] nvarchar(40) NOT NULL,
            [Provider] nvarchar(150) NULL,
            [Amount] decimal(14,2) NOT NULL,
            [BillingDay] int NOT NULL DEFAULT 1,
            [PaymentMode] nvarchar(50) NULL,
            [IsAutoPay] bit NOT NULL DEFAULT CAST(0 AS bit),
            [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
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
            CONSTRAINT [PK_MonthlySubscriptions] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_MonthlySubscriptions_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[finance].[MonthlySubscriptions]')
    )
        CREATE INDEX [IX_MonthlySubscriptions_FamilyId_IsDeleted]
            ON [finance].[MonthlySubscriptions] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_MonthlySubscriptions_FamilyId_IsActive_Category'
          AND object_id = OBJECT_ID(N'[finance].[MonthlySubscriptions]')
    )
        CREATE INDEX [IX_MonthlySubscriptions_FamilyId_IsActive_Category]
            ON [finance].[MonthlySubscriptions] ([FamilyId], [IsActive], [Category]);

    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227070000_AddMonthlySubscriptions', N'10.0.12');
END;

COMMIT;
GO
