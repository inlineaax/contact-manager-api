IF DB_ID(N'ContactManagerDb') IS NULL
BEGIN
    CREATE DATABASE ContactManagerDb;
END;
GO

USE ContactManagerDb;
GO

IF OBJECT_ID(N'dbo.Contacts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Contacts
    (
        Id UNIQUEIDENTIFIER NOT NULL,
        Name NVARCHAR(150) NOT NULL,
        BirthDate DATE NOT NULL,
        Gender NVARCHAR(20) NOT NULL,
        IsActive BIT NOT NULL,
        CreatedAt DATETIME2(0) NOT NULL,
        UpdatedAt DATETIME2(0) NOT NULL,
        CONSTRAINT PK_Contacts PRIMARY KEY (Id),
        CONSTRAINT CK_Contacts_Gender CHECK (Gender IN ('Male', 'Female', 'Other', 'NotInformed')),
        CONSTRAINT CK_Contacts_BirthDate CHECK (BirthDate <= CAST(GETDATE() AS DATE))
    );

    CREATE INDEX IX_Contacts_IsActive ON dbo.Contacts(IsActive);
END;
GO
