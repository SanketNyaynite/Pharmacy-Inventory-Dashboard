
using System.Net;
using System.Net.Http.Json;
using PharmacyInventoryAPI.Models;

namespace PharmacyInventoryAPI.Tests;

public class StockApiTests
    : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public StockApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetAllStock_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/api/stock");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetMedicationById_WithInvalidId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/api/stock/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetMedicationById_WithExistingId_ReturnsMedication()
    {
        var medication = new
        {
            MedicationName = "Lookup Test",
            Strength = "100mg",
            QuantityOnHand = 40,
            ReorderLevel = 10,
            ExpirationDate = new DateOnly(2027, 12, 31)
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/stock",
            medication
        );

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created =
            await createResponse.Content.ReadFromJsonAsync<MedicationStock>();

        Assert.NotNull(created);

        var getResponse = await _client.GetAsync(
            $"/api/stock/{created.Id}"
        );

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var retrieved =
            await getResponse.Content.ReadFromJsonAsync<MedicationStock>();

        Assert.NotNull(retrieved);
        Assert.Equal(created.Id, retrieved.Id);
        Assert.Equal("Lookup Test", retrieved.MedicationName);
    }

    [Fact]
    public async Task GetLowStock_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/api/stock/low-stock");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetExpiredStock_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/api/stock/expired");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetExpiringStock_ReturnsSuccessStatusCode()
    {
        var response = await _client.GetAsync("/api/stock/expiring?days=30");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task CreateMedication_WithInvalidData_ReturnsBadRequest()
    {
        var invalidMedication = new
        {
            MedicationName = "",
            Strength = "",
            QuantityOnHand = -5,
            ReorderLevel = -1,
            ExpirationDate = default(DateOnly)
        };

        var response = await _client.PostAsJsonAsync(
            "/api/stock",
            invalidMedication
        );

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }


    [Fact]
    public async Task CreateMedication_WithValidData_CreatesMedication()
    {
        var medication = new
        {
            MedicationName = "Test Medication",
            Strength = "250mg",
            QuantityOnHand = 100,
            ReorderLevel = 20,
            ExpirationDate = new DateOnly(2027, 12, 31)
        };

        var response = await _client.PostAsJsonAsync(
            "/api/stock",
            medication
        );

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var createdMedication =
            await response.Content.ReadFromJsonAsync<MedicationStock>();

        Assert.NotNull(createdMedication);
        Assert.True(createdMedication.Id > 0);
        Assert.Equal("Test Medication", createdMedication.MedicationName);
    }

    [Fact]
    public async Task UpdateMedication_WithValidData_UpdatesMedication()
    {
        var medication = new
        {
            MedicationName = "Update Test",
            Strength = "100mg",
            QuantityOnHand = 50,
            ReorderLevel = 10,
            ExpirationDate = new DateOnly(2027, 12, 31)
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/stock",
            medication
        );

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created =
            await createResponse.Content.ReadFromJsonAsync<MedicationStock>();

        Assert.NotNull(created);

        var updateMedication = new
        {
            MedicationName = "Updated Test",
            Strength = "200mg",
            QuantityOnHand = 75,
            ReorderLevel = 15,
            ExpirationDate = new DateOnly(2028, 12, 31)
        };

        var updateResponse = await _client.PutAsJsonAsync(
            $"/api/stock/{created.Id}",
            updateMedication
        );

        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteMedication_WithExistingId_DeletesMedication()
    {
        var medication = new
        {
            MedicationName = "Delete Test",
            Strength = "50mg",
            QuantityOnHand = 30,
            ReorderLevel = 5,
            ExpirationDate = new DateOnly(2027, 12, 31)
        };

        var createResponse = await _client.PostAsJsonAsync(
            "/api/stock",
            medication
        );

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created =
            await createResponse.Content.ReadFromJsonAsync<MedicationStock>();

        Assert.NotNull(created);

        var deleteResponse = await _client.DeleteAsync(
            $"/api/stock/{created.Id}"
        );

        //Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync(
            $"/api/stock/{created.Id}"
        );

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

}
