# Event Management System

A comprehensive ASP.NET Core web application for managing events, attendee registrations, and ticket sales.

## 🚀 Features

- **Event Management**: Create, edit, and manage events with detailed information
- **User Authentication**: Role-based access control (Admin, Organizer, Attendee)
- **Ticket Management**: Multiple ticket types with pricing and availability
- **Attendee Registration**: Easy registration system for event attendees
- **Payment Processing**: Track payment status and amounts
- **Responsive UI**: Modern, user-friendly interface

## 🛠️ Technology Stack

- **Backend**: ASP.NET Core 9.0
- **Database**: SQL Server with Entity Framework Core
- **Authentication**: ASP.NET Core Identity
- **Frontend**: Razor Views with Bootstrap
- **ORM**: Entity Framework Core 9.0

## 📋 Prerequisites

- .NET 9.0 SDK
- SQL Server (LocalDB or SQL Server Express)
- Visual Studio 2022 or VS Code

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone https://github.com/yourusername/EventManagementSystem.git
cd EventManagementSystem
```

### 2. Database Setup
The application uses SQL Server LocalDB by default. Ensure you have LocalDB installed or update the connection string in `appsettings.json`.

### 3. Run Database Migrations
```bash
dotnet ef database update
```

### 4. Run the Application
```bash
dotnet run
```

The application will be available at:
- **HTTP**: http://localhost:5093
- **HTTPS**: https://localhost:7035

## 👤 Default Users

The system comes with a pre-configured admin user:
- **Email**: admin@example.com
- **Password**: Password123!
- **Role**: Admin

## 🏗️ Project Structure

```
EventManagementSystem/
├── Controllers/          # MVC Controllers
├── Models/              # Entity Models
├── Views/               # Razor Views
├── Areas/               # Feature Areas
├── Migrations/          # Database Migrations
├── wwwroot/             # Static Files
└── Program.cs           # Application Entry Point
```

## 🔐 Authentication & Authorization

The system supports three user roles:
- **Admin**: Full system access
- **Organizer**: Event management capabilities
- **Attendee**: Registration and ticket purchase

## 📊 Database Schema

The application includes the following main entities:
- **Events**: Event information and details
- **Tickets**: Ticket types and pricing
- **Users**: User accounts and roles
- **Registrations**: Attendee registrations
- **Payments**: Payment tracking

## 🚀 Deployment

### Local Development
```bash
dotnet run --environment Development
```

### Production
```bash
dotnet publish -c Release
dotnet run --environment Production
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🆘 Support

If you encounter any issues or have questions, please:
1. Check the existing issues
2. Create a new issue with detailed information
3. Contact the development team

## 🔄 Version History

- **v1.0.0**: Initial release with core event management features
- Basic CRUD operations for events, tickets, and users
- Authentication and authorization system
- Attendee registration workflow

---

**Built with ❤️ using ASP.NET Core**
