# Bus Booking Site

A simple ASP.NET Core web application for booking seats on a bus. Users can view available seats, choose a seat from a visual seat map, enter passenger details, and submit a reservation. Reservations are persisted in a local SQLite database using Entity Framework Core.

## Features

- Browse available seats on a seat map
- Reserve a seat by entering:
  - passenger name
  - contact information
  - selected seat number
- Prevent double-booking of the same seat
- Persist reservations in a database so bookings remain after app restarts
- Includes automated tests for reservation logic

## Tech Stack

- ASP.NET Core Razor Pages
- C#
- Entity Framework Core
- SQLite
- xUnit for testing

## Project Structure

- Pages/ - Razor Pages UI
- Services/ - booking logic
- Data/ - EF Core DbContext
- Models/ - reservation model
- Tests/ - unit tests

## Prerequisites

Make sure the following are installed:

- .NET 10 SDK
- A terminal such as zsh, bash, or PowerShell

## Getting Started

1. Clone the repository.
2. Open a terminal in the project directory:

   ```bash
   cd sample_project/BusBookingSite
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Run the app:

   ```bash
   dotnet run --project BusBookingSite.csproj --urls http://localhost:5006
   ```

5. Open your browser and visit:

   ```text
   http://localhost:5006
   ```

## Database

The app uses SQLite and creates a local database file named `busbookings.db` automatically on first run.

## Running Tests

Run the test suite with:

```bash
 dotnet test ../BusBookingSite.Tests/BusBookingSite.Tests.csproj
```

## Example Workflow

1. Open the home page.
2. Choose an available seat from the seat map.
3. Enter passenger name and contact information.
4. Click "Confirm reservation".
5. The seat becomes unavailable and the reservation is stored in the database.

## Notes

- The current version uses a local SQLite database for development and demo purposes.
- For production, you may want to switch to a more robust database such as SQL Server or PostgreSQL.
