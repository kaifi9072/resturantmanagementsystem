CREATE DATABASE RestaurantManagementDB;
GO

USE RestaurantManagementDB;
GO

-- Tables

CREATE TABLE Customers
(
    CustomerID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName VARCHAR(100) NOT NULL,
    Phone VARCHAR(20),
    Email VARCHAR(100),
    Address VARCHAR(200),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE Categories
(
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName VARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE MenuItems
(
    MenuItemID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryID INT NOT NULL,
    ItemName VARCHAR(100) NOT NULL,
    Description VARCHAR(250),
    Price DECIMAL(10,2) NOT NULL,
    IsAvailable BIT DEFAULT 1,

    FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID),
    CHECK (Price > 0)
);
GO

CREATE TABLE Orders
(
    OrderID INT IDENTITY(1,1) PRIMARY KEY,
    CustomerID INT NOT NULL,
    OrderDate DATETIME DEFAULT GETDATE(),
    OrderStatus VARCHAR(30) DEFAULT 'Pending',

    FOREIGN KEY (CustomerID) REFERENCES Customers(CustomerID),
    CHECK (OrderStatus IN ('Pending', 'Preparing', 'Completed', 'Cancelled'))
);
GO

CREATE TABLE OrderDetails
(
    OrderDetailID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    MenuItemID INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(10,2) NOT NULL,

    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    FOREIGN KEY (MenuItemID) REFERENCES MenuItems(MenuItemID),
    CHECK (Quantity > 0),
    CHECK (UnitPrice > 0)
);
GO

CREATE TABLE Payments
(
    PaymentID INT IDENTITY(1,1) PRIMARY KEY,
    OrderID INT NOT NULL,
    PaymentDate DATETIME DEFAULT GETDATE(),
    Amount DECIMAL(10,2) NOT NULL,
    PaymentMethod VARCHAR(30) NOT NULL,
    PaymentStatus VARCHAR(30) DEFAULT 'Paid',

    FOREIGN KEY (OrderID) REFERENCES Orders(OrderID),
    CHECK (Amount > 0),
    CHECK (PaymentMethod IN ('Cash', 'Card', 'Online')),
    CHECK (PaymentStatus IN ('Paid', 'Pending', 'Refunded'))
);
GO


-- Stored Procedures

CREATE PROCEDURE sp_AddCustomer
    @CustomerName VARCHAR(100),
    @Phone VARCHAR(20),
    @Email VARCHAR(100),
    @Address VARCHAR(200)
AS
BEGIN
    IF @CustomerName IS NULL OR LTRIM(RTRIM(@CustomerName)) = ''
    BEGIN
        PRINT 'Customer name is required';
        RETURN;
    END

    INSERT INTO Customers (CustomerName, Phone, Email, Address)
    VALUES (@CustomerName, @Phone, @Email, @Address);
END;
GO

CREATE PROCEDURE sp_UpdateCustomer
    @CustomerID INT,
    @CustomerName VARCHAR(100),
    @Phone VARCHAR(20),
    @Email VARCHAR(100),
    @Address VARCHAR(200)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerID = @CustomerID)
    BEGIN
        PRINT 'Customer not found';
        RETURN;
    END

    UPDATE Customers
    SET CustomerName = @CustomerName,
        Phone = @Phone,
        Email = @Email,
        Address = @Address
    WHERE CustomerID = @CustomerID;
END;
GO

CREATE PROCEDURE sp_DeleteCustomer
    @CustomerID INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerID = @CustomerID)
    BEGIN
        PRINT 'Customer not found';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Orders WHERE CustomerID = @CustomerID)
    BEGIN
        PRINT 'Customer has orders and cannot be deleted';
        RETURN;
    END

    DELETE FROM Customers
    WHERE CustomerID = @CustomerID;
END;
GO

CREATE PROCEDURE sp_AddCategory
    @CategoryName VARCHAR(100)
