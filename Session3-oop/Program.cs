// See https://aka.ms/new-console-template for more information
using System;

WashingMachine wm = new WashingMachine("LG", "TurboWash", 2000, 7, 1200, true);
wm.TurnOn();
wm.ShowInfo();
wm.StartWash();
wm.Rinse();
wm.Spin();
wm.TurnOff();


Refrigerator fridge = new Refrigerator("Samsung", "CoolTech", 150, 350, true, 5);
fridge.TurnOn();
fridge.ShowInfo();
fridge.Cool();
fridge.Defrost();
fridge.SetTemperature(-3);
fridge.TurnOff();


Microwave mw = new Microwave("Panasonic", "QuickHeat", 1200, 800, true, 5);
mw.TurnOn();
mw.ShowInfo();
mw.Heat();
mw.Grill();
mw.Stop();
mw.TurnOff();


AirConditioner ac = new AirConditioner("Carrier", "MaxCool", 2200, 18000, 3, "Cool");
ac.TurnOn();
ac.ShowInfo();
ac.CoolRoom();
ac.ChangeFanSpeed(5);
ac.HeatRoom(); 
ac.TurnOff();

//-------------------------------------------------

GraduateStudent grad = new GraduateStudent(
            "Ahmed Ali",   
            25,            
            "ST123",       
            "Computer Science", 
            "AI in Healthcare", 
            "Dr. Mohamed"  
        );

grad.ShowDetails();

grad.Study();

grad.DefendThesis();

Console.WriteLine("Program finished, objects will be destroyed soon...");

#region Q3 - Create Array of Employees
Employee[] EmpArr = new Employee[3]
{
    new Employee(1, "Ahmed", Employee.SecurityLevelEnum.DBA, 15000, new HiringDate(1, 5, 2020), "M"),
    new Employee(2, "Sara", Employee.SecurityLevelEnum.guest, 5000, new HiringDate(15, 1, 2023), "F"),
    new Employee(3, "Omar", Employee.SecurityLevelEnum.SecurityOfficer, 20000, new HiringDate(10, 10, 2019), "M")
};

foreach (Employee emp in EmpArr)
{
    Console.WriteLine(emp);
}
#endregion

#region Q1 - Employee Class
internal class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }

    public enum SecurityLevelEnum
    {
        guest,
        developer,
        secretary,
        DBA,
        SecurityOfficer
    }

    public SecurityLevelEnum SecurityLevel { get; set; }

    private decimal salary;
    public decimal Salary
    {
        get => salary;
        set => salary = value < 0 ? 0 : value; // Validation: Salary can't be negative
    }

    public HiringDate HireDate { get; set; }

    private string gender = "M"; // Default value
    public string Gender
    {
        get => gender;
        private set
        {
            if (value == "M" || value == "F")
                gender = value;
            else
                gender = "M"; // fallback to M if invalid
        }
    }

    // Default constructor
    public Employee() { }

    // Parameterized constructor
    public Employee(int id, string name, SecurityLevelEnum securityLevel, decimal salary, HiringDate hireDate, string gender)
    {
        Id = id;
        Name = name;
        SecurityLevel = securityLevel;
        Salary = salary;
        HireDate = hireDate;
        Gender = gender;
    }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}, SecurityLevel: {SecurityLevel}, " +
               $"Salary: {String.Format("{0:C}", Salary)}, HireDate: {HireDate}, Gender: {Gender}";
    }
}
#endregion

#region Q2 - HiringDate Class
public class HiringDate
{
    private int day;
    private int month;
    private int year;

    public int Day
    {
        get => day;
        set => day = value < 1 ? 1 : (value > 31 ? 31 : value);
    }

    public int Month
    {
        get => month;
        set => month = value < 1 ? 1 : (value > 12 ? 12 : value);
    }

    public int Year
    {
        get => year;
        set => year = value < 1 ? DateTime.Now.Year : value;
    }

    public HiringDate() { }

    public HiringDate(int day, int month, int year)
    {
        Year = year;
        Month = month;
        Day = day;
    }

    public override string ToString()
    {
        return $"{Day:D2}/{Month:D2}/{Year}";
    }
}
#endregion

