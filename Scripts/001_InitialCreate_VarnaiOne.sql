IF OBJECT_ID(N'[audit].[__EFMigrationsHistory]') IS NULL
BEGIN
    IF SCHEMA_ID(N'audit') IS NULL EXEC(N'CREATE SCHEMA [audit];');
    CREATE TABLE [audit].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'audit') IS NULL EXEC(N'CREATE SCHEMA [audit];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'home') IS NULL EXEC(N'CREATE SCHEMA [home];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'wealth') IS NULL EXEC(N'CREATE SCHEMA [wealth];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'family') IS NULL EXEC(N'CREATE SCHEMA [family];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'directory') IS NULL EXEC(N'CREATE SCHEMA [directory];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'nutri') IS NULL EXEC(N'CREATE SCHEMA [nutri];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'alerts') IS NULL EXEC(N'CREATE SCHEMA [alerts];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'loans') IS NULL EXEC(N'CREATE SCHEMA [loans];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'finance') IS NULL EXEC(N'CREATE SCHEMA [finance];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'property') IS NULL EXEC(N'CREATE SCHEMA [property];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'vehicles') IS NULL EXEC(N'CREATE SCHEMA [vehicles];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'memories') IS NULL EXEC(N'CREATE SCHEMA [memories];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    IF SCHEMA_ID(N'insurance') IS NULL EXEC(N'CREATE SCHEMA [insurance];');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [audit].[ActivityLogs] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(128) NOT NULL,
        [UserName] nvarchar(150) NULL,
        [Action] nvarchar(30) NOT NULL,
        [Module] nvarchar(80) NOT NULL,
        [EntityName] nvarchar(120) NULL,
        [EntityId] nvarchar(128) NULL,
        [HttpMethod] nvarchar(16) NULL,
        [RequestPath] nvarchar(500) NULL,
        [StatusCode] int NULL,
        [IpAddress] nvarchar(64) NULL,
        [UserAgent] nvarchar(500) NULL,
        [CorrelationId] nvarchar(100) NULL,
        [ChangedFieldsJson] nvarchar(max) NULL,
        [MetadataJson] nvarchar(max) NULL,
        [OccurredAtUtc] datetime2 NOT NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ActivityLogs] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [directory].[Contacts] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Role] nvarchar(40) NOT NULL,
        [CompanyName] nvarchar(180) NULL,
        [Phone] nvarchar(25) NOT NULL,
        [AlternatePhone] nvarchar(25) NULL,
        [Email] nvarchar(200) NULL,
        [Location] nvarchar(200) NULL,
        [Rating] decimal(2,1) NULL,
        [IsPreferred] bit NOT NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Contacts] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [alerts].[DevicePushTokens] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(128) NOT NULL,
        [DevicePlatform] nvarchar(20) NOT NULL,
        [FcmToken] nvarchar(512) NOT NULL,
        [DeviceName] nvarchar(150) NULL,
        [LastSeenAt] datetime2 NOT NULL,
        [IsActive] bit NOT NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DevicePushTokens] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [nutri].[DietaryGuidelines] (
        [Id] uniqueidentifier NOT NULL,
        [Topic] nvarchar(150) NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [KeyTakeaways] nvarchar(max) NOT NULL,
        [DisplayOrder] int NOT NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_DietaryGuidelines] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [home].[ElectricityBills] (
        [Id] uniqueidentifier NOT NULL,
        [BillingYear] int NOT NULL,
        [BillingMonth] int NOT NULL,
        [ConsumerNumber] nvarchar(60) NULL,
        [UnitsConsumed] decimal(10,2) NOT NULL,
        [BillAmount] decimal(14,2) NOT NULL,
        [ElectricalMaintenanceCost] decimal(14,2) NOT NULL,
        [DueDate] date NULL,
        [PaidDate] date NULL,
        [Status] nvarchar(20) NOT NULL,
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
        CONSTRAINT [PK_ElectricityBills] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[ExpenseTypes] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(120) NOT NULL,
        [NormalizedName] nvarchar(120) NOT NULL,
        [Category] nvarchar(80) NULL,
        [UsageCount] int NOT NULL,
        [IsActive] bit NOT NULL,
        [IconName] nvarchar(60) NULL,
        [ColorHex] nvarchar(16) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_ExpenseTypes] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [nutri].[KitchenInwardGroceries] (
        [Id] uniqueidentifier NOT NULL,
        [EntryDate] datetime2 NOT NULL,
        [ItemName] nvarchar(150) NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [Quantity] decimal(10,2) NOT NULL,
        [Unit] nvarchar(50) NOT NULL,
        [FarmSourceModule] nvarchar(100) NULL,
        [EstimatedCost] decimal(12,2) NOT NULL,
        [Status] nvarchar(50) NOT NULL,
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
        CONSTRAINT [PK_KitchenInwardGroceries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[LendTransactions] (
        [Id] uniqueidentifier NOT NULL,
        [PersonName] nvarchar(150) NOT NULL,
        [PersonPhone] nvarchar(25) NULL,
        [Type] nvarchar(20) NOT NULL,
        [PrincipalAmount] decimal(14,2) NOT NULL,
        [TransactionDate] date NOT NULL,
        [DueDate] date NULL,
        [PaidAmount] decimal(14,2) NOT NULL,
        [InterestRatePercent] decimal(6,3) NULL,
        [Status] nvarchar(20) NOT NULL,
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
        CONSTRAINT [PK_LendTransactions] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [family].[Members] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [DateOfBirth] date NULL,
        [Gender] nvarchar(20) NOT NULL,
        [Relationship] nvarchar(30) NOT NULL,
        [BloodGroup] nvarchar(10) NULL,
        [Phone] nvarchar(25) NULL,
        [Email] nvarchar(200) NULL,
        [IsPrimary] bit NOT NULL,
        [AvatarUrl] nvarchar(500) NULL,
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
        CONSTRAINT [PK_Members] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [property].[Properties] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(180) NOT NULL,
        [PropertyType] nvarchar(30) NOT NULL,
        [Address] nvarchar(500) NOT NULL,
        [AreaSqFt] decimal(12,2) NULL,
        [SurveyOrPlotNumber] nvarchar(100) NULL,
        [PurchaseDate] date NULL,
        [PurchasePrice] decimal(16,2) NULL,
        [CurrentEstimatedValue] decimal(16,2) NULL,
        [OwnershipNotes] nvarchar(1000) NULL,
        [PropertyTaxDueDate] date NULL,
        [AnnualPropertyTax] decimal(14,2) NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Properties] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [memories].[Trips] (
        [Id] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Destination] nvarchar(200) NOT NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NULL,
        [BudgetAmount] decimal(14,2) NULL,
        [ActualSpentAmount] decimal(14,2) NULL,
        [ItineraryNotes] nvarchar(max) NULL,
        [LinkedExpenseNotes] nvarchar(1000) NULL,
        [CoverPhotoUrl] nvarchar(1000) NULL,
        [Status] nvarchar(20) NOT NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Trips] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [nutri].[WeeklyMealPlanItems] (
        [Id] uniqueidentifier NOT NULL,
        [DayOfWeek] nvarchar(20) NOT NULL,
        [DayIndex] int NOT NULL,
        [MealType] nvarchar(60) NOT NULL,
        [MealOrder] int NOT NULL,
        [TimeWindow] nvarchar(50) NOT NULL,
        [MenuTitle] nvarchar(200) NOT NULL,
        [DetailedDescription] nvarchar(1000) NULL,
        [PrimaryGrainOrMillet] nvarchar(100) NULL,
        [KeeraiOrVegType] nvarchar(100) NULL,
        [ProteinSource] nvarchar(100) NULL,
        [IsVegetarian] bit NOT NULL,
        [PrepInstructions] nvarchar(1500) NULL,
        [IsCollagenRich] bit NOT NULL,
        [IsVitaminCRich] bit NOT NULL,
        [CollagenVitCTag] nvarchar(120) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_WeeklyMealPlanItems] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [home].[Appliances] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(180) NOT NULL,
        [Category] nvarchar(30) NOT NULL,
        [Brand] nvarchar(100) NULL,
        [ModelNumber] nvarchar(100) NULL,
        [SerialNumber] nvarchar(120) NULL,
        [RoomLocation] nvarchar(100) NULL,
        [PurchaseDate] date NULL,
        [PurchasePrice] decimal(14,2) NULL,
        [WarrantyExpiryDate] date NULL,
        [LastServiceDate] date NULL,
        [NextElectricalServiceDate] date NULL,
        [ServiceProviderId] uniqueidentifier NULL,
        [InvoiceUrl] nvarchar(1000) NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Appliances] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Appliances_Contacts_ServiceProviderId] FOREIGN KEY ([ServiceProviderId]) REFERENCES [directory].[Contacts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [home].[SolarLogs] (
        [Id] uniqueidentifier NOT NULL,
        [LogDate] date NOT NULL,
        [LogType] nvarchar(30) NOT NULL,
        [UnitsGeneratedKwh] decimal(10,2) NULL,
        [UnitsExportedKwh] decimal(10,2) NULL,
        [InverterStatus] nvarchar(120) NULL,
        [MaintenanceCost] decimal(14,2) NOT NULL,
        [TechnicianContactId] uniqueidentifier NULL,
        [NextServiceDate] date NULL,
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
        CONSTRAINT [PK_SolarLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_SolarLogs_Contacts_TechnicianContactId] FOREIGN KEY ([TechnicianContactId]) REFERENCES [directory].[Contacts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[MonthlyBudgets] (
        [Id] uniqueidentifier NOT NULL,
        [Year] int NOT NULL,
        [Month] int NOT NULL,
        [ExpenseTypeId] uniqueidentifier NULL,
        [PlannedAmount] decimal(14,2) NOT NULL,
        [AlertThresholdPercent] int NOT NULL,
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
        CONSTRAINT [PK_MonthlyBudgets] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MonthlyBudgets_ExpenseTypes_ExpenseTypeId] FOREIGN KEY ([ExpenseTypeId]) REFERENCES [finance].[ExpenseTypes] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[LendRepayments] (
        [Id] uniqueidentifier NOT NULL,
        [LendTransactionId] uniqueidentifier NOT NULL,
        [PaymentDate] date NOT NULL,
        [Amount] decimal(14,2) NOT NULL,
        [PaymentMode] nvarchar(50) NULL,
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
        CONSTRAINT [PK_LendRepayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LendRepayments_LendTransactions_LendTransactionId] FOREIGN KEY ([LendTransactionId]) REFERENCES [finance].[LendTransactions] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [wealth].[BankAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [FamilyMemberId] uniqueidentifier NOT NULL,
        [BankName] nvarchar(180) NOT NULL,
        [AccountType] nvarchar(20) NOT NULL,
        [AccountNumber] nvarchar(1024) NOT NULL,
        [AccountNumberLast4] nvarchar(8) NOT NULL,
        [Ifsc] nvarchar(20) NOT NULL,
        [Branch] nvarchar(180) NULL,
        [CustomerId] nvarchar(1024) NULL,
        [NomineeName] nvarchar(150) NULL,
        [CurrentBalance] decimal(16,2) NOT NULL,
        [IsPrimary] bit NOT NULL,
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
        CONSTRAINT [PK_BankAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BankAccounts_Members_FamilyMemberId] FOREIGN KEY ([FamilyMemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [family].[BodyMetrics] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [RecordedDate] date NOT NULL,
        [WeightKg] decimal(6,2) NOT NULL,
        [HeightCm] decimal(6,2) NOT NULL,
        [Bmi] decimal(5,2) NOT NULL,
        [NextCheckupDueDate] date NULL,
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
        CONSTRAINT [PK_BodyMetrics] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BodyMetrics_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [family].[Careers] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [Occupation] nvarchar(150) NOT NULL,
        [CompanyOrBusinessName] nvarchar(200) NULL,
        [Role] nvarchar(150) NULL,
        [Location] nvarchar(150) NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NULL,
        [IsCurrent] bit NOT NULL,
        [CompensationNotes] nvarchar(1024) NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Careers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Careers_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [family].[Education] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [InstitutionName] nvarchar(200) NOT NULL,
        [GradeOrProgram] nvarchar(100) NOT NULL,
        [AcademicYear] nvarchar(30) NOT NULL,
        [RollNumber] nvarchar(50) NULL,
        [TeacherContactName] nvarchar(150) NULL,
        [TeacherContactPhone] nvarchar(25) NULL,
        [ExamScheduleJson] nvarchar(max) NULL,
        [TermFeeDueDate] date NULL,
        [TermFeeAmount] decimal(14,2) NULL,
        [ReportCardSummary] nvarchar(2000) NULL,
        [Extracurriculars] nvarchar(1000) NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Education] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Education_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[Expenses] (
        [Id] uniqueidentifier NOT NULL,
        [ExpenseTypeId] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NULL,
        [Amount] decimal(14,2) NOT NULL,
        [ExpenseDate] date NOT NULL,
        [FrequencyType] nvarchar(20) NOT NULL,
        [PaymentMode] nvarchar(50) NULL,
        [ReferenceId] nvarchar(120) NULL,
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
        CONSTRAINT [PK_Expenses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Expenses_ExpenseTypes_ExpenseTypeId] FOREIGN KEY ([ExpenseTypeId]) REFERENCES [finance].[ExpenseTypes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Expenses_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [family].[HealthProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [Allergies] nvarchar(1000) NULL,
        [ChronicConditions] nvarchar(1000) NULL,
        [Medications] nvarchar(1500) NULL,
        [PrimaryDoctorName] nvarchar(150) NULL,
        [PrimaryDoctorPhone] nvarchar(25) NULL,
        [DoctorNotes] nvarchar(2048) NULL,
        [EmergencyNotes] nvarchar(1000) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_HealthProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HealthProfiles_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [alerts].[ImportantDates] (
        [Id] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [MemberId] uniqueidentifier NULL,
        [EventDate] date NOT NULL,
        [EventType] nvarchar(30) NOT NULL,
        [RemindBeforeDays] int NOT NULL,
        [IsRecurringYearly] bit NOT NULL,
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
        CONSTRAINT [PK_ImportantDates] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ImportantDates_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [wealth].[Investments] (
        [Id] uniqueidentifier NOT NULL,
        [FamilyMemberId] uniqueidentifier NOT NULL,
        [AssetType] nvarchar(30) NOT NULL,
        [InstitutionOrPlatform] nvarchar(180) NOT NULL,
        [FolioOrAccountRef] nvarchar(1024) NULL,
        [InvestedAmount] decimal(16,2) NOT NULL,
        [CurrentValue] decimal(16,2) NOT NULL,
        [InterestRatePercent] decimal(6,3) NULL,
        [StartDate] date NOT NULL,
        [MaturityDate] date NULL,
        [NomineeName] nvarchar(150) NULL,
        [Status] nvarchar(20) NOT NULL,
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
        CONSTRAINT [PK_Investments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Investments_Members_FamilyMemberId] FOREIGN KEY ([FamilyMemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [loans].[LoanAccounts] (
        [Id] uniqueidentifier NOT NULL,
        [FamilyMemberId] uniqueidentifier NULL,
        [LoanType] nvarchar(30) NOT NULL,
        [LenderName] nvarchar(180) NOT NULL,
        [AccountNumber] nvarchar(1024) NOT NULL,
        [AccountNumberLast4] nvarchar(8) NOT NULL,
        [PrincipalAmount] decimal(16,2) NOT NULL,
        [InterestRatePercent] decimal(6,3) NOT NULL,
        [InterestType] nvarchar(20) NOT NULL,
        [TenureMonths] int NOT NULL,
        [EmiAmount] decimal(14,2) NOT NULL,
        [EmiDueDay] int NOT NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NOT NULL,
        [OutstandingBalance] decimal(16,2) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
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
        CONSTRAINT [PK_LoanAccounts] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_LoanAccounts_Members_FamilyMemberId] FOREIGN KEY ([FamilyMemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [nutri].[MemberNutritionProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [DailyActivityLevel] nvarchar(50) NOT NULL,
        [CookedRicePortion] nvarchar(60) NOT NULL,
        [MilletDosaCount] nvarchar(60) NOT NULL,
        [CookedChickenGrams] int NOT NULL,
        [CookedFishGrams] int NOT NULL,
        [CookedMuttonGrams] int NOT NULL,
        [CurdGrams] int NOT NULL,
        [DailyCalorieTarget] int NULL,
        [DailyProteinTargetGrams] int NULL,
        [DailyWaterTargetLiters] decimal(4,2) NULL,
        [DietaryNotes] nvarchar(1000) NULL,
        [IsCalorieRestricted] bit NOT NULL,
        [IsActive] bit NOT NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MemberNutritionProfiles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemberNutritionProfiles_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [insurance].[Policies] (
        [Id] uniqueidentifier NOT NULL,
        [PolicyType] nvarchar(30) NOT NULL,
        [Provider] nvarchar(180) NOT NULL,
        [PolicyNumber] nvarchar(1024) NOT NULL,
        [PolicyNumberLast4] nvarchar(8) NOT NULL,
        [InsuredMemberId] uniqueidentifier NOT NULL,
        [NomineeName] nvarchar(150) NULL,
        [SumAssured] decimal(16,2) NOT NULL,
        [PremiumAmount] decimal(14,2) NOT NULL,
        [PaymentFrequency] nvarchar(20) NOT NULL,
        [StartDate] date NOT NULL,
        [RenewalDueDate] date NOT NULL,
        [AgentContactId] uniqueidentifier NULL,
        [DocumentUrl] nvarchar(1000) NULL,
        [Status] nvarchar(20) NOT NULL,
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
        CONSTRAINT [PK_Policies] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Policies_Contacts_AgentContactId] FOREIGN KEY ([AgentContactId]) REFERENCES [directory].[Contacts] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Policies_Members_InsuredMemberId] FOREIGN KEY ([InsuredMemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [alerts].[Reminders] (
        [Id] uniqueidentifier NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NULL,
        [TargetDate] date NOT NULL,
        [RemindBeforeDays] int NOT NULL,
        [IsRecurring] bit NOT NULL,
        [RecurrenceInterval] nvarchar(20) NOT NULL,
        [Category] nvarchar(60) NOT NULL,
        [SourceModule] nvarchar(60) NULL,
        [SourceEntityId] uniqueidentifier NULL,
        [MemberId] uniqueidentifier NULL,
        [IsCompleted] bit NOT NULL,
        [CompletedAt] datetime2 NULL,
        [LastNotifiedAt] datetime2 NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Reminders] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Reminders_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [vehicles].[Vehicles] (
        [Id] uniqueidentifier NOT NULL,
        [VehicleType] nvarchar(20) NOT NULL,
        [Make] nvarchar(100) NOT NULL,
        [Model] nvarchar(120) NOT NULL,
        [YearOfManufacture] int NULL,
        [RegistrationNumber] nvarchar(30) NULL,
        [PrimaryOwnerMemberId] uniqueidentifier NULL,
        [PurchaseDate] date NULL,
        [PurchasePrice] decimal(14,2) NULL,
        [EstimatedResalePrice] decimal(14,2) NULL,
        [CurrentOdometerKm] int NULL,
        [InsuranceExpiryDate] date NULL,
        [PucExpiryDate] date NULL,
        [NextServiceDueDate] date NULL,
        [NextServiceDueKm] int NULL,
        [FuelType] nvarchar(30) NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Vehicles] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Vehicles_Members_PrimaryOwnerMemberId] FOREIGN KEY ([PrimaryOwnerMemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [property].[Leases] (
        [Id] uniqueidentifier NOT NULL,
        [PropertyId] uniqueidentifier NOT NULL,
        [TenantName] nvarchar(150) NOT NULL,
        [TenantPhone] nvarchar(25) NULL,
        [TenantIdRef] nvarchar(1024) NULL,
        [LeaseStartDate] date NOT NULL,
        [LeaseEndDate] date NULL,
        [SecurityDeposit] decimal(14,2) NOT NULL,
        [MonthlyRent] decimal(14,2) NOT NULL,
        [RentDueDay] int NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Leases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Leases_Properties_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [property].[Properties] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [memories].[MemoryItems] (
        [Id] uniqueidentifier NOT NULL,
        [TripId] uniqueidentifier NULL,
        [MemoryDate] date NOT NULL,
        [Title] nvarchar(200) NOT NULL,
        [Description] nvarchar(2000) NULL,
        [Tags] nvarchar(500) NULL,
        [AlbumUrl] nvarchar(1000) NULL,
        [Location] nvarchar(200) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MemoryItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MemoryItems_Trips_TripId] FOREIGN KEY ([TripId]) REFERENCES [memories].[Trips] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [nutri].[DailyNutritionLogs] (
        [Id] uniqueidentifier NOT NULL,
        [MemberId] uniqueidentifier NOT NULL,
        [LogDate] date NOT NULL,
        [MealType] nvarchar(60) NOT NULL,
        [MealPlanItemId] uniqueidentifier NULL,
        [FoodDescription] nvarchar(500) NOT NULL,
        [Calories] int NULL,
        [ProteinGrams] decimal(7,2) NULL,
        [CarbsGrams] decimal(7,2) NULL,
        [FatGrams] decimal(7,2) NULL,
        [FiberGrams] decimal(7,2) NULL,
        [WaterMl] int NULL,
        [WasFollowedPlan] bit NOT NULL,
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
        CONSTRAINT [PK_DailyNutritionLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DailyNutritionLogs_Members_MemberId] FOREIGN KEY ([MemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_DailyNutritionLogs_WeeklyMealPlanItems_MealPlanItemId] FOREIGN KEY ([MealPlanItemId]) REFERENCES [nutri].[WeeklyMealPlanItems] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [home].[ApplianceServiceLogs] (
        [Id] uniqueidentifier NOT NULL,
        [ApplianceId] uniqueidentifier NOT NULL,
        [ServiceDate] date NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        [Cost] decimal(14,2) NOT NULL,
        [ServiceProviderId] uniqueidentifier NULL,
        [NextServiceDate] date NULL,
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
        CONSTRAINT [PK_ApplianceServiceLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ApplianceServiceLogs_Appliances_ApplianceId] FOREIGN KEY ([ApplianceId]) REFERENCES [home].[Appliances] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_ApplianceServiceLogs_Contacts_ServiceProviderId] FOREIGN KEY ([ServiceProviderId]) REFERENCES [directory].[Contacts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [finance].[Purchases] (
        [Id] uniqueidentifier NOT NULL,
        [PurchaseDate] date NOT NULL,
        [ItemName] nvarchar(250) NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [PurchaseChannel] nvarchar(20) NOT NULL,
        [StoreOrPlatform] nvarchar(150) NOT NULL,
        [OrderNumber] nvarchar(120) NULL,
        [Amount] decimal(14,2) NOT NULL,
        [PaymentMode] nvarchar(50) NULL,
        [PurchasedByMemberId] uniqueidentifier NULL,
        [ReturnWindowDate] date NULL,
        [WarrantyExpiryDate] date NULL,
        [InvoiceUrl] nvarchar(1000) NULL,
        [LinkedApplianceId] uniqueidentifier NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_Purchases] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Purchases_Appliances_LinkedApplianceId] FOREIGN KEY ([LinkedApplianceId]) REFERENCES [home].[Appliances] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Purchases_Members_PurchasedByMemberId] FOREIGN KEY ([PurchasedByMemberId]) REFERENCES [family].[Members] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [loans].[EmiPayments] (
        [Id] uniqueidentifier NOT NULL,
        [LoanAccountId] uniqueidentifier NOT NULL,
        [InstallmentNumber] int NOT NULL,
        [DueDate] date NOT NULL,
        [EmiAmount] decimal(14,2) NOT NULL,
        [PrincipalComponent] decimal(14,2) NOT NULL,
        [InterestComponent] decimal(14,2) NOT NULL,
        [PaidDate] date NULL,
        [PaidAmount] decimal(14,2) NULL,
        [PrepaymentAmount] decimal(14,2) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [PaymentReference] nvarchar(120) NULL,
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
        CONSTRAINT [PK_EmiPayments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_EmiPayments_LoanAccounts_LoanAccountId] FOREIGN KEY ([LoanAccountId]) REFERENCES [loans].[LoanAccounts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [loans].[GoldLoanDetails] (
        [Id] uniqueidentifier NOT NULL,
        [LoanAccountId] uniqueidentifier NOT NULL,
        [PledgedGoldWeightGrams] decimal(10,3) NOT NULL,
        [GoldPurity] nvarchar(20) NOT NULL,
        [ItemDescription] nvarchar(500) NOT NULL,
        [ReceiptNumber] nvarchar(1024) NULL,
        [ValuationAmount] decimal(14,2) NOT NULL,
        [InterestPaymentFrequency] nvarchar(20) NOT NULL,
        [RenewalOrMaturityDate] date NOT NULL,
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
        CONSTRAINT [PK_GoldLoanDetails] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_GoldLoanDetails_LoanAccounts_LoanAccountId] FOREIGN KEY ([LoanAccountId]) REFERENCES [loans].[LoanAccounts] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [vehicles].[MaintenanceLogs] (
        [Id] uniqueidentifier NOT NULL,
        [VehicleId] uniqueidentifier NOT NULL,
        [ServiceDate] date NOT NULL,
        [ServiceType] nvarchar(30) NOT NULL,
        [OdometerKm] int NULL,
        [Cost] decimal(14,2) NOT NULL,
        [ServiceProviderId] uniqueidentifier NULL,
        [NextDueDate] date NULL,
        [InvoiceUrl] nvarchar(1000) NULL,
        [Notes] nvarchar(1500) NULL,
        [FamilyId] nvarchar(64) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdatedAt] datetime2 NULL,
        [CreatedBy] nvarchar(128) NOT NULL,
        [UpdatedBy] nvarchar(128) NULL,
        [IsDeleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [DeletedAt] datetime2 NULL,
        [DeletedBy] nvarchar(128) NULL,
        [RowVersion] rowversion NOT NULL,
        CONSTRAINT [PK_MaintenanceLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MaintenanceLogs_Contacts_ServiceProviderId] FOREIGN KEY ([ServiceProviderId]) REFERENCES [directory].[Contacts] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MaintenanceLogs_Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [vehicles].[Vehicles] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE TABLE [property].[RentAndExpenseLogs] (
        [Id] uniqueidentifier NOT NULL,
        [PropertyId] uniqueidentifier NOT NULL,
        [LeaseId] uniqueidentifier NULL,
        [TransactionType] nvarchar(30) NOT NULL,
        [BillingYear] int NULL,
        [BillingMonth] int NULL,
        [Amount] decimal(14,2) NOT NULL,
        [TransactionDate] date NOT NULL,
        [DueDate] date NULL,
        [Status] nvarchar(20) NOT NULL,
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
        CONSTRAINT [PK_RentAndExpenseLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RentAndExpenseLogs_Leases_LeaseId] FOREIGN KEY ([LeaseId]) REFERENCES [property].[Leases] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RentAndExpenseLogs_Properties_PropertyId] FOREIGN KEY ([PropertyId]) REFERENCES [property].[Properties] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ActivityLogs_FamilyId_IsDeleted] ON [audit].[ActivityLogs] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ActivityLogs_FamilyId_Module_Action] ON [audit].[ActivityLogs] ([FamilyId], [Module], [Action]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ActivityLogs_FamilyId_OccurredAtUtc] ON [audit].[ActivityLogs] ([FamilyId], [OccurredAtUtc]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Appliances_FamilyId_IsDeleted] ON [home].[Appliances] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Appliances_ServiceProviderId] ON [home].[Appliances] ([ServiceProviderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ApplianceServiceLogs_ApplianceId] ON [home].[ApplianceServiceLogs] ([ApplianceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ApplianceServiceLogs_FamilyId_IsDeleted] ON [home].[ApplianceServiceLogs] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ApplianceServiceLogs_ServiceProviderId] ON [home].[ApplianceServiceLogs] ([ServiceProviderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BankAccounts_FamilyId_IsDeleted] ON [wealth].[BankAccounts] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BankAccounts_FamilyMemberId] ON [wealth].[BankAccounts] ([FamilyMemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BodyMetrics_FamilyId_IsDeleted] ON [family].[BodyMetrics] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BodyMetrics_FamilyId_MemberId_RecordedDate] ON [family].[BodyMetrics] ([FamilyId], [MemberId], [RecordedDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_BodyMetrics_MemberId] ON [family].[BodyMetrics] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Careers_FamilyId_IsDeleted] ON [family].[Careers] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Careers_MemberId] ON [family].[Careers] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contacts_FamilyId_IsDeleted] ON [directory].[Contacts] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contacts_FamilyId_Role_IsPreferred] ON [directory].[Contacts] ([FamilyId], [Role], [IsPreferred]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DailyNutritionLogs_FamilyId_IsDeleted] ON [nutri].[DailyNutritionLogs] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DailyNutritionLogs_FamilyId_MemberId_LogDate] ON [nutri].[DailyNutritionLogs] ([FamilyId], [MemberId], [LogDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DailyNutritionLogs_MealPlanItemId] ON [nutri].[DailyNutritionLogs] ([MealPlanItemId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DailyNutritionLogs_MemberId] ON [nutri].[DailyNutritionLogs] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DevicePushTokens_FamilyId_IsDeleted] ON [alerts].[DevicePushTokens] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DevicePushTokens_FamilyId_UserId_IsActive] ON [alerts].[DevicePushTokens] ([FamilyId], [UserId], [IsActive]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DietaryGuidelines_FamilyId_IsDeleted] ON [nutri].[DietaryGuidelines] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Education_FamilyId_IsDeleted] ON [family].[Education] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Education_MemberId] ON [family].[Education] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ElectricityBills_FamilyId_BillingYear_BillingMonth] ON [home].[ElectricityBills] ([FamilyId], [BillingYear], [BillingMonth]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ElectricityBills_FamilyId_IsDeleted] ON [home].[ElectricityBills] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EmiPayments_FamilyId_DueDate_Status] ON [loans].[EmiPayments] ([FamilyId], [DueDate], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EmiPayments_FamilyId_IsDeleted] ON [loans].[EmiPayments] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_EmiPayments_LoanAccountId] ON [loans].[EmiPayments] ([LoanAccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Expenses_ExpenseTypeId] ON [finance].[Expenses] ([ExpenseTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Expenses_FamilyId_ExpenseDate] ON [finance].[Expenses] ([FamilyId], [ExpenseDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Expenses_FamilyId_IsDeleted] ON [finance].[Expenses] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Expenses_MemberId] ON [finance].[Expenses] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExpenseTypes_FamilyId_IsActive_UsageCount] ON [finance].[ExpenseTypes] ([FamilyId], [IsActive], [UsageCount]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExpenseTypes_FamilyId_IsDeleted] ON [finance].[ExpenseTypes] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ExpenseTypes_FamilyId_NormalizedName] ON [finance].[ExpenseTypes] ([FamilyId], [NormalizedName]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_GoldLoanDetails_FamilyId_IsDeleted] ON [loans].[GoldLoanDetails] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_GoldLoanDetails_FamilyId_LoanAccountId] ON [loans].[GoldLoanDetails] ([FamilyId], [LoanAccountId]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_GoldLoanDetails_LoanAccountId] ON [loans].[GoldLoanDetails] ([LoanAccountId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_HealthProfiles_FamilyId_IsDeleted] ON [family].[HealthProfiles] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HealthProfiles_FamilyId_MemberId] ON [family].[HealthProfiles] ([FamilyId], [MemberId]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_HealthProfiles_MemberId] ON [family].[HealthProfiles] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ImportantDates_FamilyId_EventDate] ON [alerts].[ImportantDates] ([FamilyId], [EventDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ImportantDates_FamilyId_IsDeleted] ON [alerts].[ImportantDates] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ImportantDates_MemberId] ON [alerts].[ImportantDates] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Investments_FamilyId_AssetType_MaturityDate] ON [wealth].[Investments] ([FamilyId], [AssetType], [MaturityDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Investments_FamilyId_IsDeleted] ON [wealth].[Investments] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Investments_FamilyMemberId] ON [wealth].[Investments] ([FamilyMemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_KitchenInwardGroceries_FamilyId_IsDeleted] ON [nutri].[KitchenInwardGroceries] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Leases_FamilyId_IsDeleted] ON [property].[Leases] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Leases_PropertyId] ON [property].[Leases] ([PropertyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LendRepayments_FamilyId_IsDeleted] ON [finance].[LendRepayments] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LendRepayments_LendTransactionId] ON [finance].[LendRepayments] ([LendTransactionId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LendTransactions_FamilyId_IsDeleted] ON [finance].[LendTransactions] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LendTransactions_FamilyId_Status_DueDate] ON [finance].[LendTransactions] ([FamilyId], [Status], [DueDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanAccounts_FamilyId_IsDeleted] ON [loans].[LoanAccounts] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanAccounts_FamilyId_Status_EmiDueDay] ON [loans].[LoanAccounts] ([FamilyId], [Status], [EmiDueDay]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_LoanAccounts_FamilyMemberId] ON [loans].[LoanAccounts] ([FamilyMemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaintenanceLogs_FamilyId_IsDeleted] ON [vehicles].[MaintenanceLogs] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaintenanceLogs_ServiceProviderId] ON [vehicles].[MaintenanceLogs] ([ServiceProviderId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MaintenanceLogs_VehicleId] ON [vehicles].[MaintenanceLogs] ([VehicleId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberNutritionProfiles_FamilyId_IsDeleted] ON [nutri].[MemberNutritionProfiles] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MemberNutritionProfiles_FamilyId_MemberId] ON [nutri].[MemberNutritionProfiles] ([FamilyId], [MemberId]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemberNutritionProfiles_MemberId] ON [nutri].[MemberNutritionProfiles] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Members_FamilyId_IsDeleted] ON [family].[Members] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemoryItems_FamilyId_IsDeleted] ON [memories].[MemoryItems] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MemoryItems_TripId] ON [memories].[MemoryItems] ([TripId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MonthlyBudgets_ExpenseTypeId] ON [finance].[MonthlyBudgets] ([ExpenseTypeId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_MonthlyBudgets_FamilyId_IsDeleted] ON [finance].[MonthlyBudgets] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_MonthlyBudgets_FamilyId_Year_Month_ExpenseTypeId] ON [finance].[MonthlyBudgets] ([FamilyId], [Year], [Month], [ExpenseTypeId]) WHERE [IsDeleted] = 0');
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_AgentContactId] ON [insurance].[Policies] ([AgentContactId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_FamilyId_IsDeleted] ON [insurance].[Policies] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_FamilyId_RenewalDueDate_Status] ON [insurance].[Policies] ([FamilyId], [RenewalDueDate], [Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Policies_InsuredMemberId] ON [insurance].[Policies] ([InsuredMemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Properties_FamilyId_IsDeleted] ON [property].[Properties] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Purchases_FamilyId_IsDeleted] ON [finance].[Purchases] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Purchases_FamilyId_PurchaseDate_PurchaseChannel] ON [finance].[Purchases] ([FamilyId], [PurchaseDate], [PurchaseChannel]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Purchases_LinkedApplianceId] ON [finance].[Purchases] ([LinkedApplianceId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Purchases_PurchasedByMemberId] ON [finance].[Purchases] ([PurchasedByMemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reminders_FamilyId_IsCompleted_TargetDate] ON [alerts].[Reminders] ([FamilyId], [IsCompleted], [TargetDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reminders_FamilyId_IsDeleted] ON [alerts].[Reminders] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Reminders_MemberId] ON [alerts].[Reminders] ([MemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RentAndExpenseLogs_FamilyId_IsDeleted] ON [property].[RentAndExpenseLogs] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RentAndExpenseLogs_LeaseId] ON [property].[RentAndExpenseLogs] ([LeaseId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RentAndExpenseLogs_PropertyId] ON [property].[RentAndExpenseLogs] ([PropertyId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SolarLogs_FamilyId_IsDeleted] ON [home].[SolarLogs] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SolarLogs_FamilyId_LogDate_LogType] ON [home].[SolarLogs] ([FamilyId], [LogDate], [LogType]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_SolarLogs_TechnicianContactId] ON [home].[SolarLogs] ([TechnicianContactId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Trips_FamilyId_IsDeleted] ON [memories].[Trips] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Vehicles_FamilyId_IsDeleted] ON [vehicles].[Vehicles] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Vehicles_PrimaryOwnerMemberId] ON [vehicles].[Vehicles] ([PrimaryOwnerMemberId]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WeeklyMealPlanItems_FamilyId_DayIndex_MealOrder] ON [nutri].[WeeklyMealPlanItems] ([FamilyId], [DayIndex], [MealOrder]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_WeeklyMealPlanItems_FamilyId_IsDeleted] ON [nutri].[WeeklyMealPlanItems] ([FamilyId], [IsDeleted]);
END;

IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261224081011_InitialCreate'
)
BEGIN
    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261224081011_InitialCreate', N'10.0.12');
END;

COMMIT;
GO

