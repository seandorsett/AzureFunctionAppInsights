# AzureFunctionAppInsights

This repository demonstrates logging using ILogger in Azure Functions with Application Insights integration.

## Project Overview

This project contains a complete Azure Function written in C# that showcases:
- Different ILogger log levels (Trace, Debug, Information, Warning, Error, Critical)
- Structured logging with parameters
- Application Insights integration for production monitoring
- Local development and testing setup
- Comprehensive deployment guide for Azure

## Getting Started

See the [LoggingDemo README](./LoggingDemo/README.md) for:
- Prerequisites and setup instructions
- Building and testing locally
- Azure portal configuration steps
- Deployment instructions to Azure
- Viewing and querying logs in Application Insights

## Quick Start

```bash
# Navigate to the function project
cd LoggingDemo

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run locally
func start
```

Then test the function:
```bash
curl "http://localhost:7071/api/LoggingFunction?name=YourName"
```

## Repository Structure

```
.
├── LoggingDemo/                    # Azure Function project
│   ├── LoggingFunction.cs          # Main function with ILogger demonstration
│   ├── Program.cs                  # Application configuration
│   ├── host.json                   # Logging configuration
│   ├── local.settings.json         # Local development settings
│   └── README.md                   # Detailed documentation
└── README.md                       # This file
```

## Features Demonstrated

1. **ILogger Injection**: Dependency injection of ILogger into Azure Functions
2. **Multiple Log Levels**: Examples of all six log levels
3. **Structured Logging**: Using parameters for better queryability
4. **Application Insights**: Integration with Azure Application Insights
5. **Local Testing**: Running and debugging locally with Azure Functions Core Tools
6. **Azure Deployment**: Complete guide for deploying to Azure

## Documentation

For comprehensive documentation including:
- Step-by-step build and test instructions
- Azure portal configuration
- Deployment guides (CLI, VS Code, Portal)
- Log querying in Application Insights
- Troubleshooting tips

Please refer to the [LoggingDemo README](./LoggingDemo/README.md).

## Requirements

- .NET 8.0 SDK or later
- Azure Functions Core Tools v4
- Azure CLI (for deployment)
- Azure subscription

## License

This is a demonstration project for educational purposes.
