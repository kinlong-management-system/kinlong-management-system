using Smart360.Api.Models;

namespace Smart360.Api.Services;

/// Reads the details of the person making the request from their login token.
public class CurrentUser
{
    private readonly System.Security.Claims.ClaimsPrincipal? _principal;

    public CurrentUser(IHttpContextAccessor accessor)
    {
        _principal = accessor.HttpContext?.User;
    }

    public int Id => int.TryParse(_principal?.FindFirst("sub")?.Value, out var id) ? id : 0;
    public string Role => _principal?.FindFirst("role")?.Value ?? "";
    public string Zone => _principal?.FindFirst("zone")?.Value ?? "";

    /// General Manager and Administrator can see every record.
    public bool SeesEverything => Role is Roles.GeneralManager or Roles.SystemAdministrator;

    /// Sales and Technical Managers can see everything in their own zone.
    public bool SeesWholeZone => Role is Roles.SalesManager or Roles.TechnicalManager;
}
