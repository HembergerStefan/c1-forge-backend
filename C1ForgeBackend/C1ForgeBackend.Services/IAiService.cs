namespace C1ForgeBackend.Services;

public interface IAiService
{
    IAsyncEnumerable<string> StreamContentAsync(string prompt, CancellationToken ct = default);
}