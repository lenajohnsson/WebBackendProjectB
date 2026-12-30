using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMvc.Models;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class HomeController : Controller
{
    readonly IAdminService _service;
    readonly IFriendsService _friendsService;

    public HomeController(IAdminService service, IFriendsService friendsService)
    {
        _service = service;
        _friendsService = friendsService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> FriendsOverview()
    {
        var viewModel = new FriendsOverviewViewModel()
        {
            Info = (await _service.GuestInfoAsync()).Item,
            CountryFriendCounts = await GetFriendCountsByCountryAsync()
        };
        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> FriendsPetsCities(string country)
    {
        var viewModel = new FriendsPetsCitiesViewModel()
        {
            Info = (await _service.GuestInfoAsync()).Item,
            Country = country,
            CityCounts = await GetFriendPetCountsByCityAsync(country)
        };
        return View(viewModel);
    }

    private async Task<List<CountryFriendCount>> GetFriendCountsByCountryAsync()
    {
        var allFriends = await _friendsService.ReadFriendsAsync(true, false, null, 0, int.MaxValue);

        return allFriends.PageItems
            .GroupBy(f => f.Address?.Country ?? "saknar adress")
            .Select(c => new CountryFriendCount(c.Key, c.Count()))
            .OrderBy(cc => cc.Country == "saknar adress" ? 1 : 0)
            .ThenBy(cc => cc.Country)
            .ToList();
    }

    private async Task<List<CityCount>> GetFriendPetCountsByCityAsync(string country)
    {
        var allFriends = await _friendsService.ReadFriendsAsync(true, false, null, 0, int.MaxValue);

        return allFriends.PageItems
            .Where(f => f.Address != null &&
                        string.Equals(f.Address.Country, country, StringComparison.OrdinalIgnoreCase))
            .GroupBy(a => a.Address.City)
            .Select(c => new CityCount(
                City: c.Key,
                FriendCount: c.Count(),
                PetCount: c.Sum(f => f.Pets?.Count ?? 0)
            ))
            .OrderBy(cc => cc.City)
            .ToList();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
