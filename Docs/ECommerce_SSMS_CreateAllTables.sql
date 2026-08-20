/*
================================================================================
  ECommerce Web - SQL Server (SSMS) Create All Tables Script
================================================================================
  Purpose:
    Run this script in SQL Server Management Studio (SSMS) after you switch
    away from SQLite / EF migrations. It creates all application tables as they
    exist in the current project model (ApplicationDbContext).

  How to use:
    1. Open SSMS and connect to your SQL Server.
    2. Create / select your database, e.g.:
         CREATE DATABASE ECommerceWeb;
         GO
         USE ECommerceWeb;
         GO
    3. Open this file and Execute (F5).

  Notes:
    - Safe to re-run: drops tables in dependency order first, then recreates.
    - Types are SQL Server equivalents of the current EF model.
================================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;
GO

/* -------------------------------------------------------------------------- */
/* Drop existing tables (child -> parent)                                      */
/* -------------------------------------------------------------------------- */

IF OBJECT_ID(N'dbo.ProductReviewMedia', N'U') IS NOT NULL DROP TABLE dbo.ProductReviewMedia;
IF OBJECT_ID(N'dbo.ProductReviews', N'U') IS NOT NULL DROP TABLE dbo.ProductReviews;
IF OBJECT_ID(N'dbo.ProductMedia', N'U') IS NOT NULL DROP TABLE dbo.ProductMedia;
IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NOT NULL DROP TABLE dbo.OrderItems;
IF OBJECT_ID(N'dbo.CartLines', N'U') IS NOT NULL DROP TABLE dbo.CartLines;
IF OBJECT_ID(N'dbo.Orders', N'U') IS NOT NULL DROP TABLE dbo.Orders;
IF OBJECT_ID(N'dbo.Carts', N'U') IS NOT NULL DROP TABLE dbo.Carts;
IF OBJECT_ID(N'dbo.Products', N'U') IS NOT NULL DROP TABLE dbo.Products;
IF OBJECT_ID(N'dbo.CustomerAccounts', N'U') IS NOT NULL DROP TABLE dbo.CustomerAccounts;
IF OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL DROP TABLE dbo.Categories;
GO

/* -------------------------------------------------------------------------- */
/* Categories (self-referencing: ParentId -> Categories.Id)                    */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.Categories
(
    Id          INT            NOT NULL IDENTITY(1,1),
    Name        NVARCHAR(100)  NOT NULL,
    Description NVARCHAR(500)  NULL,
    ParentId    INT            NULL,
    CONSTRAINT PK_Categories PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_Categories_Categories_ParentId
        FOREIGN KEY (ParentId) REFERENCES dbo.Categories (Id)
        ON DELETE NO ACTION
);

CREATE NONCLUSTERED INDEX IX_Categories_ParentId
    ON dbo.Categories (ParentId);
GO

/* -------------------------------------------------------------------------- */
/* CustomerAccounts                                                            */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.CustomerAccounts
(
    Id              INT            NOT NULL IDENTITY(1,1),
    FullName        NVARCHAR(100)  NOT NULL,
    Email           NVARCHAR(200)  NOT NULL,
    NormalizedEmail NVARCHAR(200)  NOT NULL,
    PasswordHash    NVARCHAR(500)  NOT NULL,
    CreatedAt       DATETIME2      NOT NULL,
    LastLoginAt     DATETIME2      NULL,
    LoginCount      INT            NOT NULL CONSTRAINT DF_CustomerAccounts_LoginCount DEFAULT (0),
    CONSTRAINT PK_CustomerAccounts PRIMARY KEY CLUSTERED (Id)
);

CREATE UNIQUE NONCLUSTERED INDEX IX_CustomerAccounts_NormalizedEmail
    ON dbo.CustomerAccounts (NormalizedEmail);
GO