#region Q4
class Appliance
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public double PowerUsage { get; set; }

    public Appliance(string brand, string model, double powerUsage)
    {
        if (string.IsNullOrWhiteSpace(brand))
            throw new ArgumentException("Brand cannot be empty");
        if (string.IsNullOrWhiteSpace(model))
            throw new ArgumentException("Model cannot be empty");
        if (powerUsage <= 0)
            throw new ArgumentException("Power usage must be greater than 0");

        Brand = brand;
        Model = model;
        PowerUsage = powerUsage;
    }

    public void TurnOn()
    {
        Console.WriteLine($"Appliance [{Brand} {Model}] is now ON");
    }
    public void TurnOff()
    {
        Console.WriteLine($"Appliance [{Brand} {Model}] is now OFF");
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Brand: {Brand}, Model: {Model}, Power Usage: {PowerUsage}W")
    }
    ~Appliance()
    {
        Console.WriteLine($"Appliance [{Brand} {Model}] destroyed");
    }
}

class WashingMachine : Appliance
{
    

    public double Capacity { get; set; }
    public double SpinSpeed { get; set; }
    public bool HasDryer { get; set; }

    public WashingMachine(string brand, string model, double powerUsage, double capacity, double spinSpeed, bool hasDryer)
        : base(brand, model, powerUsage)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than 0");
        if (spinSpeed <= 0)
            throw new ArgumentException("SpinSpeed must be greater than 0");

        Capacity = capacity;
        SpinSpeed = spinSpeed;
        HasDryer = hasDryer;
    }

    public void StartWash()
    {
        Console.WriteLine($"Started washing with capacity {Capacity} kg");
    }

    public void Rinse()
    {
        Console.WriteLine("Rinsing clothes");
    }
    public void Spin()
    {
        if (SpinSpeed > 0)
        {
            Console.WriteLine($"Spinning at {SpinSpeed} rpm");
        }
    }
    ~WashingMachine()
    {
        Console.WriteLine("WashingMachine destroyed");
    }
}
class Refrigerator : Appliance
{
    public double Volume { get; set; }
    public bool HasFreezer { get; set; }

    private double temperature;
    public double Temperature
    {
        get => temperature;
        set
        {
            if (value < -5 || value > 10)
                throw new ArgumentException("Temperature must be between -5 and 10 °C");
            temperature = value;
        }
    }

    public Refrigerator(string brand, string model, double powerUsage, double volume, bool hasFreezer, double temperature)
        : base(brand, model, powerUsage)
    {
        if (volume <= 0)
            throw new ArgumentException("Volume must be greater than 0");

        Volume = volume;
        HasFreezer = hasFreezer;
        Temperature = temperature; // uses property validation
    }

    public void Cool()
    {
        if (Temperature <= 10)
            Console.WriteLine($"Cooling to {Temperature}°C");
        else
            Console.WriteLine("Invalid cooling temperature!");
    }

    public void Defrost()
    {
        Console.WriteLine("Defrosting...");
    }

    public void SetTemperature(int temp)
    {
        if (temp >= -5 && temp <= 10)
        {
            Temperature = temp;
            Console.WriteLine($"Temperature set to {Temperature}°C");
        }
        else
        {
            Console.WriteLine("Invalid temperature");
        }
    }

    ~Refrigerator()
    {
        Console.WriteLine("Refrigerator destroyed");
    }
}

class Microwave : Appliance
{
    public double Wattage { get; set; }
    public bool HasGrill { get; set; }
    public int Timer { get; set; }

    public Microwave(string brand, string model, double powerUsage, double wattage, bool hasGrill, int timer)
        : base(brand, model, powerUsage)
    {
        if (wattage <= 0)
            throw new ArgumentException("Wattage must be greater than 0");
        if (timer < 0)
            throw new ArgumentException("Timer must be 0 or more");

        Wattage = wattage;
        HasGrill = hasGrill;
        Timer = timer;
    }

    public void Heat()
    {
        if (Timer > 0)
            Console.WriteLine($"Heating for {Timer} minutes at {Wattage} watts");
        else
            Console.WriteLine("Please set a valid timer before heating");
    }

    public void Grill()
    {
        if (HasGrill)
            Console.WriteLine("Grilling food");
        else
            Console.WriteLine("No grill available");
    }

    public void Stop()
    {
        Console.WriteLine("Microwave stopped");
    }

    ~Microwave()
    {
        Console.WriteLine("Microwave destroyed");
    }
}
class AirConditioner : Appliance
{
    public double BTU { get; set; }
    private int fanSpeed;
    public int FanSpeed
    {
        get => fanSpeed;
        set
        {
            if (value < 1 || value > 5)
                throw new ArgumentException("Fan speed must be between 1 and 5");
            fanSpeed = value;
        }
    }

