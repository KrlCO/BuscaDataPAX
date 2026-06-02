using System.Collections.Generic;
using BuscaDatosPasajero.BlazorServer.Services.Models;

namespace BuscaDatosPasajero.BlazorServer.Services;

public interface IPassengerDataService
{
    IEnumerable<PassengerRecord> Get(PassengerFilters filters);
}
