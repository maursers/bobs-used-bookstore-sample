-- ============================================================
-- Bob's Used Bookstore - SQL Server Database DDL
-- Database: BobsBookstore
-- Generated for AWS Transform SQL Server Modernization
-- ============================================================

USE BobsBookstore;
GO

-- ============================================================
-- TABLES
-- ============================================================

CREATE TABLE [dbo].[ReferenceData] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [Type] nvarchar(50) NOT NULL,
  [Value] nvarchar(200) NOT NULL,
  [DisplayOrder] int NOT NULL DEFAULT 0
);
GO

CREATE TABLE [dbo].[Customer] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [Sub] nvarchar(128) NOT NULL,
  [Name] nvarchar(200) NOT NULL,
  [Email] nvarchar(200) NULL
);
GO

CREATE TABLE [dbo].[Address] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [CustomerId] int NOT NULL,
  [Street] nvarchar(200) NOT NULL,
  [City] nvarchar(100) NOT NULL,
  [State] nvarchar(50) NOT NULL,
  [ZipCode] nvarchar(20) NOT NULL,
  [Country] nvarchar(100) NOT NULL DEFAULT 'US'
);
GO

CREATE TABLE [dbo].[Book] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [Title] nvarchar(300) NOT NULL,
  [Author] nvarchar(200) NOT NULL,
  [ISBN] nvarchar(20) NULL,
  [Price] decimal(10,2) NOT NULL,
  [PublisherId] int NULL,
  [BookTypeId] int NULL,
  [GenreId] int NULL,
  [ConditionId] int NULL,
  [ImageUrl] nvarchar(500) NULL,
  [ListedDate] datetime2 NOT NULL DEFAULT GETDATE(),
  [CustomerId] int NULL
);
GO

CREATE TABLE [dbo].[ShoppingCart] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [CustomerId] int NOT NULL,
  [CreatedDate] datetime2 NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE [dbo].[ShoppingCartItem] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [ShoppingCartId] int NOT NULL,
  [BookId] int NOT NULL,
  [Quantity] int NOT NULL DEFAULT 1
);
GO

CREATE TABLE [dbo].[Orders] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [CustomerId] int NOT NULL,
  [OrderDate] datetime2 NOT NULL DEFAULT GETDATE(),
  [Status] nvarchar(50) NOT NULL DEFAULT 'Pending',
  [TotalAmount] decimal(10,2) NOT NULL DEFAULT 0,
  [AddressId] int NULL
);
GO

CREATE TABLE [dbo].[OrderItem] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [OrderId] int NOT NULL,
  [BookId] int NOT NULL,
  [Price] decimal(10,2) NOT NULL,
  [Quantity] int NOT NULL DEFAULT 1
);
GO

CREATE TABLE [dbo].[Offer] (
  [Id] int IDENTITY(1,1) NOT NULL,
  [Title] nvarchar(300) NOT NULL,
  [Author] nvarchar(200) NOT NULL,
  [ISBN] nvarchar(20) NULL,
  [Price] decimal(10,2) NOT NULL,
  [PublisherId] int NULL,
  [BookTypeId] int NULL,
  [GenreId] int NULL,
  [ConditionId] int NULL,
  [CustomerId] int NULL,
  [Status] nvarchar(50) NOT NULL DEFAULT 'Pending',
  [SubmittedDate] datetime2 NOT NULL DEFAULT GETDATE()
);
GO

-- ============================================================
-- PRIMARY KEYS
-- ============================================================

ALTER TABLE [dbo].[ReferenceData] ADD CONSTRAINT [PK_ReferenceData] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[Customer] ADD CONSTRAINT [PK_Customer] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[Address] ADD CONSTRAINT [PK_Address] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[Book] ADD CONSTRAINT [PK_Book] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[ShoppingCart] ADD CONSTRAINT [PK_ShoppingCart] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[ShoppingCartItem] ADD CONSTRAINT [PK_ShoppingCartItem] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[OrderItem] ADD CONSTRAINT [PK_OrderItem] PRIMARY KEY ([Id]);
GO

ALTER TABLE [dbo].[Offer] ADD CONSTRAINT [PK_Offer] PRIMARY KEY ([Id]);
GO

-- ============================================================
-- UNIQUE CONSTRAINTS
-- ============================================================

ALTER TABLE [dbo].[Customer] ADD CONSTRAINT [UQ_Customer_Sub] UNIQUE ([Sub]);
GO

-- ============================================================
-- FOREIGN KEYS
-- ============================================================

ALTER TABLE [dbo].[Address] ADD CONSTRAINT [FK_Address_Customer]
  FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customer] ([Id]);
GO

ALTER TABLE [dbo].[Book] ADD CONSTRAINT [FK_Book_Publisher]
  FOREIGN KEY ([PublisherId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Book] ADD CONSTRAINT [FK_Book_BookType]
  FOREIGN KEY ([BookTypeId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Book] ADD CONSTRAINT [FK_Book_Genre]
  FOREIGN KEY ([GenreId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Book] ADD CONSTRAINT [FK_Book_Condition]
  FOREIGN KEY ([ConditionId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[ShoppingCart] ADD CONSTRAINT [FK_ShoppingCart_Customer]
  FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customer] ([Id]);
GO

ALTER TABLE [dbo].[ShoppingCartItem] ADD CONSTRAINT [FK_ShoppingCartItem_Cart]
  FOREIGN KEY ([ShoppingCartId]) REFERENCES [dbo].[ShoppingCart] ([Id]);
GO

ALTER TABLE [dbo].[ShoppingCartItem] ADD CONSTRAINT [FK_ShoppingCartItem_Book]
  FOREIGN KEY ([BookId]) REFERENCES [dbo].[Book] ([Id]);
GO

ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [FK_Order_Customer]
  FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customer] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Orders] ADD CONSTRAINT [FK_Order_Address]
  FOREIGN KEY ([AddressId]) REFERENCES [dbo].[Address] ([Id]);
GO

ALTER TABLE [dbo].[OrderItem] ADD CONSTRAINT [FK_OrderItem_Order]
  FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([Id]);
GO

ALTER TABLE [dbo].[OrderItem] ADD CONSTRAINT [FK_OrderItem_Book]
  FOREIGN KEY ([BookId]) REFERENCES [dbo].[Book] ([Id]);
GO

ALTER TABLE [dbo].[Offer] ADD CONSTRAINT [FK_Offer_Publisher]
  FOREIGN KEY ([PublisherId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Offer] ADD CONSTRAINT [FK_Offer_BookType]
  FOREIGN KEY ([BookTypeId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Offer] ADD CONSTRAINT [FK_Offer_Genre]
  FOREIGN KEY ([GenreId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Offer] ADD CONSTRAINT [FK_Offer_Condition]
  FOREIGN KEY ([ConditionId]) REFERENCES [dbo].[ReferenceData] ([Id])
  ON DELETE NO ACTION;
GO
