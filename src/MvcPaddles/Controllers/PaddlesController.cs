using Microsoft.AspNetCore.Mvc;
using Pickleball.Shared.Data;

namespace MvcPaddles.Controllers;

public sealed class PaddlesController(IDapperPaddleCatalog paddleCatalog) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var paddles = await paddleCatalog.GetPaddlesAsync(cancellationToken);
        return View(paddles);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var detail = await paddleCatalog.GetPaddleDetailAsync(id, cancellationToken);
        return detail is null ? NotFound() : View(detail);
    }
}
