using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;
using AppMvc.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using AppMvc.SeidoHelpers;
using Models.DTO;

namespace AppMvc.Controllers;

public class FriendController : Controller
{
    readonly IFriendsService _friendsService;

    public FriendController(IFriendsService friendsService)
    {
        _friendsService = friendsService;
    }

    [HttpGet]
    public async Task<IActionResult> ListOfFriends(ListOfFriendsViewModel viewModel)
    {
        await LoadFriends(viewModel);

        await GetCountries(viewModel);

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> ListOfFriendsPost(ListOfFriendsViewModel viewModel)
    {
        await LoadFriends(viewModel);

        await GetCountries(viewModel);

        return View("ListOfFriends", viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> ViewFriend(Guid friendId)
    {
        Guid _friendId = friendId;

        var friend = await _friendsService.ReadFriendAsync(_friendId, false);

        var viewModel = new ViewFriendViewModel()
        {
            Friend = friend.Item
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> EditFriend(Guid? friendId)
    {
        var friend = await _friendsService.ReadFriendAsync(friendId.Value, false);

        var viewModel = new EditFriendViewModel()
        {
            FriendId = friend.Item.FriendId,
            FriendInput = new EditFriendViewModel.FriendIM(friend.Item)
        };
        return View(viewModel);

    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(EditFriendViewModel viewModel)
    {
        string[] keys =
        {
            "FriendInput.FirstName",
            "FriendInput.LastName",
            "FriendInput.Birthday"
        };

        if (!ModelState.IsValidPartially(out ModelValidationResult validationResult, keys))
        {
            viewModel.ValidationResult = validationResult;
            return View("EditFriend", viewModel);
        }

        var friend = (await _friendsService.ReadFriendAsync(viewModel.FriendId, false)).Item;
        friend = viewModel.FriendInput.UpdateModel(friend);
        await _friendsService.UpdateFriendAsync(new FriendCuDto(friend));

        return RedirectToAction("ViewFriend", new { friendId = viewModel.FriendId });
    }

    private async Task LoadFriends(ListOfFriendsViewModel viewModel)
    {
        var response = await _friendsService.ReadFriendsAsync(viewModel.UseSeeds, false, null, 0, int.MaxValue);
        viewModel.Friends = response.PageItems;

        if (viewModel.Country == "NoAddress")
        {
            viewModel.Friends = viewModel.Friends
                .Where(f => f.Address == null)
                .ToList();
        }
        else if (!string.IsNullOrWhiteSpace(viewModel.Country))
        {
            viewModel.Friends = viewModel.Friends
                .Where(f => f.Address?.Country == viewModel.Country)
                .ToList();
        }

        viewModel.NrOfFriends = viewModel.Friends.Count;

        viewModel.Friends = viewModel.Friends
            .Skip(viewModel.ThisPageNr * viewModel.PageSize)
            .Take(viewModel.PageSize)
            .ToList();

        UpdatePagination(viewModel);
    }

    private async Task GetCountries(ListOfFriendsViewModel viewModel)
    {
        var response = await _friendsService.ReadFriendsAsync(viewModel.UseSeeds, false, null, 0, int.MaxValue);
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
