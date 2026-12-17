-- New table used by the "Dépenses" page and the profit calculation.
-- The application creates it automatically when it starts,
-- so you only need this script if you want to create it by hand.

IF OBJECT_ID('dbo.Expenses', 'U') IS NULL
CREATE TABLE dbo.Expenses (
    ExpenseID   INT IDENTITY(1,1) PRIMARY KEY,
    CarID       INT NULL,
    Category    NVARCHAR(30) NOT NULL,
    Description NVARCHAR(200) NULL,
    Amount      DECIMAL(10,2) NOT NULL,
    ExpenseDate DATE NOT NULL DEFAULT (CONVERT(date, GETDATE())),
    CONSTRAINT FK_Expenses_Cars FOREIGN KEY (CarID) REFERENCES dbo.Cars(CarID) ON DELETE SET NULL
);
