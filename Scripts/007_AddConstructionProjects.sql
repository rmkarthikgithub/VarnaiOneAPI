SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228083500_AddConstructionProjects'
)
BEGIN
    IF OBJECT_ID(N'[property].[ConstructionProjects]', N'U') IS NULL
    BEGIN
        CREATE TABLE [property].[ConstructionProjects] (
            [Id] uniqueidentifier NOT NULL,
            [PropertyId] uniqueidentifier NULL,
            [ProjectName] nvarchar(180) NOT NULL,
            [ProjectType] nvarchar(40) NOT NULL DEFAULT N'HouseConstruction',
            [Location] nvarchar(300) NULL,
            [ContractorName] nvarchar(150) NULL,
            [ContractorPhone] nvarchar(25) NULL,
            [EngineerOrArchitect] nvarchar(150) NULL,
            [AreaSqFt] decimal(12,2) NULL,
            [BudgetAmount] decimal(16,2) NOT NULL DEFAULT 0,
            [StartDate] date NOT NULL,
            [TargetEndDate] date NULL,
            [CompletedDate] date NULL,
            [Status] nvarchar(20) NOT NULL DEFAULT N'InProgress',
            [Notes] nvarchar(2000) NULL,
            [FamilyId] nvarchar(64) NOT NULL,
            [CreatedAt] datetime2 NOT NULL,
            [UpdatedAt] datetime2 NULL,
            [CreatedBy] nvarchar(128) NOT NULL,
            [UpdatedBy] nvarchar(128) NULL,
            [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
            [DeletedAt] datetime2 NULL,
            [DeletedBy] nvarchar(128) NULL,
            [RowVersion] rowversion NOT NULL,
            CONSTRAINT [PK_ConstructionProjects] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_ConstructionProjects_Properties_PropertyId] FOREIGN KEY ([PropertyId])
                REFERENCES [property].[Properties] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ConstructionProjects_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[property].[ConstructionProjects]')
    )
        CREATE INDEX [IX_ConstructionProjects_FamilyId_IsDeleted]
            ON [property].[ConstructionProjects] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ConstructionProjects_FamilyId_Status'
          AND object_id = OBJECT_ID(N'[property].[ConstructionProjects]')
    )
        CREATE INDEX [IX_ConstructionProjects_FamilyId_Status]
            ON [property].[ConstructionProjects] ([FamilyId], [Status]);

    IF OBJECT_ID(N'[property].[ConstructionExpenses]', N'U') IS NULL
    BEGIN
        CREATE TABLE [property].[ConstructionExpenses] (
            [Id] uniqueidentifier NOT NULL,
            [ProjectId] uniqueidentifier NOT NULL,
            [ExpenseDate] date NOT NULL,
            [Category] nvarchar(60) NOT NULL DEFAULT N'Materials',
            [Stage] nvarchar(80) NULL,
            [Description] nvarchar(250) NOT NULL,
            [VendorOrWorker] nvarchar(150) NULL,
            [Quantity] decimal(12,3) NULL,
            [Unit] nvarchar(30) NULL,
            [UnitRate] decimal(14,2) NULL,
            [Amount] decimal(16,2) NOT NULL DEFAULT 0,
            [PaidAmount] decimal(16,2) NOT NULL DEFAULT 0,
            [PaymentMode] nvarchar(40) NULL,
            [BillNumber] nvarchar(80) NULL,
            [IsPaid] bit NOT NULL DEFAULT CAST(1 AS bit),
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
            CONSTRAINT [PK_ConstructionExpenses] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_ConstructionExpenses_ConstructionProjects_ProjectId] FOREIGN KEY ([ProjectId])
                REFERENCES [property].[ConstructionProjects] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ConstructionExpenses_FamilyId_IsDeleted'
          AND object_id = OBJECT_ID(N'[property].[ConstructionExpenses]')
    )
        CREATE INDEX [IX_ConstructionExpenses_FamilyId_IsDeleted]
            ON [property].[ConstructionExpenses] ([FamilyId], [IsDeleted]);

    IF NOT EXISTS (
        SELECT 1 FROM sys.indexes
        WHERE name = N'IX_ConstructionExpenses_FamilyId_ProjectId_ExpenseDate'
          AND object_id = OBJECT_ID(N'[property].[ConstructionExpenses]')
    )
        CREATE INDEX [IX_ConstructionExpenses_FamilyId_ProjectId_ExpenseDate]
            ON [property].[ConstructionExpenses] ([FamilyId], [ProjectId], [ExpenseDate]);

    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228083500_AddConstructionProjects', N'10.0.12');
END;

COMMIT;
GO
