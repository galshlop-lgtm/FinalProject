namespace FinalAppGS.Models;

public sealed record AuthResult(bool IsSuccess, string? ErrorMessage = null);
