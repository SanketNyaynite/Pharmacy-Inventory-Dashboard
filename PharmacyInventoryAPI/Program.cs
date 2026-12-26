
using Microsoft.EntityFrameworkCore;
using PharmacyInventoryAPI.Data;
using PharmacyInventoryAPI.Models;
using PharmacyInventoryAPI.DTOs;

var builder = WebApplication.CreateBuilder(args);

// Register database connection
builder.Services.AddDbContext<PharmacyDbContext>(
    options =>
        options.UseSqlite(
            "Data Source=pharmacy-stock.db"
        )
);

// Enable OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Create database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<PharmacyDbContext>();

    await db.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => "Pharmacy Inventory API is running!");

// GET: Retrieve all medication inventory
app.MapGet("/api/stock", async (PharmacyDbContext db) =>
{
    var medications = await db.MedicationStocks.ToListAsync();

    return Results.Ok(medications);
});

// GET: Retrieve medication by ID
app.MapGet("/api/stock/{id}", async (int id, PharmacyDbContext db) =>
{
    var medication = await db.MedicationStocks.FindAsync(id);

    if (medication == null)
    {
        return Results.NotFound(
            new { message = "Medication not found" }
        );
    }

    return Results.Ok(medication);
});

// POST: Create a new medication record
app.MapPost("/api/stock", async (
    CreateMedicationDto request,
    PharmacyDbContext db) =>
{
    // Validate medication name
    if (string.IsNullOrWhiteSpace(request.MedicationName))
    {
        return Results.BadRequest(
            new { message = "Medication name is required." }
        );
    }

    // Validate strength
    if (string.IsNullOrWhiteSpace(request.Strength))
    {
        return Results.BadRequest(
            new { message = "Medication strength is required." }
        );
    }

    // Validate quantity
    if (request.QuantityOnHand < 0)
    {
        return Results.BadRequest(
            new { message = "Quantity cannot be negative." }
        );
    }

    // Validate reorder level
    if (request.ReorderLevel < 0)
    {
        return Results.BadRequest(
            new { message = "Reorder level cannot be negative." }
        );
    }

    // Validate expiration date
    if (request.ExpirationDate == default)
    {
        return Results.BadRequest(
            new { message = "Expiration date is required." }
        );
    }

    // Create medication record
    var medication = new MedicationStock
    {
        MedicationName = request.MedicationName.Trim(),
        Strength = request.Strength.Trim(),
        QuantityOnHand = request.QuantityOnHand,
        ReorderLevel = request.ReorderLevel,
        ExpirationDate = request.ExpirationDate,
        UpdatedAtUtc = DateTime.UtcNow
    };

    // Save to database
    db.MedicationStocks.Add(medication);

    await db.SaveChangesAsync();

    // Return HTTP 201
    return Results.Created(
        $"/api/stock/{medication.Id}",
        medication
    );
});


// GET: Retrieve medications with low stock
app.MapGet("/api/stock/low-stock", async (
    PharmacyDbContext db) =>
{
    var lowStockMedications = await db.MedicationStocks
        .Where(m => m.QuantityOnHand <= m.ReorderLevel)
        .ToListAsync();

    return Results.Ok(lowStockMedications);
});


// GET: Retrieve medications approaching expiration
app.MapGet("/api/stock/expiring", async (
    PharmacyDbContext db,
    int days = 30) =>
{
    // Validate number of days
    if (days < 1 || days > 365)
    {
        return Results.BadRequest(new
        {
            message = "Days must be between 1 and 365."
        });
    }

    // Get today's date
    var today = DateOnly.FromDateTime(DateTime.UtcNow);

    // Calculate expiration cutoff date
    var cutoffDate = today.AddDays(days);

    // Find medications approaching expiration
    var expiringMedications = await db.MedicationStocks
        .Where(m =>
            m.ExpirationDate >= today &&
            m.ExpirationDate <= cutoffDate)
        .OrderBy(m => m.ExpirationDate)
        .ToListAsync();

    return Results.Ok(expiringMedications);
});

// PUT: Update an existing medication record
app.MapPut("/api/stock/{id}", async (
    int id,
    UpdateMedicationDto request,
    PharmacyDbContext db) =>
{
    var medication = await db.MedicationStocks.FindAsync(id);

    if (medication == null)
    {
        return Results.NotFound(new
        {
            message = "Medication not found."
        });
    }

    if (string.IsNullOrWhiteSpace(request.MedicationName) ||
        string.IsNullOrWhiteSpace(request.Strength))
    {
        return Results.BadRequest(new
        {
            message = "Medication name and strength are required."
        });
    }

    if (request.QuantityOnHand < 0 || request.ReorderLevel < 0)
    {
        return Results.BadRequest(new
        {
            message = "Quantity and reorder level cannot be negative."
        });
    }

    if (request.ExpirationDate == default)
    {
        return Results.BadRequest(new
        {
            message = "Expiration date is required."
        });
    }

    medication.MedicationName = request.MedicationName.Trim();
    medication.Strength = request.Strength.Trim();
    medication.QuantityOnHand = request.QuantityOnHand;
    medication.ReorderLevel = request.ReorderLevel;
    medication.ExpirationDate = request.ExpirationDate;
    medication.UpdatedAtUtc = DateTime.UtcNow;

    await db.SaveChangesAsync();

    return Results.Ok(medication);
});

// DELETE: Remove a medication record
app.MapDelete("/api/stock/{id}", async (
    int id,
    PharmacyDbContext db) =>
{
    var medication = await db.MedicationStocks.FindAsync(id);

    if (medication == null)
    {
        return Results.NotFound(new
        {
            message = "Medication not found."
        });
    }

    db.MedicationStocks.Remove(medication);

    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        message = "Medication deleted successfully."
    });
});

// GET: Retrieve all expired medication records
app.MapGet("/api/stock/expired", async (PharmacyDbContext db) =>
{
    var today = DateOnly.FromDateTime(DateTime.Today);

    var expiredStock = await db.MedicationStocks
        .Where(x => x.ExpirationDate < today)
        .OrderBy(x => x.ExpirationDate)
        .ToListAsync();

    return Results.Ok(expiredStock);
});

app.Run();