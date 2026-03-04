namespace C1ForgeBackend.Contracts;

using System.ComponentModel.DataAnnotations;

public sealed class ApiOptions
{
    [Required]
    public string ApiKey { get; init; } = "";
}