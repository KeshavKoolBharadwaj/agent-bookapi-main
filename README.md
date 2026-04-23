# Book API

This project is a .NET 8 Web API that performs CRUD operations for a Book entity. It utilizes PostgreSQL as the database and follows a clean architecture pattern.

## Project Structure

- **Controllers**: Contains the `BookController` class for handling HTTP requests related to the Book entity.
- **Data**: Contains the `BookDbContext` class for database context and a folder for migrations.
- **Models**: Contains the `Book` class which represents the Book entity.
- **Repositories**: Contains the `IBookRepository` interface and its implementation `BookRepository` for data access.
- **Properties**: Contains launch settings for different environments.
- **appsettings.json**: Configuration settings including the PostgreSQL connection string.
- **Program.cs**: Entry point for the application, configuring services, middleware, CORS, and Swagger.
- **BookApi.csproj**: Project file with necessary package references.

## Setup Instructions

1. **Clone the repository**:
   ```
   git clone <repository-url>
   cd BookApi
   ```

2. **Install dependencies**:
   Ensure you have the .NET SDK installed. Run the following command to restore the packages:
   ```
   dotnet restore
   ```

3. **Configure the database**:
   Update the `appsettings.json` file with your PostgreSQL connection string.

4. **Run migrations**:
   Generate the database schema using Entity Framework Core migrations:
   ```
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Run the application**:
   Start the application using:
   ```
   dotnet run
   ```

## Usage

- The API provides endpoints for CRUD operations on the Book entity:
  - `GET /api/books`: Retrieve all books.
  - `GET /api/books/{id}`: Retrieve a book by ID.
  - `POST /api/books`: Create a new book.
  - `PUT /api/books/{id}`: Update an existing book.
  - `DELETE /api/books/{id}`: Delete a book.

## Swagger Documentation

Swagger is configured for API documentation. Access it at `http://localhost:<port>/swagger` after running the application.

## CORS Policy

CORS is configured to allow all origins, enabling cross-origin requests to the API.

## License

This project is licensed under the MIT License.