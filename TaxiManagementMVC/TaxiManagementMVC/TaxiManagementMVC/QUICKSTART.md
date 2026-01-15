# Taxi Management System - Quick Start Guide

## ?? Getting Started

### 1. Prerequisites Check
- ? .NET 8.0 SDK installed
- ? SQL Server running (LocalDB or full instance)
- ? Visual Studio 2022 or VS Code

### 2. Project Setup

#### Start the API Backend (Port 7104)
```bash
cd D:\Resume\Taxi-Booking-Management-System\TaxiManagementAPI
dotnet run --project TaxiManagementAPI\TaxiManagementAPI.csproj
```

#### Start the MVC Frontend (Port 5000/5001)
```bash
cd D:\Resume\Taxi-Booking-Management-System\TaxiManagementMVC\TaxiManagementMVC
dotnet run
```

### 3. Default Login Credentials

The system should be configured with default test users:

**Admin User:**
- Username: `admin`
- Password: `admin123`
- Role: Administrator

**Customer User:**
- Username: `customer1`
- Password: `customer123`
- Role: Customer

**Driver User:**
- Username: `driver1`
- Password: `driver123`
- Role: Driver

### 4. Access URLs

- **MVC Frontend**: `https://localhost:5001`
- **API Backend**: `https://localhost:7104`
- **API Documentation**: `https://localhost:7104/swagger`

### 5. First Login Flow

1. Open browser to `https://localhost:5001`
2. You'll be redirected to the login page
3. Enter admin credentials
4. Navigate to Dashboard to explore features

### 6. Key Features to Test

#### Admin Dashboard
- View system statistics
- Manage users and roles
- Monitor rides and payments

#### Customer Features
- Book new rides
- View ride history
- Manage profile and wallet

#### Driver Features
- View assigned rides
- Update availability status
- Track earnings

### 7. Development Workflow

#### Making Changes to MVC
1. Edit files in `TaxiManagementMVC/`
2. The app will hot-reload automatically
3. Check console for any compilation errors

#### Making Changes to API
1. Edit files in `TaxiManagementAPI/`
2. Restart the API service
3. Test endpoints via Swagger UI

### 8. Common Issues & Solutions

#### API Connection Issues
- **Problem**: MVC can't connect to API
- **Solution**: Ensure API is running on port 7104
- **Check**: `appsettings.json` has correct `ApiBaseUrl`

#### Login Failures
- **Problem**: Invalid credentials error
- **Solution**: Verify API is running and database is accessible
- **Check**: API logs for detailed error messages

#### Session Issues
- **Problem**: User gets logged out immediately
- **Solution**: Check session configuration in `Program.cs`
- **Check**: Browser cookies are enabled

### 9. Database Setup (If needed)

If you need to recreate the database:

```bash
cd TaxiManagementAPI
dotnet ef database drop --force
dotnet ef database update
```

### 10. Troubleshooting Commands

#### Check if ports are in use:
```bash
netstat -ano | findstr :7104  # API port
netstat -ano | findstr :5001  # MVC port
```

#### View application logs:
- API logs: Check console output where API is running
- MVC logs: Check console output where MVC is running

#### Reset development certificates:
```bash
dotnet dev-certs https --clean
dotnet dev-certs https --trust
```

## ?? Next Steps

1. **Explore the Dashboard**: Login and navigate through different role dashboards
2. **Test API Endpoints**: Use Swagger UI to test API functionality
3. **Check the Database**: Verify data is being created/updated
4. **Customize**: Start modifying the system according to your needs

## ?? Need Help?

- Check the full documentation in `README.md`
- Review the API documentation at `/swagger`
- Check application logs for detailed error information

---

**Happy Coding! ??**