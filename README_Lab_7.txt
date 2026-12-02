LAB 07 - HOSPITAL MANAGEMENT SYSTEM
ASP.NET Core Razor Pages + ADO.NET + SQL Server

This project is converted from the supplied Hospital Management System Lab 7.
It preserves the original project approach:
- ASP.NET Core Razor Pages
- ADO.NET using Microsoft.Data.SqlClient
- SQL Server LocalDB connection string
- Create, Read, Update and Delete (CRUD) operations

PATIENT MANAGEMENT FEATURES
1. View all patient records
2. Add a new patient
3. Edit/update patient information
4. Delete a patient record

PATIENT FIELDS
Id, PatientName, Age, Gender, Phone, Disease, Doctor, AdmissionDate, Status

DATABASE SETUP
1. Open SQL Server Management Studio.
2. Open Database/Hospital_Management_DB.sql.
3. Execute the script to create the database and patients table.
4. If required, change DefaultConnection in appsettings.json to match your SQL Server instance.

RUN PROJECT
1. Open Hospital_Management_System.csproj in Visual Studio.
2. Restore NuGet packages.
3. Run the project using F5 or Ctrl+F5.
4. Select Manage Patients on the home page, or browse to /Patients.

NOTE
The original Lab 7 sample uses direct SQL commands through ADO.NET. This converted
project keeps that same approach and adapts the Books CRUD screens to patient records.
