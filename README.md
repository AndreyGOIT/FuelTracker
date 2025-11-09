# FuelTracker

A simple and efficient fuel tracking application.
The solution consists of a backend (`FuelTracker.Api`) built with ASP.NET Core and a MAUI client (FuelTracker.App) under development..

## ✨ Features (Backend)

✅ Add fuel entries
✅ Retrieve all fuel entries
✅ Automatic fuel consumption calculation (liters per km)
✅ Azure SQL support
✅ Swagger UI for testing
✅ EF Core + Migrations
✅ Clean and simple API structure

---

## 🚀 Technologies

* **ASP.NET Core 8 Web API**
* **Entity Framework Core 8**
* **Azure SQL Database**
* **Swagger / Swashbuckle**
* **.NET 8**
* **.NET MAUI (Client)**

---

## 📁 Project Structure

```
FuelTrackerSolution/
├─ FuelTracker.Api/ — backend API (fully functional)
└─ FuelTracker.App/ — MAUI client (implemented, pending deployment)
```

---

## 🔧 Backend Setup

### 1. Restore dependencies

```
dotnet restore
```

### 2. Configure connection string in **appsettings.json**

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:andysrv.database.windows.net,1433;Initial Catalog=ShoplistDB;User ID=adminandy;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
  }
}
```

---

## 🗃️ Database Migrations

Create:

```
dotnet ef migrations add InitialCreate
```

Apply:

```
dotnet ef database update
```

---

## ▶️ Running the API

```
cd FuelTracker.Api
dotnet run
```

The API will be available at:

```
http://localhost:<port>/swagger
```

(Port depends on your `launchSettings.json`)

---

## 🧪 Testing (Swagger)

1. Open `/swagger`
2. Run **POST /api/fuelentries**
3. Run **GET /api/fuelentries**
4. Verify entries and fuel consumption calculation

---

## 📌 MAUI Client Status

1. FuelTracker.App project is implemented with Pages, ViewModels, and Services using MVVM

2. Currently cannot be launched due to deployment restrictions

3. Code structure ready for submission

---

## ✅ Project Status

✔ Backend fully operational
🔧 MAUI client — implemented but pending deployment

---

## 📌 Roadmap
* Deploy API to Azure App Service
* Add MAUI mobile client deployment
* Add authentication
* Add fuel consumption charts
* Publish mobile app

---

## 📄 License

MIT License

---
