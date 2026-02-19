# SharpSCADA-Modern

![Build Status](https://img.shields.io/badge/build-passing-brightgreen)
![.NET](https://img.shields.io/badge/.NET-10.0-purple)
![License](https://img.shields.io/badge/license-MIT-blue)

**SharpSCADA-Modern** is the next-generation evolution of the industrial-grade [SharpSCADA](https://github.com/Ayomide-R/SharpSCADA) framework, now re-engineered for **Industry 4.0** and **IoT** applications. 

By leveraging the cross-platform power of **.NET 10**, this project brings high-performance data acquisition and control to Linux, Windows, and macOS, extending the lifecycle of legacy industrial systems into the modern era.

> **Modernized by [Ayomide-R](https://github.com/Ayomide-R)** - Bringing SharpSCADA to the future of Industrial IoT.

## Key Features

-   **Cross-Platform Core**: Run your SCADA server on any device, from high-end servers to Raspberry Pis.
-   **High Performance**: Optimized `CacheReader` for millisecond-level data acquisition.
-   **Modular Architecture**: Decoupled drivers and logic for easier maintenance and testing.
-   **.NET 10 Native**: Built on the latest Long Term Support (LTS) release of .NET.

## Getting Started

### Prerequisites
-   [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Build
```bash
cd SharpSCADA-Modern
dotnet build
```

### Usage (Library)
reference `SharpSCADA.Core` in your project:

```csharp
using DataService;

// Initialize a cache reader
var cache = new ByteCacheReader(1024);
// ... implement driver logic
```

## Roadmap
-   [x] Core Migration to .NET 10
-   [x] Modbus Driver (Cross-Platform)
-   [x] OPC Driver (Windows)
-   [x] Web-Based HMI (Blazor/React)
-   [ ] Docker Containerization
-   [ ] OPC UA / MQTT Support

## License
MIT License - See [LICENSE](LICENSE) for details.
