# Azure Function with ILogger Demonstration

This project demonstrates logging using ILogger in an Azure Function written in C#. The function showcases different log levels, structured logging, and integration with Application Insights.

## Table of Contents
- [Prerequisites](#prerequisites)
- [Project Structure](#project-structure)
- [Building and Testing Locally](#building-and-testing-locally)
- [Understanding the Logging Implementation](#understanding-the-logging-implementation)
- [Azure Portal Configuration](#azure-portal-configuration)
- [Deploying to Azure](#deploying-to-azure)
- [Testing the Deployed Function](#testing-the-deployed-function)
- [Viewing Logs in Azure](#viewing-logs-in-azure)

## Prerequisites

Before you begin, ensure you have the following installed:

- **.NET 8.0 SDK or later**: [Download here](https://dotnet.microsoft.com/download)
- **Azure Functions Core Tools v4**: [Installation guide](https://docs.microsoft.com/azure/azure-functions/functions-run-local)
- **Azure CLI** (for deployment): [Installation guide](https://docs.microsoft.com/cli/azure/install-azure-cli)
- **Visual Studio Code** (recommended): [Download here](https://code.visualstudio.com/)
  - Azure Functions extension for VS Code (optional but helpful)
- **Azure Subscription**: [Create a free account](https://azure.microsoft.com/free/)

### Installing Azure Functions Core Tools

**Windows:**
```powershell
npm install -g azure-functions-core-tools@4 --unsafe-perm true
```

**macOS:**
```bash
brew tap azure/functions
brew install azure-functions-core-tools@4
```

**Linux (Ubuntu/Debian):**
```bash
wget -q https://packages.microsoft.com/config/ubuntu/22.04/packages-microsoft-prod.deb
sudo dpkg -i packages-microsoft-prod.deb
sudo apt-get update
sudo apt-get install azure-functions-core-tools-4
```

## Project Structure

```
LoggingDemo/
├── LoggingFunction.cs          # Main function with ILogger demonstration
├── Program.cs                  # Application entry point and configuration
├── host.json                   # Function host configuration with logging settings
├── local.settings.json         # Local development settings
├── LoggingDemo.csproj          # Project file with dependencies
└── README.md                   # This file
```

## Building and Testing Locally

### Step 1: Restore Dependencies

Navigate to the project directory and restore NuGet packages:

```bash
cd LoggingDemo
dotnet restore
```

### Step 2: Build the Project

```bash
dotnet build
```

Expected output:
```
Build succeeded.
    0 Warning(s)
    0 Error(s)
```

### Step 3: Run the Function Locally

Start the Azure Functions runtime:

```bash
func start
```

You should see output similar to:
```
Azure Functions Core Tools
Core Tools Version: 4.x.x
Function Runtime Version: 4.x.x

Functions:
  LoggingFunction: [GET,POST] http://localhost:7071/api/LoggingFunction
```

### Step 4: Test the Function

Open a new terminal and test the function with curl or a web browser:

**Basic test:**
```bash
curl "http://localhost:7071/api/LoggingFunction?code=YOUR_FUNCTION_KEY"
```

**Test with name parameter:**
```bash
curl "http://localhost:7071/api/LoggingFunction?name=John&code=YOUR_FUNCTION_KEY"
```

**Test error logging:**
```bash
curl "http://localhost:7071/api/LoggingFunction?name=error&code=YOUR_FUNCTION_KEY"
```

**Test critical logging:**
```bash
curl "http://localhost:7071/api/LoggingFunction?name=critical&code=YOUR_FUNCTION_KEY"
```

**Note:** When running locally with `AuthorizationLevel.Function`, the function key requirement is typically relaxed, but you may need to include it depending on your configuration.

### Step 5: Observe the Logs

In the terminal running `func start`, you'll see logs at different levels:

```
[2024-xx-xx xx:xx:xx] TRACE: This is a trace message - most detailed log level.
[2024-xx-xx xx:xx:xx] DEBUG: This is a debug message - useful for debugging.
[2024-xx-xx xx:xx:xx] INFO: HTTP trigger function received a request.
[2024-xx-xx xx:xx:xx] INFO: Processing request for user: John
[2024-xx-xx xx:xx:xx] INFO: Successfully processed request for John at 2024-xx-xxTxx:xx:xx.xxxxxZ
```

## Understanding the Logging Implementation

### ILogger Injection

The function uses constructor injection to receive an `ILogger<LoggingFunction>` instance:

```csharp
private readonly ILogger<LoggingFunction> _logger;

public LoggingFunction(ILogger<LoggingFunction> logger)
{
    _logger = logger;
}
```

### Log Levels

The function demonstrates all six log levels:

1. **Trace** - Most detailed logs, typically only enabled in development
2. **Debug** - Debugging information
3. **Information** - General informational messages
4. **Warning** - Warnings that don't cause failure
5. **Error** - Error messages
6. **Critical** - Critical failures requiring immediate attention

### Structured Logging

The function uses structured logging with parameters:

```csharp
_logger.LogInformation("Processing request for user: {UserName}", name);
```

This allows Application Insights to index and search by specific properties.

### Logging Configuration

Logging behavior is configured in `host.json`:

```json
{
    "logging": {
        "logLevel": {
            "default": "Information",
            "LoggingDemo": "Trace"
        }
    }
}
```

## Azure Portal Configuration

### Step 1: Create a Function App

1. Sign in to the [Azure Portal](https://portal.azure.com)
2. Click **"Create a resource"**
3. Search for **"Function App"** and select it
4. Click **"Create"**

### Step 2: Configure Basic Settings

Fill in the following details:

- **Subscription**: Select your Azure subscription
- **Resource Group**: Create new or select existing (e.g., "rg-functions-demo")
- **Function App name**: Enter a unique name (e.g., "logging-demo-app-12345")
- **Runtime stack**: .NET
- **Version**: 8 (LTS), isolated worker model
- **Region**: Choose your preferred region
- **Operating System**: Linux or Windows

### Step 3: Configure Hosting

- **Storage Account**: Create new or select existing
- **Plan type**: 
  - **Consumption (Serverless)**: Pay per execution (recommended for demo)
  - **Premium**: Advanced features with better performance
  - **App Service Plan**: Dedicated compute

### Step 4: Enable Application Insights

On the **Monitoring** tab:

1. **Enable Application Insights**: Yes
2. **Application Insights**: Create new or select existing
3. **Region**: Same as Function App (or nearest available)

### Step 5: Review and Create

1. Review all settings
2. Click **"Create"**
3. Wait for deployment to complete (typically 2-3 minutes)

## Deploying to Azure

### Option 1: Deploy Using Azure CLI

#### Step 1: Login to Azure

```bash
az login
```

#### Step 2: Set Your Subscription (if you have multiple)

```bash
az account set --subscription "Your Subscription Name"
```

#### Step 3: Create a Resource Group (if not already created)

```bash
az group create --name rg-functions-demo --location eastus
```

#### Step 4: Create a Storage Account

```bash
az storage account create \
  --name logdemstorage12345 \
  --resource-group rg-functions-demo \
  --location eastus \
  --sku Standard_LRS
```

#### Step 5: Create the Function App

```bash
az functionapp create \
  --resource-group rg-functions-demo \
  --consumption-plan-location eastus \
  --runtime dotnet-isolated \
  --runtime-version 8 \
  --functions-version 4 \
  --name logging-demo-app-12345 \
  --storage-account logdemstorage12345 \
  --os-type Linux
```

#### Step 6: Enable Application Insights

```bash
az monitor app-insights component create \
  --app logging-demo-app-12345-insights \
  --location eastus \
  --resource-group rg-functions-demo \
  --application-type web

# Get the instrumentation key
INSTRUMENTATION_KEY=$(az monitor app-insights component show \
  --app logging-demo-app-12345-insights \
  --resource-group rg-functions-demo \
  --query instrumentationKey -o tsv)

# Configure the Function App to use Application Insights
az functionapp config appsettings set \
  --name logging-demo-app-12345 \
  --resource-group rg-functions-demo \
  --settings APPINSIGHTS_INSTRUMENTATIONKEY=$INSTRUMENTATION_KEY
```

#### Step 7: Deploy the Function

From the project directory:

```bash
cd LoggingDemo
func azure functionapp publish logging-demo-app-12345
```

Expected output:
```
Getting site publishing info...
Preparing archive...
Uploading content...
Upload completed successfully.
Deployment completed successfully.
Functions in logging-demo-app-12345:
    LoggingFunction - [httpTrigger]
        Invoke url: https://logging-demo-app-12345.azurewebsites.net/api/loggingfunction
```

### Option 2: Deploy Using VS Code

1. Install the **Azure Functions** extension in VS Code
2. Open the `LoggingDemo` folder in VS Code
3. Click on the Azure icon in the sidebar
4. Sign in to your Azure account
5. Right-click on your subscription and select **"Create Function App in Azure... (Advanced)"**
6. Follow the prompts to configure your Function App
7. Right-click on the created Function App and select **"Deploy to Function App..."**
8. Select the `LoggingDemo` folder

### Option 3: Deploy Using Azure Portal (Zip Deploy)

1. Build the project for Release:
   ```bash
   dotnet publish -c Release
   ```

2. Create a zip file of the publish output:
   ```bash
   cd bin/Release/net8.0/publish
   zip -r ../deploy.zip .
   ```

3. In Azure Portal, go to your Function App
4. Select **"Deployment Center"** from the left menu
5. Choose **"Local Git"** or **"External Git"** as deployment source
6. Or use **"Manual Deployment"** > **"Zip Deploy"** to upload your zip file

## Testing the Deployed Function

### Step 1: Get the Function URL

In Azure Portal:
1. Navigate to your Function App
2. Select **"Functions"** from the left menu
3. Click on **"LoggingFunction"**
4. Click **"Get Function Url"** and copy the URL (includes the function key)

Or using Azure CLI:
```bash
az functionapp function show \
  --name logging-demo-app-12345 \
  --resource-group rg-functions-demo \
  --function-name LoggingFunction \
  --query "invokeUrlTemplate" -o tsv
```

### Step 2: Test the Function

Replace `<FUNCTION_URL>` with your actual URL:

```bash
# Basic test
curl "<FUNCTION_URL>"

# Test with name parameter
curl "<FUNCTION_URL>&name=Azure"

# Test error logging
curl "<FUNCTION_URL>&name=error"

# Test critical logging
curl "<FUNCTION_URL>&name=critical"
```

## Viewing Logs in Azure

### Real-Time Logs (Log Stream)

1. In Azure Portal, navigate to your Function App
2. Select **"Log stream"** from the left menu (under Monitoring)
3. Execute your function using curl or a browser
4. Watch logs appear in real-time

### Application Insights Logs

1. Navigate to your Function App in Azure Portal
2. Select **"Application Insights"** from the left menu
3. Click **"View Application Insights data"**
4. Select **"Logs"** from the left menu

#### Query Examples

**All traces from the function:**
```kusto
traces
| where cloud_RoleName == "logging-demo-app-12345"
| where operation_Name == "LoggingFunction"
| order by timestamp desc
| take 50
```

**Filter by log level:**
```kusto
traces
| where cloud_RoleName == "logging-demo-app-12345"
| where severityLevel >= 3  // 3=Warning, 4=Error, 5=Critical
| order by timestamp desc
```

**Search for specific user:**
```kusto
traces
| where cloud_RoleName == "logging-demo-app-12345"
| where message contains "UserName"
| order by timestamp desc
```

**View structured properties:**
```kusto
traces
| where cloud_RoleName == "logging-demo-app-12345"
| project timestamp, message, customDimensions
| order by timestamp desc
```

### Function Execution History

1. In your Function App, select **"Functions"**
2. Click on **"LoggingFunction"**
3. Select **"Monitor"** tab
4. View execution history with success/failure status
5. Click on individual executions to see detailed logs

## Log Levels Reference

| Level | Value | Description | Example Use Case |
|-------|-------|-------------|------------------|
| Trace | 0 | Most detailed messages | Detailed flow tracing |
| Debug | 1 | Debugging information | Variable values, execution paths |
| Information | 2 | General information | Request received, processing complete |
| Warning | 3 | Unexpected but handled | Deprecated API usage, fallback used |
| Error | 4 | Errors and exceptions | Operation failed but recoverable |
| Critical | 5 | Critical failures | System crash, data loss |

## Troubleshooting

### Build Issues

**Error**: SDK version not found
- **Solution**: Install .NET 8.0 SDK from https://dotnet.microsoft.com/download

**Error**: Package restore failed
- **Solution**: Clear NuGet cache with `dotnet nuget locals all --clear` and retry

### Local Runtime Issues

**Error**: "No job functions found"
- **Solution**: Ensure you've built the project with `dotnet build`

**Error**: Port 7071 already in use
- **Solution**: Stop other Functions runtime instances or change port in `local.settings.json`

### Deployment Issues

**Error**: "Unable to find project"
- **Solution**: Ensure you're in the `LoggingDemo` directory when running `func azure functionapp publish`

**Error**: Authentication failed
- **Solution**: Run `az login` to authenticate with Azure

### Logs Not Appearing

**Issue**: Logs not visible in Application Insights
- **Solution**: 
  1. Check Application Insights is properly configured
  2. Wait 2-5 minutes for initial telemetry to appear
  3. Verify instrumentation key is set correctly
  4. Check log level configuration in `host.json`

## Additional Resources

- [Azure Functions Documentation](https://docs.microsoft.com/azure/azure-functions/)
- [ILogger Documentation](https://docs.microsoft.com/dotnet/core/extensions/logging)
- [Application Insights for Azure Functions](https://docs.microsoft.com/azure/azure-functions/functions-monitoring)
- [Azure Functions Best Practices](https://docs.microsoft.com/azure/azure-functions/functions-best-practices)

## License

This is a demonstration project for educational purposes.
