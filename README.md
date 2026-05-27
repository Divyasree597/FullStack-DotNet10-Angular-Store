# 📦 Full-Stack .NET 10 Enterprise Storefront Application

A modern, decoupling architecture full-stack e-commerce marketplace platform engineered to demonstrate high-integrity state management, robust telemetry boundaries, and reactive asynchronous transaction processing.

## 🛠️ Technology Stack & Architectures

* **Backend Engine:** ASP.NET Core Web API (.NET 10, C# 14 Syntax Framework)
* **Frontend Ecosystem:** Angular (Zoneless Change Detection, Modern Signals Architecture)
* **Data Layer ORM:** Entity Framework Core (Extensible Relational Schema Mappings)
* **Telemetry & Diagnostics:** Serilog Structured Logging Platform

---

## 🚀 Key Functional Systems Implemented

### 1. High-Performance API Layouts
Utilized modern ASP.NET Core Minimal APIs to establish lightweight, optimized routing paths with minimum boilerplate memory overhead. Built native OpenAPI integration structures to automatically serve machine-readable payload configurations.

### 2. Defensive Business Validation Logic
Engineered a strict inventory interceptor boundary within the data processing layer. Before any order transaction is finalized, the system explicitly validates user request parameters to prevent out-of-stock anomalies or negative transaction payloads.

### 3. Asynchronous Data Streams
Configured entity communication pipelines asynchronously via `async/await` patterns. This prevents thread starvation during heavy database read/write actions, maximizing application scalability.

### 4. Reactive Zoneless UI Layouts
Constructed a complete client storefront using Angular's modern stable Zoneless processing paired with native Signals. The subtotal basket calculations automatically update via reactive computing variables without traditional framework layout scanning.

---

## 💻 Local Installation & Boot Checklist

### 1. Initialize Backend Services
```bash
cd ResumeProject.Api
dotnet run
```
*API endpoints will deploy locally tracking HTTPS parameters.*

### 2. Initialize Frontend Services
```bash
cd ResumeProject.Ui
npm install
ng serve
```
*Launch your browser instance and target local host ports to review the storefront layout interface.*
