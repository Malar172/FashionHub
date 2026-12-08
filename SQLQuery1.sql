IF NOT EXISTS (
    SELECT 1 FROM dbo.Category WHERE CategoryName = 'Jackets'
)
BEGIN
    INSERT INTO dbo.Category (CategoryName) VALUES ('Jackets');
END;

SELECT Id, CategoryName FROM dbo.Category;