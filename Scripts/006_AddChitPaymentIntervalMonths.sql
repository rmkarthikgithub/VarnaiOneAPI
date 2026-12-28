SET QUOTED_IDENTIFIER ON;
GO
BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [audit].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261227190000_AddChitPaymentIntervalMonths'
)
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM sys.columns
        WHERE Name = N'PaymentIntervalMonths'
          AND Object_ID = OBJECT_ID(N'[wealth].[ChitFunds]')
    )
    BEGIN
        ALTER TABLE [wealth].[ChitFunds]
            ADD [PaymentIntervalMonths] int NOT NULL
            CONSTRAINT [DF_ChitFunds_PaymentIntervalMonths] DEFAULT 1;
    END;

    INSERT INTO [audit].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261227190000_AddChitPaymentIntervalMonths', N'10.0.12');
END;

COMMIT;
GO