    private string mode;
    public string Mode
    {
        get => mode;
        set
        {
            if (value == "Cool" || value == "Heat" || value == "Fan")
                mode = value;
            else
                throw new ArgumentException("Mode must be Cool, Heat, or Fan");
        }
    }

    public AirConditioner(string brand, string model, double powerUsage, double btu, int fanSpeed, string mode)
        : base(brand, model, powerUsage)
    {
        if (btu <= 0)
            throw new ArgumentException("BTU must be greater than 0");

        BTU = btu;
        FanSpeed = fanSpeed;
        Mode = mode;
    }

    public void CoolRoom()
    {
        if (Mode == "Cool")
            Console.WriteLine("Cooling the room...");
        else
            Console.WriteLine("AirConditioner is not in Cool mode");
    }

    public void HeatRoom()
    {
        if (Mode == "Heat")
            Console.WriteLine("Heating the room...");
        else
            Console.WriteLine("AirConditioner is not in Heat mode");
    }

    public void ChangeFanSpeed(int speed)
    {
        if (speed >= 1 && speed <= 5)
        {
            FanSpeed = speed;
            Console.WriteLine($"Fan speed changed to {FanSpeed}");
        }
        else
        {
            Console.WriteLine("Invalid speed");
        }
    }

    ~AirConditioner()
    {
        Console.WriteLine("AirConditioner destroyed");
    }
}

#endregion

#region Q5
class Person
{
    public string Name { get; set; }
    public int Age { get; set; }

    public Person(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty");
        if (age < 0) 
            throw new ArgumentException("Age must be >= 0");

        Name = name;
        Age = age;
    }

    public virtual void ShowDetails()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }

    ~Person()
    {
        Console.WriteLine($"Person [{Name}] destroyed");
    }
}

class Student : Person
{
    public string StudentID { get; set; }
    public string Major { get; set; }

    public Student(string name, int age, string studentID, string major)
        : base(name, age) 
    {
        if (string.IsNullOrWhiteSpace(studentID))
            throw new ArgumentException("StudentID cannot be empty");
        if (string.IsNullOrWhiteSpace(major))
            throw new ArgumentException("Major cannot be empty");

        StudentID = studentID;
        Major = major;
    }

    public void Study()
    {
        Console.WriteLine($"Student {Name} is studying {Major}");
    }

    public override void ShowDetails()
    {
        base.ShowDetails(); 
        Console.WriteLine($"StudentID: {StudentID}, Major: {Major}");
    }

    ~Student()
    {
        Console.WriteLine($"Student [{Name}] destroyed");
    }
}

class GraduateStudent : Student
{
    public string ThesisTitle { get; set; }
    public string AdvisorName { get; set; }

    public GraduateStudent(string name, int age, string studentID, string major, string thesisTitle, string advisorName)
        : base(name, age, studentID, major) 
    {
        if (string.IsNullOrWhiteSpace(thesisTitle))
            throw new ArgumentException("ThesisTitle cannot be empty");
        if (string.IsNullOrWhiteSpace(advisorName))
            throw new ArgumentException("AdvisorName cannot be empty");

        ThesisTitle = thesisTitle;
        AdvisorName = advisorName;
    }

    public void DefendThesis()
    {
        Console.WriteLine($"Graduate student {Name} defends thesis '{ThesisTitle}', supervised by {AdvisorName}");
    }

    public override void ShowDetails()
    {
        base.ShowDetails(); 
        Console.WriteLine($"ThesisTitle: {ThesisTitle}, AdvisorName: {AdvisorName}");
    }

    ~GraduateStudent()
    {
        Console.WriteLine($"GraduateStudent [{Name}] destroyed");
    }
}




