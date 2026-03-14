# Hospital Patient Tracking System

## Overview

This project is a hospital patient tracking and monitoring system developed using **C# (.NET)** and **Microsoft SQL Server**.
The application simulates the workflow of a hospital admission process and allows healthcare professionals to monitor a patient's medical journey from the moment of emergency intake until hospitalization and daily monitoring.

The system was developed as a university project and focuses on improving communication between emergency services, private doctors, and hospital staff.

---

## System Architecture

The application consists of **two different client applications**:

### 1. Emergency / Private Doctor Client

This client is used by:

* Ambulance personnel
* Private physicians

Through this interface the user can:

* Enter the patient's **AMKA (Greek social security number)**
* Provide a **brief description of the patient's condition**
* Estimate the **severity of the incident (triage level)**

Once the data is submitted, the hospital is notified about the incoming patient.

---

### 2. Hospital Client

The hospital client provides access to the patient's **full medical record** and is available only to hospital doctors.

The system includes:

* Patient personal information
* Detailed **medical history**
* Previous hospitalizations
* Medical examinations and test results
* Previous medical diagnoses
* Possible outstanding financial obligations

---

## Patient Monitoring

After the patient is admitted to the hospital, doctors can monitor the patient through a **daily monitoring card** where they can:

* Update the patient's condition
* Record medical observations
* Track the progress of treatment

---

## Technologies Used

* **C# (.NET)**
* **Microsoft SQL Server**
* **Windows Forms / Desktop Application**
* **SQL Database Design**

---

## Purpose of the Project

The goal of this system is to demonstrate how digital systems can improve:

* Communication between emergency services and hospitals
* Access to patient medical history
* Patient monitoring during hospitalization
* Organization of hospital medical data

---

## Database Setup

1. Open Microsoft SQL Server Management Studio
2. Create a new database
3. Run the SQL script located in:

/database/hospital_database.sql

This will automatically create all tables and insert sample data required for the application.

---

## Author

University Project

Developed by: *Χρήστος Συνοδινός*
