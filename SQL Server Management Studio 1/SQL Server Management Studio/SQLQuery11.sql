CREATE TABLE PoultryFlocks (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FlockName NVARCHAR(100) NOT NULL,
    BreedName NVARCHAR(100),
    StartDate DATE,
    StartAge INT,
    OpeningBirds INT,
    ShedNumber NVARCHAR(50),
    Status NVARCHAR(20) DEFAULT 'Active'
);