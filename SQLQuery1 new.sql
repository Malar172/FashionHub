UPDATE Products SET Color = 'Brown' WHERE ProductName LIKE '%Brown%';
UPDATE Products SET Color = 'Ivory' WHERE ProductName LIKE '%Ivory%';
UPDATE Products SET Color = 'Peru'  WHERE ProductName LIKE '%Cognac%';

UPDATE Products SET Sizes = 'XS,S,M,L,XL' WHERE ProductName LIKE 'The Autum%';

SELECT Id, ProductName, Sizes, Color FROM Products WHERE ProductName = 'Maxi Dress';
UPDATE Products SET Color = 'Yellow' WHERE Id = 35;

SELECT Id, ProductName, Sizes, Color FROM Products WHERE Id IN (10, 11, 12);

UPDATE Products SET Color = 'Black' WHERE Id = 10;   -- or NULL to remove it

SELECT Id, ProductName, Sizes, Color FROM Products WHERE ProductName LIKE '%Casual%';

SELECT Id, ProductName, Brand, Price, Stock, CategoryId, ImageUrl, Sizes, Color
FROM Products
WHERE Id IN (11, 35);

UPDATE Products SET Color = 'Black' WHERE Id = 35;