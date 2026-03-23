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
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [Announcements] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Summary] nvarchar(1000) NOT NULL,
        [ImageUrl] nvarchar(500) NOT NULL,
        [LinkUrl] nvarchar(300) NOT NULL,
        [CallToActionText] nvarchar(100) NOT NULL,
        [PublishedAt] datetime2 NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_Announcements] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [DocumentItems] (
        [Id] int NOT NULL IDENTITY,
        [Category] nvarchar(100) NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [FileUrl] nvarchar(500) NOT NULL,
        [IconKey] nvarchar(50) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_DocumentItems] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [Events] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [EventDate] date NOT NULL,
        [StartTime] time NOT NULL,
        [EndTime] time NOT NULL,
        [Location] nvarchar(150) NOT NULL,
        [AccentColorHex] nvarchar(20) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_Events] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [HowDoIItems] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [LinkUrl] nvarchar(300) NOT NULL,
        [IsHighlighted] bit NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_HowDoIItems] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [ImageGalleryItems] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [ImageUrl] nvarchar(500) NOT NULL,
        [ThumbnailUrl] nvarchar(500) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_ImageGalleryItems] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [NewsArticles] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(200) NOT NULL,
        [Summary] nvarchar(1000) NOT NULL,
        [ImageUrl] nvarchar(500) NOT NULL,
        [LinkUrl] nvarchar(300) NOT NULL,
        [PublishedAt] datetime2 NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_NewsArticles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [QuickLinks] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(100) NOT NULL,
        [IconKey] nvarchar(50) NOT NULL,
        [LinkUrl] nvarchar(300) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_QuickLinks] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [TemplateItems] (
        [Id] int NOT NULL IDENTITY,
        [Category] nvarchar(100) NOT NULL,
        [Title] nvarchar(150) NOT NULL,
        [FileUrl] nvarchar(500) NOT NULL,
        [IconKey] nvarchar(50) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_TemplateItems] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE TABLE [VideoGalleryItems] (
        [Id] int NOT NULL IDENTITY,
        [Title] nvarchar(150) NOT NULL,
        [VideoUrl] nvarchar(500) NOT NULL,
        [ThumbnailUrl] nvarchar(500) NOT NULL,
        [SortOrder] int NOT NULL,
        CONSTRAINT [PK_VideoGalleryItems] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CallToActionText', N'ImageUrl', N'LinkUrl', N'PublishedAt', N'SortOrder', N'Summary', N'Title') AND [object_id] = OBJECT_ID(N'[Announcements]'))
        SET IDENTITY_INSERT [Announcements] ON;
    EXEC(N'INSERT INTO [Announcements] ([Id], [CallToActionText], [ImageUrl], [LinkUrl], [PublishedAt], [SortOrder], [Summary], [Title])
    VALUES (1, N''Read More'', N''https://images.unsplash.com/photo-1516321318423-f06f85e504b3'', N''/announcements/1'', ''2026-03-20T08:00:00.0000000Z'', 1, N''New Workday Learn gives older at-risk, contractor assigning dashboard at all levels of admin adequacy, and one intelligent search and content support.'', N''New Learning System Is Live''),
    (2, N''Read More'', N''https://images.unsplash.com/photo-1500530855697-b586d89ba3ee'', N''/announcements/2'', ''2026-03-18T08:00:00.0000000Z'', 2, N''Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.'', N''Maintenance''),
    (3, N''Read More'', N''https://images.unsplash.com/photo-1517048676732-d65bc937f952'', N''/announcements/3'', ''2026-03-16T08:00:00.0000000Z'', 3, N''Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.'', N''Maintenance''),
    (4, N''Read More'', N''https://images.unsplash.com/photo-1497366754035-f200968a6e72'', N''/announcements/4'', ''2026-03-14T08:00:00.0000000Z'', 4, N''Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.'', N''Maintenance'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'CallToActionText', N'ImageUrl', N'LinkUrl', N'PublishedAt', N'SortOrder', N'Summary', N'Title') AND [object_id] = OBJECT_ID(N'[Announcements]'))
        SET IDENTITY_INSERT [Announcements] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'FileUrl', N'IconKey', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[DocumentItems]'))
        SET IDENTITY_INSERT [DocumentItems] ON;
    EXEC(N'INSERT INTO [DocumentItems] ([Id], [Category], [FileUrl], [IconKey], [SortOrder], [Title])
    VALUES (1, N''Policy'', N''/documents/policy-1.pdf'', N''policy'', 1, N''Policy 1''),
    (2, N''Policy'', N''/documents/policy-2.pdf'', N''policy'', 2, N''Policy 2''),
    (3, N''Policy'', N''/documents/policy-4.pdf'', N''policy'', 3, N''Policy 4''),
    (4, N''Policy'', N''/documents/policy-5.pdf'', N''policy'', 4, N''Policy 5''),
    (5, N''SOP'', N''/documents/shared-script.pdf'', N''sop'', 1, N''Shared Script''),
    (6, N''SOP'', N''/documents/app-introduction.pdf'', N''sop'', 2, N''App Introduction''),
    (7, N''SOP'', N''/documents/incident.pdf'', N''sop'', 3, N''Incident''),
    (8, N''SOP'', N''/documents/training.pdf'', N''sop'', 4, N''Training'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'FileUrl', N'IconKey', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[DocumentItems]'))
        SET IDENTITY_INSERT [DocumentItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AccentColorHex', N'EndTime', N'EventDate', N'Location', N'SortOrder', N'StartTime', N'Title') AND [object_id] = OBJECT_ID(N'[Events]'))
        SET IDENTITY_INSERT [Events] ON;
    EXEC(N'INSERT INTO [Events] ([Id], [AccentColorHex], [EndTime], [EventDate], [Location], [SortOrder], [StartTime], [Title])
    VALUES (1, N''#7CCB96'', ''11:00:00'', ''2026-04-01'', N''Main Hall'', 1, ''08:30:00'', N''Register Portal''),
    (2, N''#8AD0CA'', ''11:00:00'', ''2026-04-02'', N''Factory A'', 2, ''08:30:00'', N''Maintenance''),
    (3, N''#B3E5CF'', ''11:00:00'', ''2026-04-03'', N''Factory B'', 3, ''08:30:00'', N''Maintenance''),
    (4, N''#D3EFE4'', ''11:00:00'', ''2026-04-04'', N''Training Room'', 4, ''08:30:00'', N''Maintenance'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'AccentColorHex', N'EndTime', N'EventDate', N'Location', N'SortOrder', N'StartTime', N'Title') AND [object_id] = OBJECT_ID(N'[Events]'))
        SET IDENTITY_INSERT [Events] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsHighlighted', N'LinkUrl', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[HowDoIItems]'))
        SET IDENTITY_INSERT [HowDoIItems] ON;
    EXEC(N'INSERT INTO [HowDoIItems] ([Id], [IsHighlighted], [LinkUrl], [SortOrder], [Title])
    VALUES (1, CAST(0 AS bit), N''/help/1'', 1, N''Find Question''),
    (2, CAST(0 AS bit), N''/help/2'', 2, N''Learn login user email''),
    (3, CAST(0 AS bit), N''/help/3'', 3, N''Learn user profile''),
    (4, CAST(1 AS bit), N''/help/4'', 4, N''Customize dashboard: Bulk dashboard''),
    (5, CAST(0 AS bit), N''/help/5'', 5, N''Learn open ticket if email''),
    (6, CAST(0 AS bit), N''/help/6'', 6, N''Learn open ticket if name''),
    (7, CAST(0 AS bit), N''/help/7'', 7, N''Learn open ticket if email''),
    (8, CAST(0 AS bit), N''/help/8'', 8, N''Learn question or email''),
    (9, CAST(0 AS bit), N''/help/9'', 9, N''Learn any question or email'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IsHighlighted', N'LinkUrl', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[HowDoIItems]'))
        SET IDENTITY_INSERT [HowDoIItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ImageUrl', N'SortOrder', N'ThumbnailUrl', N'Title') AND [object_id] = OBJECT_ID(N'[ImageGalleryItems]'))
        SET IDENTITY_INSERT [ImageGalleryItems] ON;
    EXEC(N'INSERT INTO [ImageGalleryItems] ([Id], [ImageUrl], [SortOrder], [ThumbnailUrl], [Title])
    VALUES (1, N''https://images.unsplash.com/photo-1516321318423-f06f85e504b3'', 1, N''https://images.unsplash.com/photo-1516321318423-f06f85e504b3'', N''Image 1''),
    (2, N''https://images.unsplash.com/photo-1500530855697-b586d89ba3ee'', 2, N''https://images.unsplash.com/photo-1500530855697-b586d89ba3ee'', N''Image 2''),
    (3, N''https://images.unsplash.com/photo-1517048676732-d65bc937f952'', 3, N''https://images.unsplash.com/photo-1517048676732-d65bc937f952'', N''Image 3''),
    (4, N''https://images.unsplash.com/photo-1497366754035-f200968a6e72'', 4, N''https://images.unsplash.com/photo-1497366754035-f200968a6e72'', N''Image 4'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ImageUrl', N'SortOrder', N'ThumbnailUrl', N'Title') AND [object_id] = OBJECT_ID(N'[ImageGalleryItems]'))
        SET IDENTITY_INSERT [ImageGalleryItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ImageUrl', N'LinkUrl', N'PublishedAt', N'SortOrder', N'Summary', N'Title') AND [object_id] = OBJECT_ID(N'[NewsArticles]'))
        SET IDENTITY_INSERT [NewsArticles] ON;
    EXEC(N'INSERT INTO [NewsArticles] ([Id], [ImageUrl], [LinkUrl], [PublishedAt], [SortOrder], [Summary], [Title])
    VALUES (1, N''https://images.unsplash.com/photo-1505751172876-fa1923c5c528'', N''/news/1'', ''2026-03-21T08:00:00.0000000Z'', 1, N''New Workday Learn gives older at-risk, contractor assigning dashboard at all levels of admin adequacy, and one intelligent search and content support.'', N''Tomorrow Healthy Check''),
    (2, N''https://images.unsplash.com/photo-1450101499163-c8848c66ca85'', N''/news/2'', ''2026-03-19T08:00:00.0000000Z'', 2, N''Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.'', N''Air conditioning is broken''),
    (3, N''https://images.unsplash.com/photo-1517836357463-d25dfeac3438'', N''/news/3'', ''2026-03-17T08:00:00.0000000Z'', 3, N''Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.'', N''Keep Running''),
    (4, N''https://images.unsplash.com/photo-1584515933487-779824d29309'', N''/news/4'', ''2026-03-15T08:00:00.0000000Z'', 4, N''Lorem ipsum dolor sit amet, consectetur adipiscing elit at all levels of admin adequacy, and one intelligent search and content support.'', N''Temperature above 37.3C need to report'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'ImageUrl', N'LinkUrl', N'PublishedAt', N'SortOrder', N'Summary', N'Title') AND [object_id] = OBJECT_ID(N'[NewsArticles]'))
        SET IDENTITY_INSERT [NewsArticles] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IconKey', N'LinkUrl', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[QuickLinks]'))
        SET IDENTITY_INSERT [QuickLinks] ON;
    EXEC(N'INSERT INTO [QuickLinks] ([Id], [IconKey], [LinkUrl], [SortOrder], [Title])
    VALUES (1, N''drop'', N''/quick-links/hrms'', 1, N''HRMS''),
    (2, N''grid'', N''/quick-links/orgchart'', 2, N''OrgChart''),
    (3, N''menu'', N''/quick-links/time-sheet'', 3, N''Time Sheet''),
    (4, N''globe'', N''/quick-links/global-sales'', 4, N''Global Sales''),
    (5, N''calendar'', N''/quick-links/holiday'', 5, N''Holiday''),
    (6, N''leaf'', N''/quick-links/benefit'', 6, N''Benefit''),
    (7, N''building'', N''/quick-links/service-desk'', 7, N''Service Desk''),
    (8, N''truck'', N''/quick-links/truck'', 8, N''Truck''),
    (9, N''bulb'', N''/quick-links/idea'', 9, N''Idea'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'IconKey', N'LinkUrl', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[QuickLinks]'))
        SET IDENTITY_INSERT [QuickLinks] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'FileUrl', N'IconKey', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[TemplateItems]'))
        SET IDENTITY_INSERT [TemplateItems] ON;
    EXEC(N'INSERT INTO [TemplateItems] ([Id], [Category], [FileUrl], [IconKey], [SortOrder], [Title])
    VALUES (1, N''Corporate Template'', N''/templates/template-1.pptx'', N''template'', 1, N''Template 1''),
    (2, N''Corporate Template'', N''/templates/template-2.pptx'', N''template'', 2, N''Template 2''),
    (3, N''Corporate Template'', N''/templates/template-3.pptx'', N''template'', 3, N''Template 3''),
    (4, N''Report'', N''/reports/report-1.xlsx'', N''report'', 1, N''Report 1''),
    (5, N''Report'', N''/reports/report-2.xlsx'', N''report'', 2, N''Report 2''),
    (6, N''Report'', N''/reports/report-3.xlsx'', N''report'', 3, N''Report 3''),
    (7, N''Slider'', N''/sliders/slider-1.pptx'', N''slider'', 1, N''Template 1''),
    (8, N''Slider'', N''/sliders/slider-2.pptx'', N''slider'', 2, N''Template 2''),
    (9, N''Slider'', N''/sliders/slider-3.pptx'', N''slider'', 3, N''Template 3'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Category', N'FileUrl', N'IconKey', N'SortOrder', N'Title') AND [object_id] = OBJECT_ID(N'[TemplateItems]'))
        SET IDENTITY_INSERT [TemplateItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'SortOrder', N'ThumbnailUrl', N'Title', N'VideoUrl') AND [object_id] = OBJECT_ID(N'[VideoGalleryItems]'))
        SET IDENTITY_INSERT [VideoGalleryItems] ON;
    EXEC(N'INSERT INTO [VideoGalleryItems] ([Id], [SortOrder], [ThumbnailUrl], [Title], [VideoUrl])
    VALUES (1, 1, N''https://images.unsplash.com/photo-1492691527719-9d1e07e534b4'', N''Video 1'', N''https://example.com/videos/1''),
    (2, 2, N''https://images.unsplash.com/photo-1500534314209-a25ddb2bd429'', N''Video 2'', N''https://example.com/videos/2''),
    (3, 3, N''https://images.unsplash.com/photo-1516321497487-e288fb19713f'', N''Video 3'', N''https://example.com/videos/3''),
    (4, 4, N''https://images.unsplash.com/photo-1498050108023-c5249f4df085'', N''Video 4'', N''https://example.com/videos/4'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'SortOrder', N'ThumbnailUrl', N'Title', N'VideoUrl') AND [object_id] = OBJECT_ID(N'[VideoGalleryItems]'))
        SET IDENTITY_INSERT [VideoGalleryItems] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Announcements_PublishedAt_SortOrder] ON [Announcements] ([PublishedAt], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Announcements_Title] ON [Announcements] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentItems_Category_SortOrder] ON [DocumentItems] ([Category], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_DocumentItems_Title] ON [DocumentItems] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Events_EventDate_StartTime] ON [Events] ([EventDate], [StartTime]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Events_Title] ON [Events] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_HowDoIItems_IsHighlighted_SortOrder] ON [HowDoIItems] ([IsHighlighted], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_HowDoIItems_Title] ON [HowDoIItems] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ImageGalleryItems_SortOrder] ON [ImageGalleryItems] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ImageGalleryItems_Title] ON [ImageGalleryItems] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NewsArticles_PublishedAt_SortOrder] ON [NewsArticles] ([PublishedAt], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NewsArticles_Title] ON [NewsArticles] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuickLinks_SortOrder] ON [QuickLinks] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_QuickLinks_Title] ON [QuickLinks] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TemplateItems_Category_SortOrder] ON [TemplateItems] ([Category], [SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_TemplateItems_Title] ON [TemplateItems] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_VideoGalleryItems_SortOrder] ON [VideoGalleryItems] ([SortOrder]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_VideoGalleryItems_Title] ON [VideoGalleryItems] ([Title]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260323155039_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260323155039_InitialCreate', N'8.0.6');
END;
GO

COMMIT;
GO

IF DB_ID(N'PortalExerciseDb_Migrations') IS NULL
BEGIN
    CREATE DATABASE [PortalExerciseDb_Migrations];
END;
GO

USE [PortalExerciseDb_Migrations];
GO
