using System.Collections.Generic;
using BuscaDatosPasajero.BlazorServer.Services.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BuscaDatosPasajero.BlazorServer.Services;

public class PassengerDataService : IPassengerDataService
{
    readonly string _connectionString;
    readonly ILogger<PassengerDataService>? _logger;
    public PassengerDataService(IConfiguration cfg, ILogger<PassengerDataService>? logger = null)
    {
        _connectionString = cfg.GetConnectionString("Default") ?? string.Empty;
        _logger = logger;
    }
    public IEnumerable<PassengerRecord> Get(PassengerFilters filters)
    {
        var results = new List<PassengerRecord>();
        if (string.IsNullOrWhiteSpace(_connectionString))
        {
            _logger?.LogWarning("Empty connection string. Empresa={Empresa} Cliente={Cliente}", filters.CO_EMPR, filters.CO_CLIE);
            return results;
        }
        try
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand("sp_busca_pasajero", conn) { CommandType = CommandType.StoredProcedure, CommandTimeout = 120 };
            string? S(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
            SqlParameter AddVar(string name, int size, string? value)
            {
                var p = new SqlParameter(name, SqlDbType.VarChar, size) { Value = (object?)S(value) ?? DBNull.Value };
                cmd.Parameters.Add(p);
                return p;
            }
            SqlParameter AddInt(string name, int? value)
            {
                var p = new SqlParameter(name, SqlDbType.Int) { Value = (object?)value ?? DBNull.Value };
                cmd.Parameters.Add(p);
                return p;
            }
            SqlParameter AddDate(string name, DateTime? value)
            {
                var p = new SqlParameter(name, SqlDbType.DateTime) { Value = (object?)value ?? DBNull.Value };
                cmd.Parameters.Add(p);
                return p;
            }
            AddVar("@CO_EMPR", 2, filters.CO_EMPR);
            AddVar("@CO_CLIE", 20, filters.CO_CLIE);
            AddDate("@FE_DOCU_INI", filters.FE_DOCU_INI);
            AddDate("@FE_DOCU_FIN", filters.FE_DOCU_FIN);
            AddVar("@CO_RUMB", 3, filters.CO_RUMB);
            AddVar("@CO_DEST_ORIG", 3, filters.CO_DEST_ORIG);
            AddVar("@CO_DEST_FINA", 3, filters.CO_DEST_FINA);
            AddInt("@NU_SECU", filters.NU_SECU);
            AddVar("@NO_CLIE", 255, filters.NO_CLIE);
            AddVar("@NU_RUCS", 20, filters.NU_RUCS);
            AddVar("@NU_DNIS", 20, filters.NU_DNIS);
            AddVar("@NO_PASA", 255, filters.NO_PASA);
            AddVar("@TI_SERV", 3, filters.TI_SERV);
            AddInt("@NU_ASIE", filters.NU_ASIE);
            AddDate("@FE_VIAJ", filters.FE_VIAJ);
            AddVar("@HO_VIAJ", 6, filters.HO_VIAJ);
            AddVar("@TI_METO_PAGO", 3, filters.TI_METO_PAGO);
            conn.Open();
            _logger?.LogInformation(
                "Executing sp_busca_pasajero with Empresa={Empresa} Cliente={Cliente} FeIni={FeIni} FeFin={FeFin}",
                filters.CO_EMPR, filters.CO_CLIE, filters.FE_DOCU_INI, filters.FE_DOCU_FIN);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var rec = new PassengerRecord
                {
                    CO_EMPR = r["CO_EMPR"] as string ?? string.Empty,
                    TI_DOCU = r["TI_DOCU"] as string ?? string.Empty,
                    NU_DOCU = r["NU_DOCU"] as string ?? string.Empty,
                    CO_MONE = r["CO_MONE"] as string ?? string.Empty,
                    FE_DOCU = r["FE_DOCU"] is DBNull ? null : (DateTime?)r["FE_DOCU"],
                    CO_RUMB = r["CO_RUMB"] as string ?? string.Empty,
                    CO_DEST_ORIG = r["CO_DEST_ORIG"] as string ?? string.Empty,
                    CO_DEST_FINA = r["CO_DEST_FINA"] as string ?? string.Empty,
                    NU_SECU = r["NU_SECU"] is DBNull ? null : (int?)Convert.ToInt32(r["NU_SECU"]),
                    CO_CLIE = r["CO_CLIE"] as string ?? string.Empty,
                    NO_CLIE = r["NO_CLIE"] as string ?? string.Empty,
                    NU_RUCS = r["NU_RUCS"] as string ?? string.Empty,
                    NU_DNIS = r["NU_DNIS"] as string ?? string.Empty,
                    NO_PASA = r["NO_PASA"] as string ?? string.Empty,
                    TI_SERV = r["TI_SERV"] as string ?? string.Empty,
                    NU_ASIE = r["NU_ASIE"] is DBNull ? null : (int?)Convert.ToInt32(r["NU_ASIE"]),
                    FE_VIAJ = r["FE_VIAJ"] is DBNull ? null : (DateTime?)r["FE_VIAJ"],
                    HO_VIAJ = r["HO_VIAJ"] as string ?? string.Empty,
                    TI_METO_PAGO = r["TI_METO_PAGO"] as string ?? string.Empty
                };
                results.Add(rec);
            }
            
        }
        catch (Exception ex)
        {
            _logger?.LogError(ex, "Error executing sp_busca_pasajero. Empresa={Empresa} Cliente={Cliente}", filters.CO_EMPR, filters.CO_CLIE);
            return results;
        }
        return results;
    }
}
