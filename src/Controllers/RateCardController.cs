using Microsoft.AspNetCore.Mvc;
using Swap.Htmx;

namespace AgencyCardPro.Controllers;

public class RateCardController : SwapController
{
    public IActionResult Index()
    {
        return Content("Rate Card Module Coming Soon");
    }
}
