namespace NoteIT.Domain.Enums;

/// <summary>
/// Estados de ticket que sincronizamos con Autotask.
/// Solo mostramos tickets con estos estados en el programa.
/// </summary>
public static class AutotaskTicketStatus
{
    public const string Complete = "Complete";
    public const string WaitingVendor = "Waiting vendor";
    public const string WaitingCustomer = "Waiting Customer";
    public const string InProgress = "In Progress";
    public const string OnHold = "On Hold";

    public static readonly string[] All = { Complete, WaitingVendor, WaitingCustomer, InProgress, OnHold };

    public static bool IsClosed(string status) =>
        string.Equals(status, Complete, StringComparison.OrdinalIgnoreCase);
}
