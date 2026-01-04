# QuickServe

QuickServe is an appointment scheduling system. The backend is an ASP.NET Core 8 Web API with Entity Framework Core and SQLite. The frontend is a Vite React app that consumes the API with Axios and React Router.

## What the system does
The API stores businesses, services, and appointments. Each service belongs to a business and has a duration. An appointment captures a customer, the service name, the scheduled time, and a status (Booked, InProgress, Completed). The frontend lets you create services, book appointments, see today’s schedule, and see all appointments.

## Technology
Backend: ASP.NET Core 8, Entity Framework Core, SQLite, Swagger.
Frontend: React, Vite, Axios, React Router, CSS.

## Project layout
backend/QuickServe.Api contains the Web API and EF Core migrations.
frontend contains the Vite React client.

## How it is created
The backend uses code-first EF Core with a SQLite database. On startup it applies migrations and seeds one Business named QuickServe. Services and appointments are exposed through REST controllers with DTO validation and async handlers. The frontend is scaffolded with Vite React, uses Axios for API calls, and has simple pages for dashboard, all appointments, creating services, and booking appointments.

## Prerequisites
Install .NET 8 SDK.
Install Node.js 20 or newer and npm.
SQLite is bundled with the .NET provider; no separate install is required.

## Run the backend
1. Open a terminal and run:
   cd backend/QuickServe.Api
   dotnet restore
   dotnet ef database update
   dotnet run
2. API listens on http://localhost:5000
3. Swagger UI is available at http://localhost:5000/swagger

## Run the frontend
1. Open another terminal and run:
   cd frontend
   npm install
   copy env.example .env   (adjust VITE_API_BASE_URL if needed)
   npm run dev
2. App runs on http://localhost:5173

## UI previews
Today’s Appointments
![Today’s Appointments](frontend/public/screens/TodayAppointment.png)

All Appointments
![All Appointments](frontend/public/screens/AllAppointment.png)

Create Service
![Create Service](frontend/public/screens/CreateService.png)

Book Appointment
![Book Appointment](frontend/public/screens/BookAppointment.png)

## API overview
Base URL: http://localhost:5000/api
Services: GET /services, GET /services/{id}, POST /services, PUT /services/{id}, DELETE /services/{id}
Appointments: GET /appointments, GET /appointments/today, GET /appointments/{id}, POST /appointments, PUT /appointments/{id}, DELETE /appointments/{id}

## Data notes
One Business named QuickServe is seeded automatically; its Id is usually 1. Use that Id when creating services.
ServiceName in appointments must match an existing service name.

## CORS
The API allows the dev frontend origin http://localhost:5173 by default. Program.cs can be updated to run frontend elsewhere.
