# ASP.Net Core JsonRoute

A lightweight library to match endpoints based on the `Accept: application/json` header.

## Setup

Enable the matching policy in your services:

```csharp
builder.Services.AddJsonHeaderMatching();
```

## Usage

### Require or Forbid JSON Header

Configure your `RouteEndpointBuilder` to match only when the `Accept: application/json` header is present or absent:

```csharp
RouteEndpointBuilder builder = ...;

// Matches only if 'Accept: application/json' is present
builder.RequireAcceptJsonHeader();

// Matches only if 'Accept: application/json' is NOT present
builder.ForbidAcceptJsonHeader();

Endpoint = builder.Build();
```

### Distinguishing Routes

If you have multiple routes for the same URL, you must distinguish them using one of the following methods:
1. Setting a different **Order** on the `RouteEndpointBuilder` so that the one with the JSON header requirement is matched first.
2. Having one endpoint **require** and the other **forbid** the JSON header.