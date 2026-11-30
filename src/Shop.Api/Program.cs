using Shop.Api;

var app = WebApplication.Create(args);
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/demo", () => Results.Ok(new
{
    price = 120,
    quantity = 2,
    total = OrderCalculator.Total(120m, 2)
}));
app.Run();