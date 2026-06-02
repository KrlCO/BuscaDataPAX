namespace BuscaDatosPasajero.BlazorServer.Services.Models;

public class PassengerRecord
{
    public string CO_EMPR { get; set; } = string.Empty;
    public string TI_DOCU { get; set; } = string.Empty;
    public string NU_DOCU { get; set; } = string.Empty;
    public string CO_MONE { get; set; } = string.Empty;
    public DateTime? FE_DOCU { get; set; }
    public string CO_RUMB { get; set; } = string.Empty;
    public string CO_DEST_ORIG { get; set; } = string.Empty;
    public string CO_DEST_FINA { get; set; } = string.Empty;
    public int? NU_SECU { get; set; }
    public string CO_CLIE { get; set; } = string.Empty;
    public string NO_CLIE { get; set; } = string.Empty;
    public string NU_RUCS { get; set; } = string.Empty;
    public string NU_DNIS { get; set; } = string.Empty;
    public string NO_PASA { get; set; } = string.Empty;
    public string TI_SERV { get; set; } = string.Empty;
    public int? NU_ASIE { get; set; }
    public DateTime? FE_VIAJ { get; set; }
    public string HO_VIAJ { get; set; } = string.Empty;
    public string TI_METO_PAGO { get; set; } = string.Empty;
}
