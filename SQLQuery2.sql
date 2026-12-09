IF NOT EXISTS (
    SELECT 1
    FROM dbo.OrderStatus
    WHERE StatusName = 'Pending payment'
)
BEGIN
    INSERT INTO dbo.OrderStatus (StatusName)
    VALUES ('Pending payment');
END;

SELECT Id, StatusName
FROM dbo.OrderStatus;