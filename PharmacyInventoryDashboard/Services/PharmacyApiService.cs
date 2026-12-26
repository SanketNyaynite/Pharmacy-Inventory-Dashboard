using System.Net.Http.Json;
using PharmacyInventoryDashboard.Models;
using PharmacyInventoryDashboard.DTOs;


namespace PharmacyInventoryDashboard.Services;

public class PharmacyApiService
{
    private readonly HttpClient _httpClient;

    public PharmacyApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<List<MedicationStock>> GetAllStockAsync()
    {
        var stock = await _httpClient.GetFromJsonAsync<List<MedicationStock>>(
            "api/stock");

        return stock ?? new List<MedicationStock>();
    }

    public async Task<bool> CreateMedicationAsync(
    CreateMedicationDto medication)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/stock", medication);

        return response.IsSuccessStatusCode;
    }

    public async Task<MedicationStock?> GetMedicationByIdAsync(int id)
    {
        return await _httpClient.GetFromJsonAsync<MedicationStock>(
            $"api/stock/{id}");
    }

    public async Task<bool> UpdateMedicationAsync(
        int id,
        UpdateMedicationDto medication)
    {
        var response = await _httpClient.PutAsJsonAsync(
            $"api/stock/{id}", medication);

        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteMedicationAsync(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/stock/{id}");

        return response.IsSuccessStatusCode;
    }

    public async Task<List<MedicationStock>> GetLowStockAsync()
    {
        var stock = await _httpClient.GetFromJsonAsync<List<MedicationStock>>(
            "api/stock/low-stock");

        return stock ?? new List<MedicationStock>();
    }

    public async Task<List<MedicationStock>> GetExpiringStockAsync(int days)
    {
        var stock = await _httpClient.GetFromJsonAsync<List<MedicationStock>>(
            $"api/stock/expiring?days={days}");

        return stock ?? new List<MedicationStock>();
    }

    public async Task<List<MedicationStock>> GetExpiredStockAsync()
    {
        var stock = await _httpClient.GetFromJsonAsync<List<MedicationStock>>(
            "api/stock/expired");

        return stock ?? new List<MedicationStock>();
    }
}