// DataService.cs
using System.Text.Json;
using Liczniki_SM.Models;

namespace Liczniki_SM.Services;

public class DataService : IDataService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;

    public DataService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "counters.json");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true
        };
    }

    public async Task<List<Counter>> LoadCountersAsync()
    {
        try
        {
            if (!File.Exists(_filePath))
                return new List<Counter>();

            var json = await File.ReadAllTextAsync(_filePath);
            var counters = JsonSerializer.Deserialize<List<Counter>>(json, _jsonOptions);
            return counters ?? new List<Counter>();
        }
        catch (Exception)
        {
            return new List<Counter>();
        }
    }

    public async Task SaveCountersAsync(List<Counter> counters)
    {
        try
        {
            var json = JsonSerializer.Serialize(counters, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            // W rzeczywistej aplikacji warto dodać logowanie błędów
            System.Diagnostics.Debug.WriteLine($"Błąd zapisu: {ex.Message}");
        }
    }

    public async Task SaveCounterAsync(Counter counter)
    {
        var counters = await LoadCountersAsync();
        var existingCounter = counters.FirstOrDefault(c => c.Id == counter.Id);

        if (existingCounter != null)
        {
            existingCounter.Name = counter.Name;
            existingCounter.Value = counter.Value;
            existingCounter.InitialValue = counter.InitialValue;
        }
        else
        {
            counters.Add(counter);
        }

        await SaveCountersAsync(counters);
    }
}