AS
BEGIN
    IF @CategoryName IS NULL OR LTRIM(RTRIM(@CategoryName)) = ''
    BEGIN
        PRINT 'Category name is required';
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM Categories WHERE CategoryName = @CategoryName)
    BEGIN
        PRINT 'Category already exists';
        RETURN;
    END

    INSERT INTO Categories (CategoryName)
    VALUES (@CategoryName);
END;
GO

CREATE PROCEDURE sp_AddMenuItem
    @CategoryID INT,
    @ItemName VARCHAR(100),
    @Description VARCHAR(250),
    @Price DECIMAL(10,2)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Categories WHERE CategoryID = @CategoryID)
    BEGIN
        PRINT 'Category not found';
        RETURN;
    END

    IF @Price <= 0
    BEGIN
        PRINT 'Price must be greater than zero';
        RETURN;
    END

    INSERT INTO MenuItems (CategoryID, ItemName, Description, Price)
    VALUES (@CategoryID, @ItemName, @Description, @Price);
END;
GO

CREATE PROCEDURE sp_UpdateMenuItem
    @MenuItemID INT,
    @ItemName VARCHAR(100),
    @Description VARCHAR(250),
    @Price DECIMAL(10,2),
    @IsAvailable BIT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM MenuItems WHERE MenuItemID = @MenuItemID)
    BEGIN
        PRINT 'Menu item not found';
        RETURN;
    END

    IF @Price <= 0
    BEGIN
        PRINT 'Price must be greater than zero';
        RETURN;
    END

    UPDATE MenuItems
    SET ItemName = @ItemName,
        Description = @Description,
        Price = @Price,
        IsAvailable = @IsAvailable
    WHERE MenuItemID = @MenuItemID;
END;
GO

CREATE PROCEDURE sp_CreateOrder
    @CustomerID INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Customers WHERE CustomerID = @CustomerID)
    BEGIN
        PRINT 'Customer not found';
        RETURN;
    END

    INSERT INTO Orders (CustomerID)
    VALUES (@CustomerID);

    SELECT SCOPE_IDENTITY() AS OrderID;
END;
GO

CREATE PROCEDURE sp_AddOrderDetail
    @OrderID INT,
    @MenuItemID INT,
    @Quantity INT
AS
BEGIN
    DECLARE @Price DECIMAL(10,2);

    IF NOT EXISTS (SELECT 1 FROM Orders WHERE OrderID = @OrderID)
    BEGIN
        PRINT 'Order not found';
        RETURN;
    END

    IF @Quantity <= 0
    BEGIN
        PRINT 'Quantity must be greater than zero';
        RETURN;
    END

    SELECT @Price = Price
    FROM MenuItems
    WHERE MenuItemID = @MenuItemID
      AND IsAvailable = 1;

    IF @Price IS NULL
    BEGIN
        PRINT 'Menu item not found or unavailable';
        RETURN;
    END

    INSERT INTO OrderDetails (OrderID, MenuItemID, Quantity, UnitPrice)
    VALUES (@OrderID, @MenuItemID, @Quantity, @Price);
END;
GO

CREATE PROCEDURE sp_RecordPayment
    @OrderID INT,
    @Amount DECIMAL(10,2),
    @PaymentMethod VARCHAR(30)
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Orders WHERE OrderID = @OrderID)
    BEGIN
        PRINT 'Order not found';
        RETURN;
    END

    IF @Amount <= 0
    BEGIN
        PRINT 'Amount must be greater than zero';
        RETURN;
    END

    INSERT INTO Payments (OrderID, Amount, PaymentMethod)
    VALUES (@OrderID, @Amount, @PaymentMethod);
END;
GO

