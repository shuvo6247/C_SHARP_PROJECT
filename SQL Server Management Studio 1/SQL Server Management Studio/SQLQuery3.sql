CREATE TABLE [POULTRY].[dbo].[Signup] (
    [Id] INT PRIMARY KEY IDENTITY(1,1),
    [Name] VARCHAR(100) NOT NULL,
    [FarmName] VARCHAR(150),
    [Phone] VARCHAR(20) NOT NULL,
    [Email] VARCHAR(100),
    [Password] VARCHAR(255) NOT NULL
);
 