using C1ForgeBackend.Services;
using Microsoft.AspNetCore.Mvc;

namespace C1ForgeBackend.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AiController(IAiService aiService) : ControllerBase
{
    [HttpGet]
    public async Task Get(CancellationToken ct)
    {
        const string prompt = "Erkläre mir in drei Sätzen, wie maschinelles Lernen funktioniert.";

        Response.Headers.ContentType = "text/event-stream";
        Response.Headers.CacheControl = "no-cache";

        await foreach (var chunk in aiService.StreamContentAsync(prompt, ct))
        {
            await Response.WriteAsync($"data: {chunk}\n\n", ct);
            await Response.Body.FlushAsync(ct);
        }
    }
}