#endregion
#region Q7
/*
 * ------------------------------------------------------------
-- 🧩 1) Add Penalty column with default value 0
------------------------------------------------------------
ALTER TABLE Borrowing
ADD Penalty DECIMAL(6,2) NOT NULL CONSTRAINT DF_Borrowing_Penalty DEFAULT (0.00);


------------------------------------------------------------
-- 🧩 2) Insert additional sample data
------------------------------------------------------------
INSERT INTO Authors (AuthorName) VALUES
('Ali Hassan'),
('Mona Youssef'),
('Sara Ahmed');

INSERT INTO Books (BookTitle, AuthorId, Year) VALUES
('مفاهيم البرمجة', 1, 2010),
('دليل المبرمج', 2, 2015),
('خوارزميات مبسطة', 1, 2008),
('تصميم قواعد البيانات', 3, 2012);

INSERT INTO Members (MemberName, Email, JoinDate) VALUES
('Omar Ali', 'omar@example.com', '2023-01-15'),
('Fatma Saad', 'fatma@example.com', '2022-06-10'),
('Hatem Noor', 'hatem@example.com', '2024-03-05'),
('Lina Karim', 'lina.k@example.com', '2020-11-20');

INSERT INTO Borrowing (MemberId, BookId, BorrowDate, ReturnDate)
VALUES
(1, 1, '2024-09-01', '2024-09-20'),  
(2, 2, '2025-09-20', NULL),          
(4, 3, '2023-07-10', '2023-07-18'),  
(1, 3, '2022-08-01', '2022-08-25'),  
(2, 4, '2025-10-01', NULL);


------------------------------------------------------------
-- 🧩 3) Update Penalty = 50 for returns more than 10 days late
------------------------------------------------------------
UPDATE Borrowing
SET Penalty = 50.00
WHERE ReturnDate IS NOT NULL
  AND DATEDIFF(day, BorrowDate, ReturnDate) > 10;


------------------------------------------------------------
-- 🧩 4) Delete borrowings older than 1 year
------------------------------------------------------------
DELETE FROM Borrowing
WHERE BorrowDate < DATEADD(year, -1, GETDATE());


------------------------------------------------------------
-- 🧩 5) Show each BookTitle with AuthorName and borrow count
------------------------------------------------------------
SELECT 
  b.BookTitle,
  a.AuthorName,
  COUNT(br.BorrowId) AS TimesBorrowed
FROM Books b
LEFT JOIN Authors a ON b.AuthorId = a.AuthorId
LEFT JOIN Borrowing br ON b.BookId = br.BookId
GROUP BY b.BookTitle, a.AuthorName
ORDER BY TimesBorrowed DESC;


------------------------------------------------------------
-- 🧩 6) Members who never borrowed any book
------------------------------------------------------------
SELECT m.MemberId, m.MemberName, m.Email, m.JoinDate
FROM Members m
LEFT JOIN Borrowing br ON m.MemberId = br.MemberId
WHERE br.BorrowId IS NULL;


------------------------------------------------------------
-- 🧩 7) Latest borrowed book (by BorrowDate)
------------------------------------------------------------
SELECT TOP (1)
  m.MemberName,
  b.BookTitle,
  br.BorrowDate,
  br.ReturnDate
FROM Borrowing br
JOIN Members m ON br.MemberId = m.MemberId
JOIN Books b ON br.BookId = b.BookId
ORDER BY br.BorrowDate DESC;


------------------------------------------------------------
-- 🧩 8) Authors with average publication year
------------------------------------------------------------
SELECT 
  a.AuthorId,
  a.AuthorName,
  CAST(AVG(CAST(b.Year AS FLOAT)) AS DECIMAL(8,2)) AS AvgPublicationYear
FROM Authors a
LEFT JOIN Books b ON a.AuthorId = b.AuthorId
GROUP BY a.AuthorId, a.AuthorName;


------------------------------------------------------------
-- 🧩 9) Members who borrowed at least one book by 'Ali Hassan'
------------------------------------------------------------
SELECT m.MemberId, m.MemberName, m.Email
FROM Members m
WHERE EXISTS (
    SELECT 1
    FROM Borrowing br
    JOIN Books b ON br.BookId = b.BookId
    JOIN Authors a ON b.AuthorId = a.AuthorId
    WHERE br.MemberId = m.MemberId
      AND a.AuthorName = 'Ali Hassan'
);


------------------------------------------------------------
-- 🧩 10) Table-valued function: fnBooksByAuthor(@AuthorId)
------------------------------------------------------------
CREATE FUNCTION dbo.fnBooksByAuthor(@AuthorId INT)
RETURNS TABLE
AS
RETURN
(
    SELECT BookId, BookTitle, AuthorId, Year
    FROM Books
    WHERE AuthorId = @AuthorId
);
-- Test:
-- SELECT * FROM dbo.fnBooksByAuthor(1);


------------------------------------------------------------
-- 🧩 11) Stored Procedure: spExtendReturnDate
------------------------------------------------------------
CREATE PROCEDURE dbo.spExtendReturnDate
    @BorrowId INT,
    @ExtraDays INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Borrowing WHERE BorrowId = @BorrowId AND ReturnDate IS NOT NULL)
    BEGIN
        UPDATE Borrowing
        SET ReturnDate = DATEADD(day, @ExtraDays, ReturnDate)
        WHERE BorrowId = @BorrowId;
    END
    ELSE
    BEGIN
        PRINT 'Cannot extend. ReturnDate is NULL or BorrowId not found.';
    END
END;
-- Test:
-- EXEC dbo.spExtendReturnDate 1, 5;


------------------------------------------------------------
-- 🧩 12) Unique index on Members.Email
------------------------------------------------------------
CREATE UNIQUE INDEX IX_Members_Email
ON Members(Email);


------------------------------------------------------------
-- 🧩 13) Trigger to prevent inserting member without email
------------------------------------------------------------
CREATE TRIGGER trg_PreventNullEmail
ON Members
FOR INSERT
AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted WHERE Email IS NULL OR Email = '')
    BEGIN
        RAISERROR('Cannot insert member without email.', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;


------------------------------------------------------------
-- 🧩 14) Transaction: Insert Author + Book (Commit/Rollback)
------------------------------------------------------------
BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @NewAuthorId INT;

    INSERT INTO Authors (AuthorName) VALUES ('New Author');
    SET @NewAuthorId = SCOPE_IDENTITY();

    INSERT INTO Books (BookTitle, AuthorId, Year)
    VALUES ('New Book Title', @NewAuthorId, 2025);

    COMMIT TRANSACTION;
    PRINT 'Transaction committed successfully.';
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION;
    PRINT 'Transaction rolled back.';
END CATCH;


------------------------------------------------------------
-- 🧩 15) Borrowings with Status column using CASE
------------------------------------------------------------
SELECT 
  br.BorrowId,
  m.MemberName,
  b.BookTitle,
  br.BorrowDate,
  br.ReturnDate,
  CASE 
      WHEN br.ReturnDate IS NULL THEN 'Active'
      ELSE 'Returned'
  END AS Status
FROM Borrowing br
JOIN Members m ON br.MemberId = m.MemberId
JOIN Books b ON br.BookId = b.BookId;


------------------------------------------------------------
-- 🧩 16) Top 3 oldest books (by Year)
------------------------------------------------------------
SELECT TOP 3 *
FROM Books
ORDER BY Year ASC;


------------------------------------------------------------
-- 🧩 17) View: vwActiveBorrowings (shows active borrowings)
------------------------------------------------------------
CREATE VIEW vwActiveBorrowings
AS
SELECT 
  m.MemberName,
  b.BookTitle,
  br.BorrowDate,
  DATEDIFF(day, br.BorrowDate, GETDATE()) AS DaysSinceBorrowed
FROM Borrowing br
JOIN Members m ON br.MemberId = m.MemberId
JOIN Books b ON br.BookId = b.BookId
WHERE br.ReturnDate IS NULL;
-- Test:
-- SELECT * FROM vwActiveBorrowings;


------------------------------------------------------------
-- 🧩 18) TOP 2 members who borrowed the most books
------------------------------------------------------------
SELECT TOP 2
  m.MemberName,
  COUNT(br.BorrowId) AS TotalBorrowed
FROM Members m
JOIN Borrowing br ON m.MemberId = br.MemberId
GROUP BY m.MemberName
ORDER BY TotalBorrowed DESC;


------------------------------------------------------------
-- 🧩 19) Books borrowed by members who joined before avg JoinDate
------------------------------------------------------------
SELECT DISTINCT b.BookTitle, m.MemberName, m.JoinDate
FROM Borrowing br
JOIN Members m ON br.MemberId = m.MemberId
JOIN Books b ON br.BookId = b.BookId
WHERE m.JoinDate < (SELECT AVG(CAST(JoinDate AS FLOAT)) FROM Members);


------------------------------------------------------------
-- 🧩 20) Authors with number of books (ordered descending)
------------------------------------------------------------
SELECT 
  a.AuthorName,
  COUNT(b.BookId) AS BookCount
FROM Authors a
LEFT JOIN Books b ON a.AuthorId = b.AuthorId
GROUP BY a.AuthorName
ORDER BY BookCount DESC;
*/
#endregion

