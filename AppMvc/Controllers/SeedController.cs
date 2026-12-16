using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using AppMvc.Models;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace AppMvc.Controllers;

public class SeedController : Controller
{
    readonly IAdminService _adminService;

    public SeedController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet]
    public async Task<IActionResult> Seed()
    {
        var svm = new SeedViewModel() { NrOfFriends = await LoadNrOfFriendsAsync() };
        return View(svm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Seed(SeedViewModel svm)
    {
        if (svm.RemoveSeeds)
        {
            await _adminService.RemoveSeedAsync(true);
            await _adminService.RemoveSeedAsync(false);
        }
        await _adminService.SeedAsync(svm.NrOfItemsToSeed);
        return RedirectToAction("Seed", "Seed");
    }

    private async Task<int> LoadNrOfFriendsAsync()
    {
        var info = await _adminService.GuestInfoAsync();
        return info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}