/* -------------------------------------------------------------------------- */
/* Products                                                                    */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.Products
(
    Id          INT             NOT NULL IDENTITY(1,1),
    Name        NVARCHAR(150)   NOT NULL,
    Description NVARCHAR(2000)  NULL,
    Price       DECIMAL(18,2)   NOT NULL,
    Stock       INT             NOT NULL,
    ImageUrl    NVARCHAR(300)   NULL,
    IsFeatured  BIT             NOT NULL CONSTRAINT DF_Products_IsFeatured DEFAULT (0),
    CreatedAt   DATETIME2       NOT NULL,
    CategoryId  INT             NOT NULL,
    CONSTRAINT PK_Products PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_Products_Categories_CategoryId
        FOREIGN KEY (CategoryId) REFERENCES dbo.Categories (Id)
        ON DELETE NO ACTION
);

CREATE NONCLUSTERED INDEX IX_Products_CategoryId
    ON dbo.Products (CategoryId);
GO

/* -------------------------------------------------------------------------- */
/* Carts                                                                       */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.Carts
(
    Id           INT            NOT NULL IDENTITY(1,1),
    SessionId    NVARCHAR(100)  NOT NULL,
    CustomerName NVARCHAR(120)  NULL,
    IsCheckedOut BIT            NOT NULL CONSTRAINT DF_Carts_IsCheckedOut DEFAULT (0),
    CreatedAt    DATETIME2      NOT NULL,
    UpdatedAt    DATETIME2      NOT NULL,
    CONSTRAINT PK_Carts PRIMARY KEY CLUSTERED (Id)
);

CREATE NONCLUSTERED INDEX IX_Carts_SessionId
    ON dbo.Carts (SessionId);
GO

/* -------------------------------------------------------------------------- */
/* Orders                                                                      */
/* -------------------------------------------------------------------------- */
/*
  PaymentMethod (int enum):
    0 = CashOnDelivery, 1 = Card

  Status (int enum):
    0 = Confirmed, 1 = Shipped, 2 = Completed, 3 = Cancelled
*/

CREATE TABLE dbo.Orders
(
    Id              INT             NOT NULL IDENTITY(1,1),
    OrderNumber     NVARCHAR(30)    NOT NULL,
    CustomerName    NVARCHAR(120)   NOT NULL,
    Email           NVARCHAR(150)   NOT NULL,
    Phone           NVARCHAR(30)    NOT NULL,
    ShippingAddress NVARCHAR(250)   NOT NULL,
    City            NVARCHAR(80)    NULL,
    TotalAmount     DECIMAL(18,2)   NOT NULL,
    PaymentMethod   INT             NOT NULL,
    Status          INT             NOT NULL,
    CreatedAt       DATETIME2       NOT NULL,
    CONSTRAINT PK_Orders PRIMARY KEY CLUSTERED (Id)
);

CREATE UNIQUE NONCLUSTERED INDEX IX_Orders_OrderNumber
    ON dbo.Orders (OrderNumber);
GO

/* -------------------------------------------------------------------------- */
/* CartLines                                                                   */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.CartLines
(
    Id          INT             NOT NULL IDENTITY(1,1),
    CartId      INT             NOT NULL,
    ProductId   INT             NOT NULL,
    ProductName NVARCHAR(150)   NOT NULL,
    Quantity    INT             NOT NULL,
    UnitPrice   DECIMAL(18,2)   NOT NULL,
    CONSTRAINT PK_CartLines PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_CartLines_Carts_CartId
        FOREIGN KEY (CartId) REFERENCES dbo.Carts (Id)
        ON DELETE CASCADE
);

CREATE NONCLUSTERED INDEX IX_CartLines_CartId
    ON dbo.CartLines (CartId);
GO

