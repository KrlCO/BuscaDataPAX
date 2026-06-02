using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BuscaDatosPasajero.BlazorServer.Services.Models;

namespace BuscaDatosPasajero.BlazorServer.Services;

public class PassengerDataStore
{
    readonly IPassengerDataService _service;
    readonly ILogger<PassengerDataStore>? _logger;
    public PassengerFilters Filters { get; set; } = new();
    public List<PassengerRecord> Results { get; } = new();
    public event Action? Updated;
    public bool AutoRefreshEnabled { get; set; } = false;
    public PassengerDataStore(IPassengerDataService service, ILogger<PassengerDataStore>? logger = null) { _service = service; _logger = logger; }
    public void RefreshOnce()
    {
        if (string.IsNullOrWhiteSpace(Filters.CO_EMPR) || string.IsNullOrWhiteSpace(Filters.CO_CLIE))
        {
            _logger?.LogInformation("Refresh skipped: missing required filters. Empresa={Empresa} Cliente={Cliente}", Filters.CO_EMPR, Filters.CO_CLIE);
            return;
        }
        Results.Clear();
        Results.AddRange(_service.Get(Filters));
        Updated?.Invoke();
        _logger?.LogInformation("RefreshOnce executed. Results={Count} Empresa={Empresa} Cliente={Cliente}", Results.Count, Filters.CO_EMPR, Filters.CO_CLIE);
    }
}
