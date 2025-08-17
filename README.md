# CQRSProject

This is a sample C# .NET console application demonstrating the CQRS (Command Query Responsibility Segregation) pattern using MediatR.

## Features
- Simple command and query handlers
- MediatR integration
- Example of separating read and write operations

## Getting Started
1. Ensure you have [.NET 9 SDK](https://dotnet.microsoft.com/download) installed.
2. Restore dependencies:
   ```powershell
   dotnet restore
   ```
3. Build the project:
   ```powershell
   dotnet build
   ```
4. Run the project:
   ```powershell
   dotnet run
   ```

## Project Structure
- `Program.cs`: Entry point and MediatR setup
- `Commands/`: Command definitions and handlers
- `Queries/`: Query definitions and handlers

## Learn More
- [CQRS Pattern](https://docs.microsoft.com/azure/architecture/patterns/cqrs)
- [MediatR Documentation](https://github.com/jbogard/MediatR)
