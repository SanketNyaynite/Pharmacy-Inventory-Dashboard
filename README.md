# Pharmacy Inventory Management System

# A full-stack pharmacy inventory management application built with

# ASP.NET Core Web API, Blazor Web App, Entity Framework Core,

# and SQLite. The application provides a dashboard for monitoring

# medication stock, identifying low-stock items, and reviewing expiration

# alerts.

# Project status: Core application features and API tests have been

# implemented. Review the setup instructions and replace the screenshot

# placeholders with screenshots from your own running application before

# publishing.

# 

# Features

# Dashboard

# \- Summary cards for total medications and units.

# \- Low-stock and expiration summaries.

# \- Stock-distribution and expiration-overview charts.

# \- Low-stock and upcoming-expiration alert tables.

# Medication inventory

# \- View medication records.

# \- Search by medication name or strength.

# \- Filter by stock status.

# \- Sort by medication name, quantity, and expiration date.

# \- Paginate inventory results.

# \- Add, edit, and delete medication records.

# API

# \- REST endpoints for medication stock operations.

# \- Input validation for medication records.

# \- Low-stock, expired, and expiring-stock queries.

# \- Health endpoint that checks database connectivity.

# \- SQLite persistence through Entity Framework Core.

# Automated tests

# \- xUnit integration tests using an in-memory SQLite database.

# \- Tests for retrieving stock, invalid IDs, low-stock and expiration

# &#x20; queries, invalid creation requests, and create/update/delete

# &#x20; operations.

# Technology stack

# &#x20; Layer                               Technology

# &#x20; Backend                             C#, ASP.NET Core Minimal API, .NET

# 9

# 

# &#x20; Frontend                            Blazor Web App, Interactive Server

# 

# &#x20; Data access                         Entity Framework Core

# 

# &#x20; Database                            SQLite

# 

# &#x20; Charts                              Chart.js

# 

# &#x20; API testing                         xUnit, ASP.NET Core

# WebApplicationFactory, SQLite

# in-memory

# IDE                                 Visual Studio 2022

# Solution structure

# PharmacyInventory/

# ├── PharmacyInventoryAPI/

# │   ├── Data/

# │   │   └── PharmacyDbContext.cs

# │   ├── DTOs/

# │   │   ├── CreateMedicationDto.cs

# │   │   └── UpdateMedicationDto.cs

# │   ├── Models/

# │   │   └── MedicationStock.cs

# │   ├── Migrations/                 # Present if EF Core migrations were created

# │   ├── Program.cs

# │   └── appsettings.json

# │

# ├── PharmacyInventoryDashboard/

# │   ├── Components/

# │   │   ├── Layout/

# │   │   └── Pages/

# │   ├── DTOs/

# │   ├── Models/

# │   ├── Services/

# │   │   └── PharmacyApiService.cs

# │   ├── wwwroot/

# │   │   ├── js/

# │   │   └── app.css

# │   ├── Program.cs

# │   └── appsettings.json

# │

# └── PharmacyInventoryAPI.Tests/

# &#x20;   ├── CustomWebApplicationFactory.cs

# &#x20;   └── StockApiTests.cs

# API endpoints

# &#x20; Method                  Endpoint                        Description

# &#x20; GET                     /api/stock                    Retrieve all medication

# stock records

# 

# &#x20; GET                     /api/stock/{id}               Retrieve one medication

# record

# 

# &#x20; POST                    /api/stock                    Create a medication

# record

# 

# &#x20; PUT                     /api/stock/{id}               Update a medication

# record

# 

# &#x20; DELETE                  /api/stock/{id}               Delete a medication

# record

# 

# &#x20; GET                     /api/stock/low-stock          Retrieve low-stock

# medications

# 

# &#x20; GET                     /api/stock/expired            Retrieve expired

# medications

# 

# &#x20; GET                     /api/stock/expiring?days=30   Retrieve medications

# expiring within the

# requested number of

# days

# GET                     /health                       Check API and database

# connectivity

# The expiring-stock endpoint accepts a days query parameter from 1

# through 365. Confirm the current API implementation if you change that

# validation.

# Data model

# Each medication stock record includes:

# \- Id

# \- MedicationName

# \- Strength

# \- QuantityOnHand

# \- ReorderLevel

# \- ExpirationDate

# \- UpdatedAtUtc

# The application calculates stock status from quantity on hand and

# reorder level, and uses the expiration date to produce expiration

# alerts.

# Future improvements

# Potential improvements, if the project scope is expanded, include

# authentication and role-based authorization, deployment automation,

# centralized logging/monitoring, and additional integration tests.

# Add Medication-
# Cetirizine	10mg	80	20	Dec 31, 2027
# Medication	Strength	Quantity	Reorder Level	Expiration Date	#Expected status
# Lisinopril	10mg	80	20	Dec 20, 2026	Expired
# Omeprazole	20mg	15	20	Jan 10, 2027	Critical
# Amlodipine	5mg	60	20	Jan 24, 2027	Critical
# Cetirizine	10mg	45	15	Feb 15, 2027	Warning
# Losartan	50mg	75	25	Mar 10, 2027	Upcoming
# Pantoprazole	40mg	100	30	Apr 15, 2027	Outside 90 days

# Amlodipine	5mg	60	20	Feb 24, 2027	In Stock
# Amoxicillin	500mg	90	20	Jun 30, 2027