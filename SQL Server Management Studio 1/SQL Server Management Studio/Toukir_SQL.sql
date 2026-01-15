-- Members Table Creation
CREATE TABLE Members (
    MemberID INT PRIMARY KEY,
    FullName VARCHAR(100),
    JoinDate DATE,
    Email VARCHAR(100)
);
 
-- Events Table Creation
CREATE TABLE Events (
    EventID INT PRIMARY KEY,
    EventName VARCHAR(100),
    EventDate DATE,
    Capacity INT
);
 
-- Registrations Table Creation
CREATE TABLE Registrations (
    RegistrationID INT PRIMARY KEY,
    MemberID INT FOREIGN KEY REFERENCES Members(MemberID),
    EventID INT FOREIGN KEY REFERENCES Events(EventID),
    RegistrationDate DATE,
    PaymentStatus VARCHAR(20) -- 'Paid', 'Pending', 'Cancelled'
);


-- Sample Data of Members
INSERT INTO Members VALUES
(1, 'MD Toukir Ahmed', '2023-01-15', 'toukir@.com'),
(2, 'MD Anik Mahamud ', '2023-02-20', 'anik@.com'),
(3, 'MD Junaid Al Islam', '2023-03-10', 'junaid@.com');
 
-- Sample Data of  Events
INSERT INTO Events VALUES
(101, 'Summer Marathon', '2024-07-10', 100),
(102, 'Winter Sprint', '2024-12-05', 50),
(103, 'Autumn Hike', '2024-10-01', 30);
 
-- Sample Data of Registrations
INSERT INTO Registrations VALUES
(1, 1, 101, '2024-06-01', 'Paid'),
(2, 2, 101, '2024-06-03', 'Pending'),
(3, 3, 101, '2024-06-05', 'Paid'),
(4, 1, 102, '2024-11-01', 'Cancelled'),
(5, 2, 102, '2024-11-02', 'Paid'),
(6, 3, 102, '2024-11-03', 'Paid'),
(7, 2, 103, '2024-09-01', 'Cancelled'),
(8, 1, 101, '2024-11-02', 'Paid'),
(9, 3, 102, '2024-11-03', 'Paid'),
(10, 1, 103, '2024-09-01', 'Cancelled');



-- CTE to get count of 'Paid' registrations per event

WITH PaidRegistrations AS (

    SELECT

        EventID,

        COUNT(*) AS PaidCount

    FROM Registrations

    WHERE PaymentStatus = 'Paid'

    GROUP BY EventID

)

SELECT

    e.EventID,

    e.EventName,

    e.EventDate,

    e.Capacity,

    ISNULL(pr.PaidCount, 0) AS PaidRegistrations,

    CAST(ISNULL(pr.PaidCount * 100.0 / e.Capacity, 0) AS DECIMAL(5,2)) AS CapacityFilledPercent,

    CASE 

        WHEN ISNULL(pr.PaidCount, 0) > 0.9 * e.Capacity THEN 'Yes'

        ELSE 'No'

    END AS IsOver90PercentCapacity

FROM Events e

LEFT JOIN PaidRegistrations pr ON e.EventID = pr.EventID

ORDER BY e.EventDate;
 
-- Indexing Recommendations:

-- 1. Create a non-clustered index on EventID and PaymentStatus helps speed up searches for registrations by event and payment status.
-- 2. Create a non-clustered index on EventDate speeds up sorting and filtering events by date.
 


 CREATE PROCEDURE GetEventRegistrationDetails

    @EventID INT

AS

BEGIN

    SET NOCOUNT ON;
 
    -- Check if EventID exists or not

    IF NOT EXISTS (SELECT 1 FROM Events WHERE EventID = @EventID)

    BEGIN

        RAISERROR('Invalid EventID. Event not found.', 16, 1);

        RETURN;

    END
 
    -- Return Event Info

    SELECT 

        EventName,

        EventDate,

        Capacity

    FROM Events

    WHERE EventID = @EventID;
 
    -- Return Paid Registrations

    SELECT 

        m.FullName,

        r.RegistrationDate

    FROM Registrations r

    INNER JOIN Members m ON r.MemberID = m.MemberID

    WHERE r.EventID = @EventID AND r.PaymentStatus = 'Paid'

    ORDER BY r.RegistrationDate;

END

 

 EXEC GetEventRegistrationDetails @EventID = 101;

-- I chose an INNER JOIN between Registrations and Members because the task is specifically interested in finding details about members with 'Paid' registrations.  
-- This ensures I retrieve the relevant data in a single query without unnecessary null results.
-- The `WHERE` clause is used to filter the registration status, as only 'Paid' records are needed.