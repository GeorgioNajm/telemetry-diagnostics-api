# Telemetry Data Ingestion & Predictive Diagnostics API

This project implements a simplified telemetry ingestion and diagnostic backend using ASP.NET Core.

## Features
- RESTful API
- In-memory telemetry storage
- Thread-safe data access
- Validation of telemetry data
- Rule-based diagnostic engine
- Returns latest telemetry snapshot per client

## Endpoints

### POST /telemetry
Stores telemetry data.

Example:
```json
{
  "clientId": "pc-101",
  "timestamp": "2025-01-28T12:00:00Z",
  "cpuUsage": 92,
  "memoryUsage": 75,
  "diskErrors": 2,
  "networkLatency": 180
}
