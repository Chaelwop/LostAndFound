# Lost and Found System

A simple Lost and Found system built with C# (ASP.NET Core) for the backend and HTML/CSS for the frontend.

## Features
- **User Authentication**: Login and Register.
- **Lost & Found Management**: Post items, view items.
- **Local Storage**: Uses JSON files for data storage (no database required).
- **Static Files**: Serves frontend from a custom `frontend` directory (no `wwwroot`).

## Project Structure
- `Controllers/`: API endpoints for Auth and Items.
- `Models/`: Data models for User and LostItem.
- `Services/`: StorageService for handling JSON file operations.
- `frontend/`: HTML, CSS, and JS files.
- `data/`: JSON files for storing users and items.

## How to Run
1. Ensure you have the .NET 8 SDK installed.
2. Navigate to the project directory:
   ```bash
   cd LostAndFoundSystem
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser and navigate to `http://localhost:5067` (or the port specified in the console).

## API Endpoints
- `POST /api/auth/register`: Register a new user.
- `POST /api/auth/login`: Login and get user info.
- `GET /api/items`: Get all lost and found items.
- `POST /api/items`: Report a new item.
- `DELETE /api/items/{id}`: Delete an item by ID.
