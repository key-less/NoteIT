namespace NoteIT.Domain.Services;

/// <summary>
/// Lookup de entidades Autotask para rellenar Company, Contact y Resource al crear tickets.
/// </summary>
public interface IAutotaskLookupService
{
    Task<IReadOnlyList<CompanyLookupDto>> SearchCompaniesAsync(string? searchTerm, int limit = 20, CancellationToken ct = default);
    Task<IReadOnlyList<ContactLookupDto>> GetContactsByCompanyAsync(long companyId, string? searchTerm = null, int limit = 30, CancellationToken ct = default);
    Task<IReadOnlyList<ResourceLookupDto>> GetResourcesAsync(int limit = 100, CancellationToken ct = default);
}

public record CompanyLookupDto(long Id, string CompanyName);
public record ContactLookupDto(long Id, string FirstName, string LastName, string? Email);
public record ResourceLookupDto(long Id, string Name);