/* -------------------------------------------------------------------------- */
/* OrderItems                                                                  */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.OrderItems
(
    Id          INT             NOT NULL IDENTITY(1,1),
    OrderId     INT             NOT NULL,
    ProductId   INT             NOT NULL,
    ProductName NVARCHAR(150)   NOT NULL,
    Quantity    INT             NOT NULL,
    UnitPrice   DECIMAL(18,2)   NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_OrderItems_Orders_OrderId
        FOREIGN KEY (OrderId) REFERENCES dbo.Orders (Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_OrderItems_Products_ProductId
        FOREIGN KEY (ProductId) REFERENCES dbo.Products (Id)
        ON DELETE CASCADE
);

CREATE NONCLUSTERED INDEX IX_OrderItems_OrderId
    ON dbo.OrderItems (OrderId);

CREATE NONCLUSTERED INDEX IX_OrderItems_ProductId
    ON dbo.OrderItems (ProductId);
GO

/* -------------------------------------------------------------------------- */
/* ProductMedia                                                                */
/* -------------------------------------------------------------------------- */
/* MediaType is stored as INT (app enum). */

CREATE TABLE dbo.ProductMedia
(
    Id               INT            NOT NULL IDENTITY(1,1),
    ProductId        INT            NOT NULL,
    MediaUrl         NVARCHAR(300)  NOT NULL,
    OriginalFileName NVARCHAR(255)  NULL,
    MediaType        INT            NOT NULL,
    SortOrder        INT            NOT NULL CONSTRAINT DF_ProductMedia_SortOrder DEFAULT (0),
    CONSTRAINT PK_ProductMedia PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_ProductMedia_Products_ProductId
        FOREIGN KEY (ProductId) REFERENCES dbo.Products (Id)
        ON DELETE CASCADE
);

CREATE NONCLUSTERED INDEX IX_ProductMedia_ProductId
    ON dbo.ProductMedia (ProductId);
GO

/* -------------------------------------------------------------------------- */
/* ProductReviews                                                              */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.ProductReviews
(
    Id                INT             NOT NULL IDENTITY(1,1),
    ProductId         INT             NOT NULL,
    CustomerAccountId INT             NULL,
    ReviewerName      NVARCHAR(100)   NOT NULL,
    Email             NVARCHAR(200)   NOT NULL,
    Title             NVARCHAR(150)   NOT NULL,
    Comment           NVARCHAR(2000)  NULL,
    Rating            INT             NOT NULL,
    CreatedAt         DATETIME2       NOT NULL,
    CONSTRAINT PK_ProductReviews PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_ProductReviews_Products_ProductId
        FOREIGN KEY (ProductId) REFERENCES dbo.Products (Id)
        ON DELETE CASCADE,
    CONSTRAINT FK_ProductReviews_CustomerAccounts_CustomerAccountId
        FOREIGN KEY (CustomerAccountId) REFERENCES dbo.CustomerAccounts (Id)
        ON DELETE SET NULL
);

CREATE NONCLUSTERED INDEX IX_ProductReviews_ProductId
    ON dbo.ProductReviews (ProductId);

CREATE NONCLUSTERED INDEX IX_ProductReviews_CustomerAccountId
    ON dbo.ProductReviews (CustomerAccountId);
GO

/* -------------------------------------------------------------------------- */
/* ProductReviewMedia                                                          */
/* -------------------------------------------------------------------------- */

CREATE TABLE dbo.ProductReviewMedia
(
    Id               INT            NOT NULL IDENTITY(1,1),
    ProductReviewId  INT            NOT NULL,
    MediaUrl         NVARCHAR(300)  NOT NULL,
    OriginalFileName NVARCHAR(255)  NULL,
    MediaType        INT            NOT NULL,
    SortOrder        INT            NOT NULL CONSTRAINT DF_ProductReviewMedia_SortOrder DEFAULT (0),
    CONSTRAINT PK_ProductReviewMedia PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_ProductReviewMedia_ProductReviews_ProductReviewId
        FOREIGN KEY (ProductReviewId) REFERENCES dbo.ProductReviews (Id)
        ON DELETE CASCADE
);

CREATE NONCLUSTERED INDEX IX_ProductReviewMedia_ProductReviewId
    ON dbo.ProductReviewMedia (ProductReviewId);
GO

COMMIT TRANSACTION;
GO

PRINT 'ECommerce Web tables created successfully.';
GO
