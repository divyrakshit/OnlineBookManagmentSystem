IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'OnlineBookstoreDb')
BEGIN
    CREATE DATABASE OnlineBookstoreDb;
END
GO
USE OnlineBookstoreDb;
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' and xtype='U')
BEGIN
    CREATE TABLE Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username VARCHAR(50) NOT NULL,
        Email VARCHAR(100) NOT NULL UNIQUE,
        PasswordHash VARCHAR(255) NOT NULL,
        Role VARCHAR(20) NOT NULL DEFAULT 'User',
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Books' and xtype='U')
BEGIN
    CREATE TABLE Books (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Title VARCHAR(255) NOT NULL,
        Author VARCHAR(150) NOT NULL,
        Price DECIMAL(10, 2) NOT NULL,
        Description TEXT,
        ImageUrl VARCHAR(255),
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CartItems' and xtype='U')
BEGIN
    CREATE TABLE CartItems (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        BookId INT NOT NULL,
        Quantity INT NOT NULL DEFAULT 1,
        AddedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(Id),
        FOREIGN KEY (BookId) REFERENCES Books(Id)
    );
END
GO
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reviews' and xtype='U')
BEGIN
    CREATE TABLE Reviews (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        BookId INT NOT NULL,
        Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
        CommentText TEXT,
        CreatedAt DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (UserId) REFERENCES Users(Id),
        FOREIGN KEY (BookId) REFERENCES Books(Id)
    );
END
GO
