using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using FuelTracker.App.Models;

namespace FuelTracker.App.Services;
public class FuelApiService : IFuelApiService
{
    private readonly HttpClient _http;

    public FuelApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<FuelEntry>> GetAllAsync()
    {
        var res = await _http.GetAsync("api/fuelentries");
        if (!res.IsSuccessStatusCode)
            return new List<FuelEntry>();

        return await res.Content.ReadFromJsonAsync<List<FuelEntry>>() ?? new List<FuelEntry>();
    }

    public async Task<bool> AddAsync(FuelEntryCreateModel entry)
    {
        var res = await _http.PostAsJsonAsync("api/fuelentries", entry);
        return res.IsSuccessStatusCode;
    }
}
