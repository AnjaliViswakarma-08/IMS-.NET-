CREATE OR ALTER PROCEDURE dbo.sp_GetSupplierOrderReport
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.SupplierName,
        COALESCE(SUM(oi.Quantity), 0) AS TotalQuantityOrdered,
        COALESCE(SUM(oi.TotalPrice), 0) AS TotalOrderValue
    FROM Suppliers AS s
    LEFT JOIN Products AS p ON p.SupplierId = s.SupplierId
    LEFT JOIN OrderItems AS oi ON oi.ProductId = p.ProductId
    GROUP BY s.SupplierName
    ORDER BY s.SupplierName;
END;
GO
