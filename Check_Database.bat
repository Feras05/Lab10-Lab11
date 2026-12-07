@echo off
color 0A
title Lab 10 - Database Inspection Tool
echo ========================================================
echo         Lab 10: SQL Server Database Inspection
echo         Target: (localdb)\MSSQLLocalDB - Lab10DB
echo ========================================================
echo.

echo [1] USERS IN DATABASE (dbo.usertable):
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d Lab10DB -Q "SET NOCOUNT ON; SELECT Id, username, userpass FROM dbo.usertable;"
echo.

echo [2] BOOK ORDERS (dbo.bookorder):
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d Lab10DB -Q "SET NOCOUNT ON; SELECT Id AS OrderId, custname AS Customer, CONVERT(varchar(10), orderdate, 120) AS OrderDate, total AS TotalSR FROM dbo.bookorder;"
echo.

echo [3] ORDER DETAILS / ITEMS BOUGHT (dbo.orderline):
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d Lab10DB -Q "SET NOCOUNT ON; SELECT id, orderid AS OrderId, itemname AS BookTitle, itemquant AS Qty, itemprice AS PriceSR FROM dbo.orderline;"
echo.

echo [4] CURRENT BOOK STOCK (dbo.book):
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d Lab10DB -Q "SET NOCOUNT ON; SELECT Id, title, price, bookquantity AS Stock FROM dbo.book;"
echo.

echo ========================================================
echo Press any key to refresh, or close this window...
echo ========================================================
pause > nul
cls
goto :eof
