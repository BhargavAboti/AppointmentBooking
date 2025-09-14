# Appointment Management System (Mini Version)

## Objective
This project is a mini appointment booking system designed for a healthcare clinic. It focuses on providing a backend using **.NET Core (C#)** to manage appointments and a simple frontend using **Angular** to interact with the system.

## Features
### Backend (.NET Core Web API):
1. **API Endpoints**:
   - `GET /appointments` – Get all appointments.
   - `POST /appointments` – Book a new appointment.
   - `PUT /appointments/{id}` – Update an existing appointment.
   - `DELETE /appointments/{id}` – Cancel an appointment.
   
2. **Appointment Model**:
   ```csharp
   public class Appointment {
       public int Id { get; set; }
       public string PatientName { get; set; }
       public DateTime StartTime { get; set; }
       public DateTime EndTime { get; set; }
       public string DoctorName { get; set; }
   }
   

3. Database: Data is stored in an in-memory database or SQLite for simplicity (SQL Server is not required).

4. Basic Validation:

No overlapping appointments per doctor.

Required fields like PatientName, StartTime, EndTime, and DoctorName.

Frontend (Angular):

Features:

Form to book an appointment.

List view displaying all appointments.

Option to cancel or update existing appointments.

Styling: The frontend uses either Bootstrap or Material Design for basic styling (styling is not the focus).

Prerequisites

Before getting started, make sure you have the following installed on your machine:

.NET 6.0 (or later) for the backend

Node.js (version 14 or higher) and npm for the Angular frontend

Angular CLI (use npm install -g @angular/cli to install it globally)

Project Structure
Appointment-Management-System/
│
├── backend/                  # .NET Core Web API
│   ├── Controllers/          # API controllers
│   ├── Models/               # Data models (e.g., Appointment)
│   ├── Service/              # DB and business operation
│   ├── Program.cs            # Entry point for backend
│   └── appsettings.json      # Configuration (e.g., database setup)
│
├── frontend/                 # Angular frontend
│   ├── src/
│   │   ├── app/
│   │   │   ├── components/
│   │   │   │   ├── appointment-list/   # Display appointments
│   │   │   │   ├── appointment-form/   # Book new appointments
│   │   │   ├── services/
│   │   │   │   └── appointment.service.ts   # Service to interact with backend API
│   │   ├── assets/              # Images, CSS, etc.
│   ├── package.json           # Angular dependencies
│   └── angular.json           # Angular project config
│
├── README.md                 # Project documentation
└── .gitignore  
