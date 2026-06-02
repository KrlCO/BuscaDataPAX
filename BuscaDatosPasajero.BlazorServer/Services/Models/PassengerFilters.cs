namespace BuscaDatosPasajero.BlazorServer.Services.Models;
using System.ComponentModel.DataAnnotations;

public class PassengerFilters
{
    [Required]
    public string? CO_EMPR { get; set; }
    [Required]
    public string? CO_CLIE { get; set; }
    public DateTime? FE_DOCU_INI { get; set; }
    public DateTime? FE_DOCU_FIN { get; set; }
    public string? CO_RUMB { get; set; }
    public string? CO_DEST_ORIG { get; set; }
    public string? CO_DEST_FINA { get; set; }
    public int? NU_SECU { get; set; }
    public string? NO_CLIE { get; set; }
    public string? NU_RUCS { get; set; }
    public string? NU_DNIS { get; set; }
    public string? NO_PASA { get; set; }
    public string? TI_SERV { get; set; }
    public int? NU_ASIE { get; set; }
    public DateTime? FE_VIAJ { get; set; }
    public string? HO_VIAJ { get; set; }
    public string? TI_METO_PAGO { get; set; }
}
