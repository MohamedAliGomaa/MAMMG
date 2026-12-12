IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [FulllName] nvarchar(max) NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [UserProfiles] (
        [Id] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [BirthDate] datetime2 NOT NULL,
        [Gender] int NOT NULL,
        [HeighCm] decimal(5,2) NOT NULL,
        [ActivityLevel] int NOT NULL,
        [Goal] int NOT NULL,
        [TargetWeighKg] decimal(5,2) NOT NULL,
        [DailyWaterGoalMl] int NOT NULL,
        [DailyCalorieGoal] int NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [UpdateTime] datetime2 NULL,
        CONSTRAINT [PK_UserProfiles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UserProfiles_UserId] ON [UserProfiles] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261012081809_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261012081809_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019123147_AddCurrentWeightKg'
)
BEGIN
    ALTER TABLE [UserProfiles] ADD [CurrentWeightKg] decimal(5,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261019123147_AddCurrentWeightKg'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261019123147_AddCurrentWeightKg', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020230100_AddResetOtpToUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [ResetOtp] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020230100_AddResetOtpToUser'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [ResetOtpExpiry] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261020230100_AddResetOtpToUser'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261020230100_AddResetOtpToUser', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022092258_AddFoodItemTable'
)
BEGIN
    CREATE TABLE [FoodItems] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(max) NOT NULL,
        [Category] nvarchar(max) NOT NULL,
        [CaloriesPer100g] float NOT NULL,
        [ProteinPer100g] float NOT NULL,
        [CarbsPer100g] float NOT NULL,
        [FatPer100g] float NOT NULL,
        CONSTRAINT [PK_FoodItems] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022092258_AddFoodItemTable'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaloriesPer100g', N'CarbsPer100g', N'Category', N'FatPer100g', N'Name', N'ProteinPer100g') AND [object_id] = OBJECT_ID(N'[FoodItems]'))
        SET IDENTITY_INSERT [FoodItems] ON;
    EXEC(N'INSERT INTO [FoodItems] ([Id], [CaloriesPer100g], [CarbsPer100g], [Category], [FatPer100g], [Name], [ProteinPer100g])
    VALUES (1, 130.0E0, 28.0E0, N''Lunch'', 0.29999999999999999E0, N''Rice'', 2.7000000000000002E0),
    (2, 165.0E0, 0.0E0, N''Lunch'', 3.6000000000000001E0, N''Chicken'', 31.0E0),
    (3, 155.0E0, 1.1000000000000001E0, N''Breakfast'', 11.0E0, N''Eggs'', 13.0E0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaloriesPer100g', N'CarbsPer100g', N'Category', N'FatPer100g', N'Name', N'ProteinPer100g') AND [object_id] = OBJECT_ID(N'[FoodItems]'))
        SET IDENTITY_INSERT [FoodItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261022092258_AddFoodItemTable'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261022092258_AddFoodItemTable', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023115553_MakeWeightRequired'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[UserProfiles]') AND [c].[name] = N'CurrentWeightKg');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [UserProfiles] DROP CONSTRAINT [' + @var0 + '];');
    EXEC(N'UPDATE [UserProfiles] SET [CurrentWeightKg] = 0.0 WHERE [CurrentWeightKg] IS NULL');
    ALTER TABLE [UserProfiles] ALTER COLUMN [CurrentWeightKg] decimal(5,2) NOT NULL;
    ALTER TABLE [UserProfiles] ADD DEFAULT 0.0 FOR [CurrentWeightKg];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023115553_MakeWeightRequired'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023115553_MakeWeightRequired', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023210854_AddWeightLogs'
)
BEGIN
    CREATE TABLE [WeightLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(max) NOT NULL,
        [WeightKg] decimal(5,2) NOT NULL,
        [LoggedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_WeightLogs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261023210854_AddWeightLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261023210854_AddWeightLogs', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    DECLARE @var1 sysname;
    SELECT @var1 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[FoodItems]') AND [c].[name] = N'Name');
    IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [FoodItems] DROP CONSTRAINT [' + @var1 + '];');
    ALTER TABLE [FoodItems] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    ALTER TABLE [FoodItems] ADD [MaxGrams] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    ALTER TABLE [FoodItems] ADD [MinGrams] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    CREATE TABLE [MealPlans] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [TotalCalories] int NOT NULL,
        [IsActive] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_MealPlans] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    CREATE TABLE [MealPlanItems] (
        [Id] int NOT NULL IDENTITY,
        [MealPlanId] int NOT NULL,
        [MealType] int NOT NULL,
        [ScheduledTime] nvarchar(max) NOT NULL,
        [RemindMe] bit NOT NULL,
        [FoodItemId] int NOT NULL,
        [QuantityInGrams] float NOT NULL,
        [IsEaten] bit NOT NULL,
        CONSTRAINT [PK_MealPlanItems] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MealPlanItems_FoodItems_FoodItemId] FOREIGN KEY ([FoodItemId]) REFERENCES [FoodItems] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_MealPlanItems_MealPlans_MealPlanId] FOREIGN KEY ([MealPlanId]) REFERENCES [MealPlans] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [MaxGrams] = 350, [MinGrams] = 100
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [MaxGrams] = 300, [MinGrams] = 100
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [MaxGrams] = 250, [MinGrams] = 50
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaloriesPer100g', N'CarbsPer100g', N'Category', N'FatPer100g', N'MaxGrams', N'MinGrams', N'Name', N'ProteinPer100g') AND [object_id] = OBJECT_ID(N'[FoodItems]'))
        SET IDENTITY_INSERT [FoodItems] ON;
    EXEC(N'INSERT INTO [FoodItems] ([Id], [CaloriesPer100g], [CarbsPer100g], [Category], [FatPer100g], [MaxGrams], [MinGrams], [Name], [ProteinPer100g])
    VALUES (4, 265.0E0, 49.0E0, N''Breakfast'', 3.2000000000000002E0, 150, 30, N''Bread'', 9.0E0),
    (5, 110.0E0, 19.699999999999999E0, N''Breakfast'', 0.40000000000000002E0, 400, 100, N''Beans'', 7.5999999999999996E0),
    (6, 264.0E0, 4.0E0, N''Breakfast'', 21.0E0, 100, 20, N''Cheese'', 14.0E0),
    (7, 61.0E0, 4.7000000000000002E0, N''Breakfast'', 3.2999999999999998E0, 400, 100, N''Yogurt'', 3.5E0),
    (8, 389.0E0, 66.0E0, N''Breakfast'', 6.9000000000000004E0, 100, 30, N''Oats'', 16.899999999999999E0),
    (9, 130.0E0, 0.0E0, N''Dinner'', 4.5E0, 300, 100, N''Fish'', 22.0E0),
    (10, 87.0E0, 20.0E0, N''Lunch'', 0.10000000000000001E0, 400, 100, N''Potato'', 1.8999999999999999E0),
    (11, 25.0E0, 5.0E0, N''Dinner'', 0.20000000000000001E0, 400, 100, N''Vegetables'', 1.5E0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaloriesPer100g', N'CarbsPer100g', N'Category', N'FatPer100g', N'MaxGrams', N'MinGrams', N'Name', N'ProteinPer100g') AND [object_id] = OBJECT_ID(N'[FoodItems]'))
        SET IDENTITY_INSERT [FoodItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    CREATE INDEX [IX_MealPlanItems_FoodItemId] ON [MealPlanItems] ([FoodItemId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    CREATE INDEX [IX_MealPlanItems_MealPlanId] ON [MealPlanItems] ([MealPlanId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    CREATE INDEX [IX_MealPlans_UserId_IsActive] ON [MealPlans] ([UserId], [IsActive]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024083537_AddMealPlans'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261024083537_AddMealPlans', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024201412_AddSnackFoods'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaloriesPer100g', N'CarbsPer100g', N'Category', N'FatPer100g', N'MaxGrams', N'MinGrams', N'Name', N'ProteinPer100g') AND [object_id] = OBJECT_ID(N'[FoodItems]'))
        SET IDENTITY_INSERT [FoodItems] ON;
    EXEC(N'INSERT INTO [FoodItems] ([Id], [CaloriesPer100g], [CarbsPer100g], [Category], [FatPer100g], [MaxGrams], [MinGrams], [Name], [ProteinPer100g])
    VALUES (12, 89.0E0, 22.800000000000001E0, N''Snack'', 0.29999999999999999E0, 250, 50, N''Bananas'', 1.1000000000000001E0),
    (13, 52.0E0, 14.0E0, N''Snack'', 0.20000000000000001E0, 300, 80, N''Apple'', 0.29999999999999999E0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CaloriesPer100g', N'CarbsPer100g', N'Category', N'FatPer100g', N'MaxGrams', N'MinGrams', N'Name', N'ProteinPer100g') AND [object_id] = OBJECT_ID(N'[FoodItems]'))
        SET IDENTITY_INSERT [FoodItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261024201412_AddSnackFoods'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261024201412_AddSnackFoods', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027181343_AddWaterLogs'
)
BEGIN
    CREATE TABLE [WaterLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [AmountMl] int NOT NULL,
        [LoggedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_WaterLogs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027181343_AddWaterLogs'
)
BEGIN
    CREATE INDEX [IX_WaterLogs_UserId_LoggedAt] ON [WaterLogs] ([UserId], [LoggedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261027181343_AddWaterLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261027181343_AddWaterLogs', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261031134504_AddSleepLogs'
)
BEGIN
    CREATE TABLE [SleepLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [SleepDate] date NOT NULL,
        [Bedtime] time NOT NULL,
        [WakeTime] time NOT NULL,
        [DurationMinutes] int NOT NULL,
        [Quality] int NOT NULL,
        CONSTRAINT [PK_SleepLogs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261031134504_AddSleepLogs'
)
BEGIN
    CREATE UNIQUE INDEX [IX_SleepLogs_UserId_SleepDate] ON [SleepLogs] ([UserId], [SleepDate]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261031134504_AddSleepLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261031134504_AddSleepLogs', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261124084610_AddImageUrlToUserProfile'
)
BEGIN
    ALTER TABLE [UserProfiles] ADD [ImageUrl] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261124084610_AddImageUrlToUserProfile'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261124084610_AddImageUrlToUserProfile', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126115015_AddCardioLogs'
)
BEGIN
    CREATE TABLE [CardioLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Date] date NOT NULL,
        [DurationMinutes] int NOT NULL,
        CONSTRAINT [PK_CardioLogs] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126115015_AddCardioLogs'
)
BEGIN
    CREATE UNIQUE INDEX [IX_CardioLogs_UserId_Date] ON [CardioLogs] ([UserId], [Date]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261126115015_AddCardioLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261126115015_AddCardioLogs', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129112605_AddNotifications'
)
BEGIN
    CREATE TABLE [Notifications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Title] nvarchar(max) NOT NULL,
        [Message] nvarchar(max) NOT NULL,
        [Type] nvarchar(max) NOT NULL,
        [IsRead] bit NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129112605_AddNotifications'
)
BEGIN
    CREATE INDEX [IX_Notifications_UserId_IsRead] ON [Notifications] ([UserId], [IsRead]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129112605_AddNotifications'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261129112605_AddNotifications', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129220948_AddLinkToNotifications'
)
BEGIN
    ALTER TABLE [Notifications] ADD [Link] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261129220948_AddLinkToNotifications'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261129220948_AddLinkToNotifications', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201231650_AddMealLogs'
)
BEGIN
    CREATE TABLE [MealLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Date] date NOT NULL,
        [MealType] int NOT NULL,
        [FoodItemId] int NOT NULL,
        [QuantityInGrams] float NOT NULL,
        [Calories] float NOT NULL,
        [Protein] float NOT NULL,
        [Carbs] float NOT NULL,
        [Fat] float NOT NULL,
        CONSTRAINT [PK_MealLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MealLogs_FoodItems_FoodItemId] FOREIGN KEY ([FoodItemId]) REFERENCES [FoodItems] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201231650_AddMealLogs'
)
BEGIN
    CREATE INDEX [IX_MealLogs_FoodItemId] ON [MealLogs] ([FoodItemId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201231650_AddMealLogs'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MealLogs_UserId_Date_MealType_FoodItemId] ON [MealLogs] ([UserId], [Date], [MealType], [FoodItemId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201231650_AddMealLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201231650_AddMealLogs', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205204555_AddPendingRegistration'
)
BEGIN
    CREATE TABLE [PendingRegistrations] (
        [Id] int NOT NULL IDENTITY,
        [FirstName] nvarchar(max) NOT NULL,
        [LastName] nvarchar(max) NOT NULL,
        [Email] nvarchar(max) NOT NULL,
        [PhoneNumber] nvarchar(max) NOT NULL,
        [PasswordHash] nvarchar(max) NOT NULL,
        [DateOfBirth] datetime2 NOT NULL,
        [Otp] nvarchar(max) NOT NULL,
        [OtpExpiry] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_PendingRegistrations] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261205204555_AddPendingRegistration'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261205204555_AddPendingRegistration', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE TABLE [BloodPressureLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Systolic] int NOT NULL,
        [Diastolic] int NOT NULL,
        [Pulse] int NULL,
        [MeasuredAt] datetime2 NOT NULL,
        [Note] nvarchar(500) NULL,
        CONSTRAINT [PK_BloodPressureLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BloodPressureLogs_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE TABLE [BloodSugarLogs] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Value] decimal(10,2) NOT NULL,
        [Unit] int NOT NULL,
        [Context] int NOT NULL,
        [MeasuredAt] datetime2 NOT NULL,
        [Note] nvarchar(500) NULL,
        CONSTRAINT [PK_BloodSugarLogs] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_BloodSugarLogs_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE TABLE [FoodLogEntries] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Date] date NOT NULL,
        [Meal] nvarchar(20) NOT NULL,
        [FoodId] int NULL,
        [Name] nvarchar(150) NOT NULL,
        [Grams] float NOT NULL,
        [Calories] float NOT NULL,
        CONSTRAINT [PK_FoodLogEntries] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FoodLogEntries_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FoodLogEntries_FoodItems_FoodId] FOREIGN KEY ([FoodId]) REFERENCES [FoodItems] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE TABLE [MedicalHistories] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Allergies] nvarchar(max) NOT NULL,
        [Conditions] nvarchar(max) NOT NULL,
        [Surgeries] nvarchar(max) NOT NULL,
        [Family] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_MedicalHistories] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MedicalHistories_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE TABLE [Medications] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Dose] nvarchar(100) NOT NULL,
        [Times] nvarchar(max) NOT NULL,
        [Note] nvarchar(500) NULL,
        [Remind] bit NOT NULL,
        CONSTRAINT [PK_Medications] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Medications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE TABLE [MedicationDoses] (
        [Id] int NOT NULL IDENTITY,
        [MedicationId] int NOT NULL,
        [Date] date NOT NULL,
        [Time] nvarchar(5) NOT NULL,
        [TakenAt] datetime2 NOT NULL,
        CONSTRAINT [PK_MedicationDoses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MedicationDoses_Medications_MedicationId] FOREIGN KEY ([MedicationId]) REFERENCES [Medications] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE INDEX [IX_BloodPressureLogs_UserId_MeasuredAt] ON [BloodPressureLogs] ([UserId], [MeasuredAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE INDEX [IX_BloodSugarLogs_UserId_MeasuredAt] ON [BloodSugarLogs] ([UserId], [MeasuredAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE INDEX [IX_FoodLogEntries_FoodId] ON [FoodLogEntries] ([FoodId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE INDEX [IX_FoodLogEntries_UserId_Date] ON [FoodLogEntries] ([UserId], [Date]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MedicalHistories_UserId] ON [MedicalHistories] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE UNIQUE INDEX [IX_MedicationDoses_MedicationId_Date_Time] ON [MedicationDoses] ([MedicationId], [Date], [Time]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    CREATE INDEX [IX_Medications_UserId] ON [Medications] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181110_AddMedicalAndFoodLogs'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211181110_AddMedicalAndFoodLogs', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181750_AddNotificationEnglishAndDedupe'
)
BEGIN
    ALTER TABLE [Notifications] ADD [DedupeKey] nvarchar(200) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181750_AddNotificationEnglishAndDedupe'
)
BEGIN
    ALTER TABLE [Notifications] ADD [MessageEn] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181750_AddNotificationEnglishAndDedupe'
)
BEGIN
    ALTER TABLE [Notifications] ADD [TitleEn] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181750_AddNotificationEnglishAndDedupe'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_Notifications_UserId_DedupeKey] ON [Notifications] ([UserId], [DedupeKey]) WHERE [DedupeKey] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211181750_AddNotificationEnglishAndDedupe'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211181750_AddNotificationEnglishAndDedupe', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    ALTER TABLE [SleepLogs] ADD [Note] nvarchar(500) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    ALTER TABLE [MealLogs] ADD [EatenAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    ALTER TABLE [FoodItems] ADD [NameAr] nvarchar(100) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [ActivityType] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [Calories] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [DistanceKm] float NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    CREATE TABLE [RefreshTokens] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [TokenHash] nvarchar(64) NOT NULL,
        [ExpiresAt] datetime2 NOT NULL,
        [CreatedAt] datetime2 NOT NULL,
        [RevokedAt] datetime2 NULL,
        [ReplacedByTokenHash] nvarchar(64) NULL,
        CONSTRAINT [PK_RefreshTokens] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''أرز''
    WHERE [Id] = 1;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''فراخ''
    WHERE [Id] = 2;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''بيض''
    WHERE [Id] = 3;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''عيش''
    WHERE [Id] = 4;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''فول''
    WHERE [Id] = 5;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''جبنة''
    WHERE [Id] = 6;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''زبادي''
    WHERE [Id] = 7;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''شوفان''
    WHERE [Id] = 8;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''سمك''
    WHERE [Id] = 9;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''بطاطس''
    WHERE [Id] = 10;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''خضار''
    WHERE [Id] = 11;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''موز''
    WHERE [Id] = 12;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    EXEC(N'UPDATE [FoodItems] SET [NameAr] = N''تفاح''
    WHERE [Id] = 13;
    SELECT @@ROWCOUNT');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RefreshTokens_TokenHash] ON [RefreshTokens] ([TokenHash]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    CREATE INDEX [IX_RefreshTokens_UserId_ExpiresAt] ON [RefreshTokens] ([UserId], [ExpiresAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211231141_AddFlutterApiContract'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211231141_AddFlutterApiContract', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN
    DROP INDEX [IX_CardioLogs_UserId_Date] ON [CardioLogs];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [PerformedAt] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN

    UPDATE [CardioLogs]
    SET [PerformedAt] = DATEADD(hour, 12, CAST([Date] AS datetime2))
    WHERE [PerformedAt] IS NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN
    DECLARE @var2 sysname;
    SELECT @var2 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CardioLogs]') AND [c].[name] = N'PerformedAt');
    IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [CardioLogs] DROP CONSTRAINT [' + @var2 + '];');
    ALTER TABLE [CardioLogs] ALTER COLUMN [PerformedAt] datetime2 NOT NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN
    CREATE INDEX [IX_CardioLogs_UserId_Date] ON [CardioLogs] ([UserId], [Date]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN
    CREATE INDEX [IX_CardioLogs_UserId_PerformedAt] ON [CardioLogs] ([UserId], [PerformedAt]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211233950_AddCardioSessions'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211233950_AddCardioSessions', N'8.0.11');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212000213_AddCardioSessionDetails'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [ActivityId] nvarchar(50) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212000213_AddCardioSessionDetails'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [Met] float NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212000213_AddCardioSessionDetails'
)
BEGIN
    ALTER TABLE [CardioLogs] ADD [WeightKg] decimal(5,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261212000213_AddCardioSessionDetails'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261212000213_AddCardioSessionDetails', N'8.0.11');
END;
GO

COMMIT;
GO

