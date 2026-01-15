# Taxi Management System - Complete Documentation

## System Overview

The Taxi Management System is a comprehensive web-based application built with ASP.NET Core MVC frontend and Web API backend. It manages taxi bookings, driver management, customer interactions, and administrative tasks.

## Architecture

```
???????????????????????    HTTPS/JSON    ???????????????????????
?   MVC Frontend      ? ???????????????? ?   Web API Backend  ?
?   (Presentation)    ?                   ?   (Business Logic) ?
?   - Views           ?                   ?   - Controllers     ?
?   - Controllers     ?                   ?   - Services        ?
?   - Models          ?                   ?   - Authentication  ?
???????????????????????                   ???????????????????????
                                                     ?
                                                     ? Entity Framework
                                                     ?
                                          ???????????????????????
                                          ?   SQL Server DB    ?
                                          ?   - User Management ?
                                          ?   - Ride Management ?
                                          ?   - Payment System  ?
                                          ???????????????????????
```

## Database Schema

### Core Tables:

1. **UserDetail** - Central user management
   - Stores Admin, Customer, and Driver information
   - Fields: Id, RoleId, UserName, Password, FirstName, LastName, Email, PhoneNumber, etc.

2. **Role** - User roles and permissions
   - Admin, Customer, Driver roles

3. **Driver** - Driver-specific information
   - Links to UserDetail and Vehicle
   - Fields: DriverId, VehicleId, CurrentLocation, Availability, etc.

4. **Vehicle** - Vehicle management
   - Fields: Id, VehicleName, VehicleType, VehicleNumber, etc.

5. **Ride** - Ride booking and management
   - Fields: Id, UserId, DriverId, PickupLocation, DestinationLocation, Status, etc.

6. **Payment** - Payment processing
   - Fields: Id, RideId, Amount, PaymentMode, Status, etc.

7. **Location** - Geographic data
   - Fields: Id, Street, Area, City, State, etc.

8. **Rating** - Review system
   - Fields: Id, RideId, UserRating, DriverRating, etc.

## Project Structure

### MVC Frontend (TaxiManagementMVC)
```
TaxiManagementMVC/
??? Controllers/
?   ??? AccountController.cs      # Authentication & Login
?   ??? DashboardController.cs    # Main dashboard functionality
?   ??? HomeController.cs         # Landing pages
??? Models/
?   ??? LoginViewModel.cs         # Data transfer models
??? Views/
?   ??? Account/
?   ?   ??? Login.cshtml          # Login interface
?   ?   ??? AccessDenied.cshtml   # Access denied page
?   ??? Dashboard/
?   ?   ??? Index.cshtml          # Main dashboard
?   ?   ??? Profile.cshtml        # User profile
?   ?   ??? Rides.cshtml          # Rides management
?   ??? Shared/
?       ??? _Layout.cshtml        # Common layout
??? Program.cs                    # Application configuration
??? appsettings.json              # Configuration settings
```

### API Backend (TaxiManagementAPI)
```
TaxiManagementAPI/
??? TBS.API/                      # Data contracts & DTOs
?   ??? Authentication/
?   ?   ??? LoginDataContract.cs
?   ??? UserDetail/
?   ?   ??? UserDetailDataContract.cs
?   ??? Common/
?       ??? BaseDataContract.cs
??? TBS.Controller/               # API Controllers
?   ??? Authentication/
?   ?   ??? LoginController.cs
?   ??? UserDetail/
?       ??? AdminController.cs
?       ??? CustomerController.cs
?       ??? DriverController.cs
??? TBS.Logic/                    # Business logic
?   ??? Authentication/
?   ?   ??? ILoginService.cs
?   ?   ??? LoginService.cs
?   ??? UserDetail/
?       ??? [Various Services]
??? TBS.DAL/                      # Data access layer
    ??? Models/
    ?   ??? [Entity Models]
    ??? DbContext.cs
```

## Key Features

### 1. Authentication System
- **Login Controller**: Handles user authentication via API
- **Session Management**: Stores user tokens and role information
- **Role-based Access**: Different interfaces for Admin, Customer, and Driver

### 2. Dashboard System
- **Role-specific Dashboards**: Customized views based on user role
- **Statistics Display**: Shows ride counts, earnings, etc.
- **Quick Actions**: Fast access to common operations

### 3. Ride Management
- **Booking System**: Customers can book rides
- **Driver Assignment**: Automatic or manual driver assignment
- **Status Tracking**: Real-time ride status updates
- **Payment Integration**: Seamless payment processing

