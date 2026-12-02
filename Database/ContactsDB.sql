IF DB_ID('ContactsDB') IS NULL
    CREATE DATABASE ContactsDB;
GO

USE ContactsDB;
GO

IF OBJECT_ID('dbo.Contacts', 'U') IS NOT NULL DROP TABLE dbo.Contacts;
IF OBJECT_ID('dbo.Countries', 'U') IS NOT NULL DROP TABLE dbo.Countries;
GO

CREATE TABLE dbo.Countries (
    CountryID   INT IDENTITY(1,1) PRIMARY KEY,
    CountryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE dbo.Contacts (
    ContactID   INT IDENTITY(1,1) PRIMARY KEY,
    FirstName   NVARCHAR(50)  NOT NULL,
    LastName    NVARCHAR(50)  NOT NULL,
    Email       NVARCHAR(100) NOT NULL DEFAULT '',
    Phone       NVARCHAR(20)  NOT NULL,
    Address     NVARCHAR(200) NOT NULL DEFAULT '',
    DateOfBirth DATETIME      NOT NULL,
    CountryID   INT           NOT NULL REFERENCES dbo.Countries(CountryID),
    ImagePath   NVARCHAR(250) NULL
);
GO

INSERT INTO dbo.Countries (CountryName) VALUES
(N'Palestine'), (N'Jordan'), (N'Egypt'), (N'Saudi Arabia'), (N'United Arab Emirates'),
(N'Lebanon'), (N'Syria'), (N'Iraq'), (N'Qatar'), (N'Kuwait');
GO

INSERT INTO dbo.Contacts (FirstName, LastName, Email, Phone, Address, DateOfBirth, CountryID, ImagePath) VALUES
(N'Ahmad', N'Khalil', N'ahmad.khalil@example.com', N'0590000001', N'Ramallah', '1995-04-12', 1, NULL),
(N'Sara',  N'Nasser', N'sara.nasser@example.com',  N'0790000002', N'Amman',    '1998-09-03', 2, NULL),
(N'Omar',  N'Haddad', N'omar.haddad@example.com',  N'0100000003', N'Cairo',    '1992-01-25', 3, NULL);
GO
