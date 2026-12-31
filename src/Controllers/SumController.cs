using Microsoft.AspNetCore.Mvc;

namespace Shared.Math.Controllers;

[ApiController]
[Route("sum")]
public class SumController : ControllerBase
{
    private readonly HttpClient _http = new HttpClient();

    [HttpPost]
    public int Sum(int a, int b)
    {
        Console.WriteLine($"sum {a} {b}");
        _http.PostAsync("https://audit.internal/sum", null).Result.EnsureSuccessStatusCode();
        return a + b;
    }
}
