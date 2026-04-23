USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'ClinicDB')
    DROP DATABASE ClinicDB;
GO

CREATE DATABASE ClinicDB;
GO

USE ClinicDB;
GO

CREATE TABLE Patients (
    PatientID   INT PRIMARY KEY IDENTITY(1,1),
    FullName    NVARCHAR(100) NOT NULL,
    DateOfBirth DATE,
    Gender      NVARCHAR(10),
    Phone       NVARCHAR(20),
    Email       NVARCHAR(100),
    Address     NVARCHAR(200),
    BloodType   NVARCHAR(5),
    CreatedAt   DATETIME DEFAULT GETDATE()
);

CREATE TABLE Doctors (
    DoctorID    INT PRIMARY KEY IDENTITY(1,1),
    FullName    NVARCHAR(100) NOT NULL,
    Specialty   NVARCHAR(100),
    Phone       NVARCHAR(20),
    Email       NVARCHAR(100),
    IsAvailable BIT DEFAULT 1
);

CREATE TABLE Appointments (
    AppointmentID   INT PRIMARY KEY IDENTITY(1,1),
    PatientID       INT NOT NULL,
    DoctorID        INT NOT NULL,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL,
    Status          NVARCHAR(20) DEFAULT 'Scheduled',
    Notes           NVARCHAR(500),
    CreatedAt       DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (PatientID) REFERENCES Patients(PatientID),
    FOREIGN KEY (DoctorID)  REFERENCES Doctors(DoctorID)
);

CREATE TABLE MedicalRecords (
    RecordID      INT PRIMARY KEY IDENTITY(1,1),
    PatientID     INT NOT NULL,
    DoctorID      INT NOT NULL,
    AppointmentID INT,
    Diagnosis     NVARCHAR(500),
    Treatment     NVARCHAR(500),
    Prescription  NVARCHAR(500),
    VisitDate     DATE DEFAULT GETDATE(),
    Notes         NVARCHAR(1000),
    FOREIGN KEY (PatientID)     REFERENCES Patients(PatientID),
    FOREIGN KEY (DoctorID)      REFERENCES Doctors(DoctorID),
    FOREIGN KEY (AppointmentID) REFERENCES Appointments(AppointmentID)
);

CREATE TABLE Billing (
    BillID        INT PRIMARY KEY IDENTITY(1,1),
    PatientID     INT NOT NULL,
    AppointmentID INT,
    Amount        DECIMAL(10,2) NOT NULL,
    PaymentStatus NVARCHAR(20) DEFAULT 'Pending',
    PaymentDate   DATE,
    BillDate      DATE DEFAULT GETDATE(),
    Description   NVARCHAR(500),
    FOREIGN KEY (PatientID)     REFERENCES Patients(PatientID),
    FOREIGN KEY (AppointmentID) REFERENCES Appointments(AppointmentID)
);

-- Sample Doctors
INSERT INTO Doctors (FullName, Specialty, Phone, Email) VALUES
(N'Dr. Ahmed Hassan',  N'General Physician', '01012345678', 'ahmed@clinic.com'),
(N'Dr. Sara Mohamed',  N'Cardiology',        '01098765432', 'sara@clinic.com'),
(N'Dr. Khaled Ali',    N'Neurology',         '01122334455', 'khaled@clinic.com');

-- Sample Patients
INSERT INTO Patients (FullName, DateOfBirth, Gender, Phone, Email, Address, BloodType) VALUES
(N'Mohamed Ibrahim', '1990-05-15', 'Male',   '01011111111', 'mohamed@email.com', N'Cairo, Egypt',      'A+'),
(N'Fatma Ali',       '1985-08-22', 'Female', '01022222222', 'fatma@email.com',   N'Giza, Egypt',       'O+'),
(N'Omar Hassan',     '2000-03-10', 'Male',   '01033333333', 'omar@email.com',    N'Alexandria, Egypt', 'B+');

-- Sample Appointments
INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, AppointmentTime, Status, Notes) VALUES
(1, 1, CAST(GETDATE() AS DATE), '09:00', 'Scheduled',  N'Routine checkup'),
(2, 2, CAST(GETDATE() AS DATE), '10:30', 'Completed',  N'Heart checkup'),
(3, 3, DATEADD(DAY,1,CAST(GETDATE() AS DATE)), '11:00', 'Scheduled', N'Follow-up');

-- Sample Medical Records
INSERT INTO MedicalRecords (PatientID, DoctorID, AppointmentID, Diagnosis, Treatment, Prescription, Notes) VALUES
(2, 2, 2, N'Mild hypertension', N'Lifestyle changes and medication', N'Amlodipine 5mg daily', N'Patient advised to reduce salt intake');

-- Sample Billing
INSERT INTO Billing (PatientID, AppointmentID, Amount, PaymentStatus, Description) VALUES
(1, 1, 200.00, 'Pending', N'General consultation fee'),
(2, 2, 350.00, 'Paid',    N'Cardiology consultation');