### 4. User Management
- **Profile Management**: Users can view/edit their profiles
- **Role Assignment**: Admin can manage user roles
- **Vehicle Assignment**: Link drivers with vehicles

## Configuration

### MVC Application Settings (appsettings.json)
```json
{
  "ConnectionStrings": {
    "ApiBaseUrl": "https://localhost:7104/"
  },
  "ApiConfiguration": {
    "Timeout": 30,
    "RetryAttempts": 3
  }
}
```

### API Integration
- **HttpClient Configuration**: Centralized API communication
- **Error Handling**: Comprehensive error management
- **Retry Logic**: Automatic retry for failed requests
- **Authentication Headers**: Automatic token management

## Security Implementation

### 1. Authentication Flow
1. User submits credentials via MVC login form
2. MVC controller sends request to API `/Login/Validate`
3. API validates credentials and returns JWT token
4. MVC stores token in session
5. Subsequent API calls include Bearer token

### 2. Session Management
- **Secure Sessions**: HttpOnly cookies
- **Timeout Management**: 30-minute session timeout
- **Token Storage**: Encrypted session storage

### 3. Authorization
- **Role-based Access**: Controllers check user roles
- **API Authorization**: Bearer token validation
- **Route Protection**: Authenticated routes only

## API Endpoints

### Authentication
- `POST /Login/Validate` - User login validation
- `GET /Login/RefreshToken` - Token refresh

### User Management
- `GET /Admin/GetAll` - Get all admin users
- `POST /Admin/Create` - Create admin user
- `PUT /Admin/Update` - Update admin user
- `DELETE /Admin/Delete` - Delete admin user

### Ride Management
- `GET /Ride/GetAll` - Get all rides
- `POST /Ride/Create` - Create new ride
- `PUT /Ride/Update` - Update ride status
- `GET /Ride/GetByUser` - Get rides by user

## Deployment Guide

### Prerequisites
- .NET 8.0 SDK
- SQL Server 2019 or later
- Visual Studio 2022 or VS Code
- IIS (for production deployment)

### Development Setup
1. **Clone Repository**
   ```bash
   git clone [repository-url]
   cd Taxi-Booking-Management-System
   ```

2. **Database Setup**
   ```bash
   cd TaxiManagementAPI
   dotnet ef database update
   ```

3. **API Configuration**
   - Update connection strings in `appsettings.json`
   - Configure API port (default: 7104)

4. **MVC Configuration**
   - Update API base URL in `appsettings.json`
   - Configure session settings

5. **Run Applications**
   ```bash
   # Terminal 1 - Run API
   cd TaxiManagementAPI
   dotnet run

   # Terminal 2 - Run MVC
   cd TaxiManagementMVC
   dotnet run
   ```

### Production Deployment
1. **API Deployment**
   - Publish to IIS or Azure App Service
   - Configure SSL certificates
   - Update connection strings for production

2. **MVC Deployment**
   - Publish to web server
   - Update API endpoints to production URLs
   - Configure load balancing if needed

## User Roles & Permissions

### Admin
- **Full System Access**: Manage all users, rides, and system settings
- **Reports & Analytics**: View system-wide statistics
- **User Management**: Create, update, delete users
- **Vehicle Management**: Manage vehicle fleet

### Customer
- **Ride Booking**: Book and manage rides
- **Payment Management**: Handle payments and wallet
- **Profile Management**: Update personal information
- **Ride History**: View past rides and ratings

### Driver
- **Ride Management**: Accept/reject ride requests
- **Status Management**: Online/offline status
- **Earnings Tracking**: View earnings and payment history
- **Vehicle Information**: Manage assigned vehicle details

## Testing Strategy

### Unit Tests
- Controller action tests
- Service layer tests
- Model validation tests

### Integration Tests
- API endpoint tests
- Database integration tests
- Authentication flow tests

### UI Tests
- Login functionality
- Dashboard navigation
- Ride booking process

## Monitoring & Logging

### Application Logging
- **Structured Logging**: Using Serilog
- **Log Levels**: Debug, Info, Warning, Error
- **Log Storage**: File system and database

### Performance Monitoring
- **Response Time Tracking**: API and MVC response times
- **Error Rate Monitoring**: Track application errors
- **User Activity**: Monitor user interactions

## Support & Maintenance

### Documentation
- API documentation available at `/swagger`
- User manuals for each role
- Developer documentation in `/docs`

### Maintenance Schedule
- **Weekly**: Performance reviews and log analysis
- **Monthly**: Security updates and patches
- **Quarterly**: Feature updates and enhancements

---

*This documentation covers the complete Taxi Management System implementation. For specific implementation details, refer to the individual component documentation.*