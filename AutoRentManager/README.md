# AutoRentManager

## About the Project

AutoRentManager is an ASP.NET Core MVC web application designed to manage car rentals. The application allows users to browse available vehicles, search and filter cars, submit rental reservations, manage payments, and leave reviews.

Administrators have access to a dedicated dashboard where they can manage cars, reservations, payments, and reviews.

The project was developed as part of the ASP.NET course at SoftUni.

## Features

### User Features
- Browse available cars and view detailed vehicle information.
- Search cars by brand and model.
- Filter cars by category.
- Sort cars by price, year, and brand.
- Navigate through car listings using pagination.
- Submit rental reservation requests.
- View reservation information.
- Make and manage payments.
- Leave reviews and ratings.

### Administrator Features
- Access a dedicated administration dashboard.
- Add, edit, view, and delete cars.
- View and manage customer reservations.
- Confirm or cancel reservations.
- Manage payments.
- Manage customer reviews.

### Validation and Security
- ASP.NET Core Identity authentication.
- Role-based authorization for administrative functionality.
- Server-side validation using Data Annotations and ModelState.
- Client-side form validation.
- Reservation date validation.
- Prevention of overlapping confirmed reservations for the same car.
- Custom error pages for HTTP 404 and 500 responses.

## Technologies Used

- C#
- ASP.NET Core MVC (.NET 10)
- Entity Framework Core
- Microsoft SQL Server
- ASP.NET Core Identity
- LINQ
- Razor Views
- HTML5
- CSS3
- JavaScript
- Bootstrap
- Dependency Injection
- Service Layer Architecture
- xUnit
- EF Core InMemory Database

## Project Architecture

The application follows the Model-View-Controller (MVC) pattern and uses a separate Service Layer to keep business logic independent from controllers.

Services are registered and injected through ASP.NET Core Dependency Injection. This separation improves code organization, maintainability, and testability.

Razor Views are organized into reusable layouts, partial views, and sections.

The solution is organized into four separate projects:

- **AutoRentManager** – ASP.NET Core MVC application, controllers, views, and application configuration.
- **AutoRentManager.Data** – Entity models, database context, enums, and EF Core migrations.
- **AutoRentManager.Services** – Business logic and service implementations.
- **AutoRentManager.Tests** – Unit tests for application services.

## Database Models

The application uses the following main entity models:

- **Car** – stores vehicle information, specifications, category, and rental price.
- **Customer** – stores customer information and contact details.
- **Reservation** – manages rental requests, dates, status, and total price.
- **Payment** – stores payment information associated with reservations.
- **Review** – stores customer ratings and feedback about vehicles.

Initial application data is configured using Entity Framework Core data seeding (`HasData`). Seed data includes sample cars with corresponding image paths. Database migrations apply the initial data when the database is created.

Entity relationships are configured using Entity Framework Core.

## Prerequisites

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio 2022 or newer
- Entity Framework Core tools

## Setup Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/IordanP1/AutoRentManager.git
   ```

2. Open `AutoRentManager.slnx` in Visual Studio.

3. Configure the SQL Server connection string using User Secrets or another local configuration method. Do not commit passwords or sensitive information to source control.

4. Restore NuGet packages:

   ```bash
   dotnet restore
   ```

5. Apply the database migrations:

   ```bash
   dotnet ef database update --project AutoRentManager.Data --startup-project AutoRentManager
   ```

6. Run the application:

   ```bash
   dotnet run --project AutoRentManager
   ```

Alternatively, select the `AutoRentManager` project as the startup project in Visual Studio and run the application.

Make sure SQL Server is running and the database connection string is configured correctly before applying migrations.

## Administrator Account

The application creates the `Admin` role during startup and assigns it to the configured administrator account if the account already exists.

The administrator account uses the following email:

- **Email:** `admin@autorentmanager.com`

The password is configured locally and should not be stored in the repository.

## Unit Testing

The project includes unit tests using:

- xUnit
- Entity Framework Core InMemory Database

The tests cover the main service operations, including car management, reservations, payments, reviews, searching, filtering, sorting, and pagination.

The latest test execution completed successfully:

- **Passed:** 43
- **Failed:** 0
- **Total:** 43

Service layer code coverage:

- **Line coverage:** 100%
- **Branch coverage:** 100%

## Database

The application uses Microsoft SQL Server with Entity Framework Core.

Database operations are handled through `ApplicationDbContext`, while schema changes are managed using EF Core migrations.

## License

This project was developed for educational purposes as part of the SoftUni ASP.NET course.