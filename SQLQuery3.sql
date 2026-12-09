IF NOT EXISTS (
    SELECT 1
    FROM dbo.OrderStatus
    WHERE StatusName = 'Paid'
)
BEGIN
    INSERT INTO dbo.OrderStatus (StatusName)
    VALUES ('Paid');
END;

SELECT Id, StatusName
FROM dbo.OrderStatus;