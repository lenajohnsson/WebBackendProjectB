using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.Models;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class HomeController : Controller
{
    readonly IAddressesService _addressesService;
    readonly IAdminService _service;

    public HomeController(IAddressesService addressesService, IAdminService service)
    {
        _addressesService = addressesService;
        _service = service;
    }
    public async Task<IActionResult> Index()
    {
        return View();
    }

    public async Task<IActionResult> FriendsOverview()
    {
        var viewModel = new FriendsOverviewViewModel()
        {
            Info = (await _service.GuestInfoAsync()).Item,
            CountryCounts = await CountryCountsAsync()
        };
        return View(viewModel);
    }

    private async Task<List<CountryCount>> CountryCountsAsync()
    {
        var first = await _addressesService.ReadAddressesAsync(true, true, null, 0, 1);
        var all = await _addressesService.ReadAddressesAsync(true, true, null, 0, first.DbItemsCount);

        return all.PageItems
            .GroupBy(a => a.Country)
            .Select(c => new CountryCount(c.Key, c.Count()))
            .OrderBy(cc => cc.Country)
            .ToList();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
