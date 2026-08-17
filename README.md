# Nager.Xlock

[![NuGet](https://img.shields.io/nuget/v/Nager.Xlock.svg)](https://www.nuget.org/packages/Nager.Xlock)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A .NET client library for communicating with the **Xlock API** (`https://api.xlock.app`). This library allows you to manage smart locks, issue and manage PIN codes (time-limited, one-time, and custom PINs), and retrieve access logs.

---

## Features

- 🔐 **Lock Management**: Retrieve a paginated list of registered smart locks.
- 🔑 **PIN Code Generation**:
  - Generate **Time-Range PINs** valid between specific dates/times.
  - Generate **One-Time PINs** for single use.
  - Add **Custom PINs** with custom codes and validity periods.
- 🗑️ **PIN Code Management**: Fetch existing PINs for a lock or remove active PINs.
- 📜 **Access Logging**: Retrieve lock activity and entry logs filtered by date ranges.
- ⚙️ **Built for .NET**: Async/await support, cancellation token propagation, and `Microsoft.Extensions.Logging` integration.

---

## Installation

Install the package via NuGet Package Manager or .NET CLI:

```bash
dotnet add package Nager.Xlock

```

---

## Getting Started

### Initialization

Initialize `XlockClient` by providing an `HttpClient` instance and your Xlock API key.

```csharp
using Nager.Xlock;
using Microsoft.Extensions.Logging;

var httpClient = new HttpClient();
string apiKey = "YOUR_XLOCK_API_KEY";

// Optional: Provide an ILogger instance
ILogger<XlockClient> logger = ...; 

var client = new XlockClient(httpClient, apiKey, logger: logger);

```

> **Note:** The default endpoint is `https://api.xlock.app`. You can override it by passing a custom `apiEndpoint` parameter in the constructor.

---

## Usage Examples

### 1. Get Lock List

Retrieve registered locks for your account page by page.

```csharp
var response = await client.GetLocksAsync(page: 0);

if (response.Status == XlockResponseStatus.Success)
{
    foreach (var lockItem in response.Data)
    {
        Console.WriteLine($"Lock Key: {lockItem.Key}");
        Console.WriteLine($"Alias: {lockItem.LockAlias}");
        Console.WriteLine($"Battery: {lockItem.ElectricQuantity}%");
        Console.WriteLine($"MAC: {lockItem.LockMac}");
    }
}
else
{
    Console.WriteLine($"Error: {response.StatusMessage}");
}

```

---

### 2. PIN Code Operations

#### Create a Time-Range PIN

Generate a PIN code that is valid within a specified start and end time.

```csharp
string lockId = "your-lock-id";
string identifier = "Guest Booking #1024";
DateTime startTime = DateTime.UtcNow;
DateTime endTime = DateTime.UtcNow.AddDays(3);

PinInfo? pinInfo = await client.CreateTimeRangePinAsync(
    lockId, 
    identifier, 
    startTime, 
    endTime
);

if (pinInfo != null)
{
    Console.WriteLine($"Generated PIN: {pinInfo.Pin}");
}

```

#### Create a One-Time PIN

Generate a PIN code that expires after a single use.

```csharp
PinInfo? pinInfo = await client.CreateOneTimePinAsync(
    lockId, 
    pinRequestIdentifier: "Cleaner Access"
);

```

#### Add a Custom PIN

Assign a specific user-defined PIN code for a given period.

```csharp
var response = await client.AddCustomPinAsync(
    lockId: "your-lock-id",
    pin: "482019",
    customerName: "John Doe",
    startTime: DateTime.UtcNow,
    endTime: DateTime.UtcNow.AddDays(7)
);

if (response.Status == XlockResponseStatus.Success)
{
    Console.WriteLine("Custom PIN created successfully.");
}

```

#### Get Active PINs for a Lock

Fetch all active PIN codes associated with a lock.

```csharp
PinInfo[]? pins = await client.GetPinsAsync(lockId);

if (pins != null)
{
    foreach (var pin in pins)
    {
        Console.WriteLine($"PIN: {pin.Pin} | Name: {pin.Name}");
    }
}

```

#### Remove a PIN Code

Delete a specific PIN code from a lock.

```csharp
var response = await client.RemovePinAsync(
    lockId: "your-lock-id",
    pin: "482019"
);

if (response.Status == XlockResponseStatus.Success)
{
    Console.WriteLine("PIN removed successfully.");
}

```

---

### 3. Get Lock Access Logs

Fetch entry and event logs for a specific lock with optional time filters.

```csharp
DateTime startTime = DateTime.UtcNow.AddDays(-7);
DateTime endTime = DateTime.UtcNow;

var response = await client.GetLockLogsAsync(
    lockId: "your-lock-id",
    startTime: startTime,
    endTime: endTime
);

if (response.Status == XlockResponseStatus.Success)
{
    foreach (var record in response.Data)
    {
        Console.WriteLine($"Log Entry: {record.RecordId} | Time: {record.LockDate}");
    }
}

```

---

## Response Status Handling

Methods that return `XlockResponse<T>` wrap results inside status indicators:

| Status Code | Description |
| --- | --- |
| `XlockResponseStatus.Success` | Request was processed successfully and returned data. |
| `XlockResponseStatus.Timeout` | The request timed out (`HttpStatusCode.RequestTimeout`). |
| `XlockResponseStatus.TemporaryError` | Server or validation error returned by the API (e.g. `BadRequest`). |
| `XlockResponseStatus.PermanentError` | Authentication or permission failure (e.g. `Unauthorized`). |

---

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
