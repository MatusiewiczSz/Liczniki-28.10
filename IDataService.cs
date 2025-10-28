// IDataService.cs
using Liczniki_SM.Models;

namespace Liczniki_SM.Services;

public interface IDataService
{
    Task<List<Counter>> LoadCountersAsync();
    Task SaveCountersAsync(List<Counter> counters);
    Task SaveCounterAsync(Counter counter);
}