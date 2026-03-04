using C1ForgeBackend.Contracts;
using Google.GenAI;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace C1ForgeBackend.Services;

public class AiService(
    ILogger<AiService> log,
    IOptions<ApiOptions> options) : IAiService
{
    public async IAsyncEnumerable<string> StreamContentAsync(string prompt, CancellationToken ct = default)
    {
        await using var client = new Client(apiKey: options.Value.ApiKey);

        await foreach (var chunk in client.Models.GenerateContentStreamAsync(
                           model: "gemini-3-flash-preview",
                           contents: prompt
                       ).WithCancellation(ct))
        {
            var text = chunk.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
            yield return text;
        }
    }
}