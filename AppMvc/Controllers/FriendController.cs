using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using AppMvc.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AppMvc.Controllers;

public class FriendController : Controller
{
    readonly IFriendsService _friendsService;

    public FriendController(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    public async Task<IActionResult> ListOfFriends(string? country, int pageNr = 0)
    {
        var viewModel = new ListOfFriendsViewModel()
        {
            Country = country,
            ThisPageNr = pageNr
        };

        var response = await _friendsService.ReadFriendsAsync(true, false, null, 0, int.MaxValue);

        var friends = response.PageItems;

        if (country == "NoAddress")
        {
            friends = friends
                .Where(f => f.Address == null)
                .ToList();
        }
        else if (!string.IsNullOrWhiteSpace(country))
        {
            friends = friends
                .Where(f => f.Address?.Country == country)
                .ToList();
        }

        viewModel.NrOfFriends = friends.Count;

        friends = friends
                .Skip(viewModel.ThisPageNr * viewModel.PageSize)
                .Take(viewModel.PageSize)
                .ToList();

        viewModel.Friends = friends;
        UpdatePagination(viewModel);

        viewModel.Countries = response.PageItems
                .Where(f => f?.Address?.Country != null)
                .Select(f => f.Address.Country)
                .Distinct()
                .OrderBy(c => c)
                .Select(c => new SelectListItem
                {
                    Value = c,
                    Text = c
                })
                .ToList();

        viewModel.Countries.Insert(0, new SelectListItem
        {
            Value = "NoAddress",
            Text = "Saknar adress"
        });

        return View(viewModel);
    }

    private void UpdatePagination(ListOfFriendsViewModel viewModel)
    {
        viewModel.NrOfPages = (int)Math.Ceiling((double)viewModel.NrOfFriends / viewModel.PageSize);
        viewModel.PreviousPageNr = Math.Max(0, viewModel.ThisPageNr - 1);
        viewModel.NextPageNr = viewModel.NrOfPages == 0
            ? 0
            : Math.Min(viewModel.NrOfPages - 1, viewModel.ThisPageNr + 1);
        viewModel.NrOfVisiblePages = Math.Min(10, viewModel.NrOfPages);
    }
}
