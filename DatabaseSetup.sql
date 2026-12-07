-- =============================================
-- Lab 10 Database Setup Script (SQL Server)
-- Target instance: (localdb)\MSSQLLocalDB
-- =============================================

IF DB_ID('Lab10DB') IS NULL
BEGIN
    CREATE DATABASE [Lab10DB];
END
GO

USE [Lab10DB];
GO

-- Part 1: User Authentication Table
IF OBJECT_ID('dbo.usertable', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[usertable] (
        [Id]       INT          IDENTITY (1, 1) NOT NULL,
        [username] VARCHAR (50) NULL,
        [userpass] VARCHAR (50) NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    INSERT INTO [dbo].[usertable] ([username], [userpass]) VALUES
    ('aiman', '1111'),
    ('ali', '2222'),
    ('admin', '1234');
END
GO

-- Part 2: Books Catalog Table
IF OBJECT_ID('dbo.book', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[book] (
        [Id]           INT           IDENTITY (1, 1) NOT NULL,
        [title]        VARCHAR (50)  NULL,
        [description]  VARCHAR (50)  NULL,
        [price]        INT           NULL,
        [bookquantity] INT           NULL,
        [cata]         INT           NULL,
        [image]        VARCHAR (MAX) NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    );

    INSERT INTO [dbo].[book] ([title], [description], [price], [bookquantity], [cata], [image]) VALUES
    ('The Psychology of Money', 'Timeless lessons on wealth and happiness', 100, 10, 1, 'book_psychology.png'),
    ('A Beginner Guide To The Stock Market', 'Everything you need to start investing', 100, 15, 1, 'book_stock.png'),
    ('Physics & Scientific Thinking', 'Foundations of modern science', 100, 8, 1, 'book_psychology.png'),
    ('C# 12 & .NET 10 Programming', 'Complete guide to C# and .NET', 120, 20, 2, 'book_csharp.png'),
    ('.NET MAUI Cross-Platform Apps', 'Build Android, iOS, and Windows apps', 135, 12, 2, 'book_maui.png'),
    ('Calculus Volume I', 'Differential and integral calculus', 90, 14, 3, 'book_calc.png'),
    ('Linear Algebra Essentials', 'Vectors, matrices, and applications', 95, 11, 3, 'book_calc.png'),
    ('Network & IT Administration', 'Enterprise IT infrastructure essentials', 110, 9, 4, 'book_net.png'),
    ('Cybersecurity Fundamentals', 'Core network and system defense', 125, 16, 4, 'book_net.png'),
    ('Atomic Habits', 'Build good habits and break bad ones', 85, 18, 5, 'book_psychology.png'),
    ('Deep Work', 'Rules for focused success', 95, 10, 5, 'book_stock.png'),
    ('SQL Server & Data Modeling', 'Database design and T-SQL queries', 130, 13, 6, 'book_net.png'),
    ('Data Science with Python', 'Analytics and machine learning basics', 140, 7, 6, 'book_csharp.png');
END
GO

-- Part 2: Book Orders Table
IF OBJECT_ID('dbo.bookorder', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[bookorder] (
        [Id]        INT          NOT NULL IDENTITY (1, 1),
        [custname]  VARCHAR (50) NOT NULL,
        [orderdate] DATE         NOT NULL DEFAULT (getdate()),
        [total]     INT          NULL,
        PRIMARY KEY CLUSTERED ([Id] ASC)
    );
END
GO

-- Part 2: Order Line Items Table
IF OBJECT_ID('dbo.orderline', 'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[orderline] (
        [id]        INT          IDENTITY (1, 1) NOT NULL,
        [itemname]  VARCHAR (50) NOT NULL,
        [itemquant] INT          NOT NULL,
        [itemprice] INT          NOT NULL,
        [orderid]   INT          NOT NULL,
        PRIMARY KEY ([id])
    );
END
GO
