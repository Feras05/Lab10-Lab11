-- =============================================
-- Lab 10: View and Verify Database Data
-- Execute in Visual Studio SQL Query or SSMS
-- =============================================

USE [Lab10DB];
GO

-- 1. Check all users
SELECT [Id], [username], [userpass] 
FROM dbo.usertable;

-- 2. Check all placed orders
SELECT [Id] AS OrderId, [custname] AS Customer, [orderdate] AS OrderDate, [total] AS TotalAmount
FROM dbo.bookorder
ORDER BY [Id] DESC;

-- 3. Check individual book line items per order
SELECT 
    ol.[id] AS LineId,
    ol.[orderid] AS OrderId,
    bo.[custname] AS Customer,
    ol.[itemname] AS BookTitle,
    ol.[itemquant] AS Quantity,
    ol.[itemprice] AS UnitPrice,
    (ol.[itemquant] * ol.[itemprice]) AS LineTotal
FROM dbo.orderline ol
LEFT JOIN dbo.bookorder bo ON ol.[orderid] = bo.[Id]
ORDER BY ol.[orderid] DESC, ol.[id] ASC;

-- 4. Check book stock quantities
SELECT [Id], [title], [price], [bookquantity] AS RemainingStock, [cata] AS Category
FROM dbo.book;
GO
