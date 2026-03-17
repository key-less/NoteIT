namespace NoteIT.Domain.Services;

/// <summary>
/// Resuelve la URL de zona de Autotask según la documentación oficial (ZoneInformation).
/// https://www.autotask.net/help/developerhelp/Content/APIs/REST/API_Calls/REST_ZoneInformation.htm
/// </summary>
public interface IAutotaskZoneResolver
{
    /// <summary>
    /// Obtiene la zona y URL correcta para el usuario API. No requiere autenticación.
    /// </summary>
    Task<AutotaskZoneInfo?> GetZoneAsync(string apiUserEmail, CancellationToken ct = default);
}

public record AutotaskZoneInfo(string ZoneName, string Url, string FullApiBaseUrl);
