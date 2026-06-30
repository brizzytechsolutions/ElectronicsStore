IF OBJECT_ID(N'dbo.usp_GetTopProductsByMonth', N'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_GetTopProductsByMonth;
GO

CREATE PROCEDURE dbo.usp_GetTopProductsByMonth
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH MonthRange AS (
        SELECT
            YEAR(DATEADD(MONTH, -n, GETUTCDATE())) AS SalesYear,
            MONTH(DATEADD(MONTH, -n, GETUTCDATE())) AS SalesMonth,
            DATEFROMPARTS(
                YEAR(DATEADD(MONTH, -n, GETUTCDATE())),
                MONTH(DATEADD(MONTH, -n, GETUTCDATE())),
                1) AS MonthStart
        FROM (VALUES (0), (1), (2)) AS v(n)
    ),
    MonthlySales AS (
        SELECT
            mr.SalesYear,
            mr.SalesMonth,
            ol.ProductId,
            SUM(ol.Quantity) AS TotalQuantitySold,
            COUNT(DISTINCT o.CustomerId) AS UniqueCustomers
        FROM MonthRange mr
        INNER JOIN dbo.Orders o
            ON o.OrderDate >= mr.MonthStart
            AND o.OrderDate < DATEADD(MONTH, 1, mr.MonthStart)
        INNER JOIN dbo.OrderLines ol ON ol.OrderId = o.Id
        GROUP BY mr.SalesYear, mr.SalesMonth, ol.ProductId
    ),
    Ranked AS (
        SELECT
            ms.SalesYear,
            ms.SalesMonth,
            ms.ProductId,
            p.Name AS ProductName,
            p.Sku,
            ms.TotalQuantitySold,
            ms.UniqueCustomers,
            ROW_NUMBER() OVER (
                PARTITION BY ms.SalesYear, ms.SalesMonth
                ORDER BY ms.TotalQuantitySold DESC, p.Name ASC
            ) AS ProductRank
        FROM MonthlySales ms
        INNER JOIN dbo.Products p ON p.Id = ms.ProductId
    )
    SELECT
        SalesYear,
        SalesMonth,
        ProductRank,
        ProductId,
        ProductName,
        Sku,
        TotalQuantitySold,
        UniqueCustomers
    FROM Ranked
    WHERE ProductRank <= 10
    ORDER BY SalesYear DESC, SalesMonth DESC, ProductRank ASC;
END;
GO
