# Clinic Booking System | Sistemi i Rezervimeve për Klinikë

A comprehensive clinic management and booking system built with Next.js 15 and .NET 8 Web API.

## 🌟 Features

### For Patients
- ✅ Multi-language support (Albanian, English, Italian)
- ✅ User registration and authentication
- ✅ Browse doctors and their specializations
- ✅ View available services with pricing
- ✅ Book appointments online with real-time slot availability
- ✅ View and manage appointments
- ✅ Email notifications for appointment confirmations
- ✅ Fully responsive mobile design

### For Administrators
- ✅ Manage doctors and their schedules
- ✅ Manage services and pricing
- ✅ View all appointments
- ✅ Update appointment statuses
- ✅ JWT-based secure authentication

## 🏗️ Tech Stack

### Frontend
- **Next.js 15** - React framework with App Router
- **TypeScript** - Type safety
- **Tailwind CSS** - Styling
- **shadcn/ui** - UI components
- **next-intl** - Internationalization
- **Axios** - HTTP client
- **date-fns** - Date manipulation

### Backend
- **.NET 8** - Web API framework
- **Entity Framework Core** - ORM
- **PostgreSQL** - Database
- **JWT** - Authentication
- **BCrypt** - Password hashing
- **MailKit** - Email notifications

## 📁 Project Structure

```
medical_claude/
├── frontend/                 # Next.js frontend application
│   ├── app/
│   │   └── [locale]/        # Internationalized routes
│   │       ├── page.tsx     # Home page
│   │       ├── login/       # Login page
│   │       ├── register/    # Registration page
│   │       ├── doctors/     # Doctors listing
│   │       ├── services/    # Services listing
│   │       ├── booking/     # Booking form
│   │       └── appointments/# User appointments
│   ├── components/
│   │   ├── ui/             # shadcn/ui components
│   │   └── layout/         # Layout components
│   ├── contexts/           # React contexts (Auth)
│   ├── lib/                # Utilities and API client
│   ├── types/              # TypeScript types
│   ├── messages/           # i18n translations
│   └── i18n/              # i18n configuration
│
└── backend/                 # .NET Web API backend
    └── ClinicAPI/
        ├── Controllers/     # API endpoints
        ├── Models/         # Database models
        ├── DTOs/           # Data transfer objects
        ├── Services/       # Business logic
        ├── Data/           # EF Core DbContext
        └── Program.cs      # Application entry point
```

## 🚀 Getting Started

### Prerequisites

- **Node.js** 18+ and npm
- **.NET SDK 8.0**
- **PostgreSQL** 14+

### Backend Setup

1. **Navigate to the backend directory:**
   ```bash
   cd backend/ClinicAPI
   ```

2. **Update database connection string in `appsettings.json`:**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Database=clinic_db;Username=postgres;Password=your_password"
     }
   }
   ```

3. **Configure email settings in `appsettings.json`:**
   ```json
   {
     "EmailSettings": {
       "SmtpServer": "smtp.gmail.com",
       "SmtpPort": 587,
       "SenderEmail": "your-email@gmail.com",
       "SenderName": "Klinika",
       "Username": "your-email@gmail.com",
       "Password": "your-app-password"
     }
   }
   ```

4. **Update JWT secret key in `appsettings.json`:**
   ```json
   {
     "JwtSettings": {
       "SecretKey": "your-super-secret-key-min-32-characters"
     }
   }
   ```

5. **Run the application:**
   ```bash
   dotnet restore
   dotnet run
   ```

   The API will be available at `https://localhost:5001` (or `http://localhost:5000`)
   Swagger documentation will be available at the root URL.

### Frontend Setup

1. **Navigate to the frontend directory:**
   ```bash
   cd frontend
   ```

2. **Install dependencies:**
   ```bash
   npm install
   ```

3. **Create a `.env.local` file:**
   ```env
   NEXT_PUBLIC_API_URL=http://localhost:5000/api
   ```

4. **Run the development server:**
   ```bash
   npm run dev
   ```

   The application will be available at `http://localhost:3000`

### Database Setup

The database will be automatically created when you first run the backend application using `EnsureCreated()`.

**Default Admin Credentials:**
- Email: `admin@clinic.com`
- Password: `Admin123!`

For production, you should use migrations:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 📚 API Documentation

### Authentication Endpoints

```
POST /api/auth/register
POST /api/auth/login
```

### Doctor Endpoints

