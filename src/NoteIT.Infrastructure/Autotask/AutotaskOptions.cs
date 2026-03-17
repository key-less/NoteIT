namespace NoteIT.Infrastructure.Autotask;

public class AutotaskOptions
{
    public const string SectionName = "Autotask";
    public string BaseUrl { get; set; } = "https://webservices.autotask.net/ATServicesRest/V1.0";
    public string ApiUsername { get; set; } = string.Empty;
    public string ApiPassword { get; set; } = string.Empty;
    /// <summary>Tracking Identifier del usuario API (obligatorio). Header ApiIntegrationCode. En Autotask: Admin > API Tracking > recurso API > pestaña Security.</summary>
    public string TrackingIdentifier { get; set; } = string.Empty;
    /// <summary>Resource ID del recurso/usuario API. Opcional; se envía como header ImpersonationResourceId para atribuir las acciones a ese recurso.</summary>
    public long? ResourceID { get; set; }
    /// <summary>Cola por defecto si no se elige Level I o Level II.</summary>
    public long? DefaultQueueId { get; set; }
    /// <summary>ID de la cola "Level I Support" en Autotask.</summary>
    public long? LevelIQueueId { get; set; }
    /// <summary>ID de la cola "Level II Support" en Autotask.</summary>
    public long? LevelIIQueueId { get; set; }
    /// <summary>Note type requerido por TicketNotes. Si no se define, se usa 1.</summary>
    public int? TicketNoteTypeId { get; set; } = 1;
    /// <summary>IDs de estatus considerados "abiertos" en Autotask (para filtrar tickets).</summary>
    public int[] OpenStatusIds { get; set; } = Array.Empty<int>();
    /// <summary>Mapa opcional de ID de estatus a nombre legible.</summary>
    public Dictionary<int, string>? StatusNameMap { get; set; }
    /// <summary>Fecha mínima (YYYY-MM-DD) para filtrar tickets por TicketNumber (TYYYYMMDD.XXXX).</summary>
    public DateTime? TicketNumberMinDate { get; set; }
}
