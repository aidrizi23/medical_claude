# Clinic API Backend

.NET 8 Web API backend for the Clinic Booking System.

## Features

- JWT authentication
- PostgreSQL database with Entity Framework Core
- Email notifications with MailKit
- Swagger API documentation
- CORS enabled for frontend integration
- Comprehensive booking system with conflict detection

## Quick Start

1. Install .NET 8 SDK
2. Update `appsettings.json` with your database and email credentials
3. Run `dotnet restore`
4. Run `dotnet run`
5. Navigate to `http://localhost:5000` for Swagger UI

## Project Structure

- **Controllers/** - API endpoints
- **Models/** - Database entities
- **DTOs/** - Data transfer objects
- **Services/** - Business logic layer
- **Data/** - EF Core DbContext
- **Middleware/** - Custom middleware (if any)

## Database Models

- **User** - Patients, doctors, and admins
- **Doctor** - Doctor profiles
- **Service** - Medical services offered
- **DoctorService** - Many-to-many relationship
- **DoctorSchedule** - Doctor availability
- **Appointment** - Booking records

## API Endpoints

See main README.md for detailed API documentation.

## Environment Variables

Configure these in `appsettings.json`:

- ConnectionStrings:DefaultConnection
- JwtSettings:SecretKey
- EmailSettings:*
