# EmployeeApp

A full-stack employee management application built with .NET 10.0 API,  Angular 21 client and SQLite using Clean Architecture.

## Architecture

The application follows Clean Architecture principles with the following layers:

- **Domain**: Core business entities
- **Application**: Application services and DTOs
- **Infrastructure**: Data access
- **API**: REST API controllers
- **Client**: Angular frontend

## Prerequisites

- .NET 10.0 SDK
- Node.js (v18 or later)
- Angular CLI (v21)

## Installation

1. Clone the repository:
   ```
   git clone https://github.com/pweingsrima22/employeeapp
   cd EmployeeApp
   ```

2. Setup the API:
   ```
   cd src/EmployeeApp.Api
   dotnet restore
   dotnet run
   ```

3. Setup the Client:
   ```
   cd src/EmployeeApp.Client
   npm install
   npm start
   ```

The API will run on `http://localhost:5000` and the client on `http://localhost:4200`.

## Usage

- Access the client at `http://localhost:4200`
- API endpoints are available at `http://localhost:5000/api/employees`