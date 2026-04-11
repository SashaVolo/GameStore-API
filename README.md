# Game Store Web API

A RESTful API built with ASP.NET Core for managing a digital game store. This project serves as a practical implementation of modern backend development principles.

## Features
* CRUD operations for Games and Genres.
* Database integration using Entity Framework Core.
* Minimal APIs architecture for high performance.
* Data transfer objects (DTOs) for secure data mapping.

## Tech Stack
* **C# / .NET**
* **ASP.NET Core** (Minimal APIs)
* **Entity Framework Core**
* **SQLite** 

## How to Run Locally
1. Clone the repository:
   `git clone https://github.com/SashaVolo/GameStore-API.git`
2. Navigate to the project folder.
3. Apply database migrations (if required):
   `dotnet ef database update`
4. Run the application:
   `dotnet run`
5. Open your browser and go to `http://localhost:<port>/games` to see the API in action.