```
GET  /api/doctors              # Get all doctors
GET  /api/doctors/{id}         # Get doctor by ID
POST /api/doctors              # Create doctor (Admin only)
POST /api/doctors/{id}/schedules  # Create doctor schedule
```

### Service Endpoints

```
GET  /api/services             # Get all services
GET  /api/services/{id}        # Get service by ID
POST /api/services             # Create service (Admin only)
PUT  /api/services/{id}        # Update service (Admin only)
DELETE /api/services/{id}      # Delete service (Admin only)
```

### Appointment Endpoints

```
GET  /api/appointments/my-appointments       # Get user's appointments
GET  /api/appointments/available-slots       # Get available time slots
GET  /api/appointments                       # Get all appointments (Admin/Doctor)
POST /api/appointments                       # Create appointment
PATCH /api/appointments/{id}/status          # Update appointment status
```

## 🌐 Deployment

### Frontend Deployment (Vercel)

1. Push your code to GitHub
2. Import project on Vercel
3. Set environment variables:
   ```
   NEXT_PUBLIC_API_URL=https://your-api-url.com/api
   ```
4. Deploy

### Backend Deployment

#### Option 1: Azure App Service

1. Create an Azure App Service
2. Create an Azure Database for PostgreSQL
3. Configure connection string in App Service Configuration
4. Deploy using Visual Studio or Azure CLI:
   ```bash
   az webapp up --name your-app-name --resource-group your-rg
   ```

#### Option 2: Docker

1. Create a `Dockerfile` in backend/ClinicAPI:
   ```dockerfile
   FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
   WORKDIR /app
   EXPOSE 80

   FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
   WORKDIR /src
   COPY ["ClinicAPI.csproj", "./"]
   RUN dotnet restore
   COPY . .
   RUN dotnet build -c Release -o /app/build

   FROM build AS publish
   RUN dotnet publish -c Release -o /app/publish

   FROM base AS final
   WORKDIR /app
   COPY --from=publish /app/publish .
   ENTRYPOINT ["dotnet", "ClinicAPI.dll"]
   ```

2. Build and run:
   ```bash
   docker build -t clinic-api .
   docker run -p 5000:80 clinic-api
   ```

### Database Deployment

For production, use a managed PostgreSQL service:
- **Azure Database for PostgreSQL**
- **AWS RDS PostgreSQL**
- **Google Cloud SQL**
- **DigitalOcean Managed Database**

## 🔐 Security Considerations

1. **Change default admin password** immediately in production
2. **Use strong JWT secret keys** (minimum 32 characters)
3. **Enable HTTPS** in production
4. **Configure CORS** properly for production domains
5. **Use environment variables** for sensitive data
6. **Enable rate limiting** on API endpoints
7. **Implement proper input validation**
8. **Use parameterized queries** (EF Core does this by default)

## 🎨 Customization

### Adding New Languages

1. Add locale to `frontend/i18n/routing.ts`:
   ```typescript
   locales: ['sq', 'en', 'it', 'de']  // Added German
   ```

2. Create translation file `frontend/messages/de.json`

3. Update middleware matcher in `frontend/middleware.ts`

### Changing Theme Colors

Update CSS variables in `frontend/app/globals.css`:
```css
:root {
  --primary: 220 90% 56%;  /* Change primary color */
  /* ... other variables */
}
```

## 📱 Mobile Optimization

The application is fully responsive and optimized for:
- Mobile phones (320px+)
- Tablets (768px+)
- Desktops (1024px+)

## 🐛 Troubleshooting

### Backend Issues

**Database connection failed:**
- Verify PostgreSQL is running
- Check connection string in appsettings.json
- Ensure database user has proper permissions

**Email not sending:**
- Verify SMTP credentials
- For Gmail, use App Password (not regular password)
- Check firewall settings for port 587

### Frontend Issues

**API calls failing:**
- Verify NEXT_PUBLIC_API_URL in .env.local
- Check CORS configuration in backend
- Ensure backend is running

**Build errors:**
- Clear .next folder: `rm -rf .next`
- Clear node_modules: `rm -rf node_modules && npm install`
- Check for TypeScript errors: `npm run build`

## 📞 Support

For issues and questions:
- Create an issue in the repository
- Contact: info@clinic.com

## 📄 License

This project is proprietary and confidential.

## 🙏 Acknowledgments

- Next.js team for the amazing framework
- shadcn for the beautiful UI components
- Microsoft for .NET and EF Core
- PostgreSQL team

---

Built with ❤️ for modern healthcare management