CREATE PROCEDURE sp_GetOrderDetails
    @OrderID INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Orders WHERE OrderID = @OrderID)
    BEGIN
        PRINT 'Order not found';
        RETURN;
    END

    SELECT
        O.OrderID,
        C.CustomerName,
        M.ItemName,
        OD.Quantity,
        OD.UnitPrice,
        OD.Quantity * OD.UnitPrice AS ItemTotal
    FROM Orders O
    INNER JOIN Customers C ON O.CustomerID = C.CustomerID
    INNER JOIN OrderDetails OD ON O.OrderID = OD.OrderID
    INNER JOIN MenuItems M ON OD.MenuItemID = M.MenuItemID
    WHERE O.OrderID = @OrderID;
END;
GO


-- Functions

-- Scalar functions

CREATE FUNCTION fn_GetOrderTotal
(
    @OrderID INT
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Total DECIMAL(10,2);

    SELECT @Total = SUM(Quantity * UnitPrice)
    FROM OrderDetails
    WHERE OrderID = @OrderID;

    RETURN ISNULL(@Total, 0);
END;
GO

CREATE FUNCTION fn_CustomerOrderCount
(
    @CustomerID INT
)
RETURNS INT
AS
BEGIN
    DECLARE @Total INT;

    SELECT @Total = COUNT(*)
    FROM Orders
    WHERE CustomerID = @CustomerID;

    RETURN ISNULL(@Total, 0);
END;
GO

CREATE FUNCTION fn_GetMenuPrice
(
    @MenuItemID INT
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Price DECIMAL(10,2);

    SELECT @Price = Price
    FROM MenuItems
    WHERE MenuItemID = @MenuItemID;

    RETURN ISNULL(@Price, 0);
END;
GO

CREATE FUNCTION fn_GetPaidAmount
(
    @OrderID INT
)
RETURNS DECIMAL(10,2)
AS
BEGIN
    DECLARE @Amount DECIMAL(10,2);

    SELECT @Amount = SUM(Amount)
    FROM Payments
    WHERE OrderID = @OrderID
      AND PaymentStatus = 'Paid';

    RETURN ISNULL(@Amount, 0);
END;
GO


-- Inline table-valued functions

CREATE FUNCTION fn_CustomerOrders
(
    @CustomerID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT OrderID, CustomerID, OrderDate, OrderStatus
    FROM Orders
    WHERE CustomerID = @CustomerID
);
GO

CREATE FUNCTION fn_MenuByCategory
(
    @CategoryID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT MenuItemID, ItemName, Description, Price
    FROM MenuItems
    WHERE CategoryID = @CategoryID
);
GO

CREATE FUNCTION fn_OrderItems
(
    @OrderID INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT
        M.ItemName,
        OD.Quantity,
        OD.UnitPrice,
        OD.Quantity * OD.UnitPrice AS Total
    FROM OrderDetails OD
    INNER JOIN MenuItems M ON OD.MenuItemID = M.MenuItemID
    WHERE OD.OrderID = @OrderID
);
GO


-- Multi-statement table-valued functions

CREATE FUNCTION fn_OrderPaymentSummary
(
    @OrderID INT
)
RETURNS @Result TABLE
(
    OrderID INT,
    OrderTotal DECIMAL(10,2),
    PaidAmount DECIMAL(10,2),
    RemainingAmount DECIMAL(10,2)
)
AS
BEGIN
    DECLARE @Total DECIMAL(10,2);
    DECLARE @Paid DECIMAL(10,2);

    SELECT @Total = SUM(Quantity * UnitPrice)
    FROM OrderDetails
    WHERE OrderID = @OrderID;

    SELECT @Paid = SUM(Amount)
    FROM Payments
    WHERE OrderID = @OrderID
      AND PaymentStatus = 'Paid';

    SET @Total = ISNULL(@Total, 0);
    SET @Paid = ISNULL(@Paid, 0);

    INSERT INTO @Result
    VALUES (@OrderID, @Total, @Paid, @Total - @Paid);

    RETURN;
END;
GO

CREATE FUNCTION fn_CustomerSpending
(
    @CustomerID INT
)
RETURNS @Result TABLE
(
    CustomerID INT,
    CustomerName VARCHAR(100),
    TotalOrders INT,
    TotalSpending DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO @Result
    SELECT
        C.CustomerID,
        C.CustomerName,
        COUNT(DISTINCT O.OrderID),
        ISNULL(SUM(OD.Quantity * OD.UnitPrice), 0)
    FROM Customers C
    LEFT JOIN Orders O ON C.CustomerID = O.CustomerID
    LEFT JOIN OrderDetails OD ON O.OrderID = OD.OrderID
    WHERE C.CustomerID = @CustomerID
    GROUP BY C.CustomerID, C.CustomerName;

    RETURN;
END;
GO

CREATE FUNCTION fn_MenuSalesSummary()
RETURNS @Result TABLE
(
    MenuItemID INT,
    ItemName VARCHAR(100),
    TotalQuantity INT,
    TotalSales DECIMAL(10,2)
)
AS
BEGIN
    INSERT INTO @Result
    SELECT
        M.MenuItemID,
        M.ItemName,
        ISNULL(SUM(OD.Quantity), 0),
        ISNULL(SUM(OD.Quantity * OD.UnitPrice), 0)
    FROM MenuItems M
    LEFT JOIN OrderDetails OD ON M.MenuItemID = OD.MenuItemID
    GROUP BY M.MenuItemID, M.ItemName;

    RETURN;
END;
GO


-- Triggers

CREATE TRIGGER trg_CheckMenuAvailability
ON OrderDetails
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS
    (
        SELECT 1
        FROM inserted I
        INNER JOIN MenuItems M ON I.MenuItemID = M.MenuItemID
        WHERE M.IsAvailable = 0
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('This menu item is not available', 16, 1);
        RETURN;
    END
END;
GO

CREATE TRIGGER trg_CheckPaymentAmount
ON Payments
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS
    (
        SELECT P.OrderID
        FROM Payments P
        INNER JOIN
        (
            SELECT DISTINCT OrderID
            FROM inserted
        ) I ON P.OrderID = I.OrderID
        WHERE P.PaymentStatus = 'Paid'
        GROUP BY P.OrderID
        HAVING SUM(P.Amount) >
        (
            SELECT ISNULL(SUM(OD.Quantity * OD.UnitPrice), 0)
            FROM OrderDetails OD
            WHERE OD.OrderID = P.OrderID
        )
    )
    BEGIN
        ROLLBACK TRANSACTION;
        RAISERROR('Payment cannot be greater than the order total', 16, 1);
        RETURN;
    END
END;
GO


-- Views

CREATE VIEW vw_MenuDetails
AS
SELECT
    M.MenuItemID,
    M.ItemName,
    C.CategoryName,
    M.Description,
    M.Price,
    M.IsAvailable
FROM MenuItems M
INNER JOIN Categories C ON M.CategoryID = C.CategoryID;
GO

CREATE VIEW vw_OrderSummary
AS
SELECT
    O.OrderID,
    C.CustomerName,
    O.OrderDate,
    O.OrderStatus,
    ISNULL(SUM(OD.Quantity * OD.UnitPrice), 0) AS OrderTotal
FROM Orders O
INNER JOIN Customers C ON O.CustomerID = C.CustomerID
LEFT JOIN OrderDetails OD ON O.OrderID = OD.OrderID
GROUP BY
    O.OrderID,
    C.CustomerName,
    O.OrderDate,
    O.OrderStatus;
GO

CREATE VIEW vw_PaymentDetails
AS
SELECT
    P.PaymentID,
    P.OrderID,
    C.CustomerName,
    P.PaymentDate,
    P.Amount,
    P.PaymentMethod,
    P.PaymentStatus
FROM Payments P
INNER JOIN Orders O ON P.OrderID = O.OrderID
INNER JOIN Customers C ON O.CustomerID = C.CustomerID;
GO