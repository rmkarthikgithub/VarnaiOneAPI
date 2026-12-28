SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261228085500_AddConstructionExpensePaidBy'
)
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM sys.columns
        WHERE Name = N'PaidBy'
          AND Object_ID = OBJECT_ID(N'[property].[ConstructionExpenses]')
    )
    BEGIN
        ALTER TABLE [property].[ConstructionExpenses]
            ADD [PaidBy] nvarchar(80) NULL;
    END;

    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261228085500_AddConstructionExpensePaidBy', N'10.0.12');
END;

COMMIT;
GO
