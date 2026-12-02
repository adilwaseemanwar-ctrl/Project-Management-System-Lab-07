CREATE DATABASE Hospital_Management_DB;
GO

USE Hospital_Management_DB;
GO

CREATE TABLE dbo.patients
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PatientName NVARCHAR(100) NOT NULL,
    Age INT NOT NULL,
    Gender NVARCHAR(20) NULL,
    Phone NVARCHAR(20) NULL,
    Disease NVARCHAR(100) NULL,
    Doctor NVARCHAR(100) NULL,
    AdmissionDate DATE NOT NULL,
    Status NVARCHAR(30) NULL
);
GO

-- Optional sample patient record
INSERT INTO dbo.patients
(PatientName, Age, Gender, Phone, Disease, Doctor, AdmissionDate, Status)
VALUES
('Ali Ahmed', 35, 'Male', '03001234567', 'Fever', 'Dr. Ahmed', CAST(GETDATE() AS DATE), 'Admitted');
GO
