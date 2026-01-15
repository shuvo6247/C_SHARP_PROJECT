CREATE TABLE [POULTRY].[dbo].[Flocks] (
    [FlockId] INT PRIMARY KEY IDENTITY(1,1),
    [FarmName] VARCHAR(150) NOT NULL, -- Login kora user-er farm name
    [FlockName] VARCHAR(50) NOT NULL, -- Jemon: Flock A, Batch 2024
    [Breed] VARCHAR(100),            -- Murgir jaat
    [StartDate] DATE DEFAULT GETDATE(),
    [InitialCount] INT NOT NULL       -- Shuru-te koyta murgi chilo
);