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
    readonly IAddressesService _addressesService;
    readonly IPetsService _petsService;
    readonly IQuotesService _quotesService;

    public FriendController(IFriendsService friendsService, IAddressesService addressesService, IPetsService petsService, IQuotesService quotesService)
    {
        _friendsService = friendsService;
        _addressesService = addressesService;
        _petsService = petsService;
        _quotesService = quotesService;
    }

    [HttpGet]
    public async Task<IActionResult> ListOfFriends(ListOfFriendsViewModel viewModel)
    {
        await LoadFriends(viewModel);

        await GetCountries(viewModel);

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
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
    public async Task<IActionResult> SaveFriend(EditFriendViewModel viewModel)
    {
        string[] keys =
        {
            "FriendInput.FirstName",
            "FriendInput.LastName",
            "FriendInput.Birthday"
        };

        if (viewModel.FriendInput.Birthday > DateTime.Today)
        {
            ModelState.AddModelError("FriendInput.Birthday", "Födelsedagen kan inte vara i framtiden");
        }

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

    [HttpGet]
    public async Task<IActionResult> EditAddress(Guid? friendId)
    {
        var friend = await _friendsService.ReadFriendAsync(friendId.Value, false);

        var viewModel = new EditAddressViewModel
        {
            FriendId = friend.Item.FriendId
        };

        if (friend.Item.Address != null)
        {
            viewModel.AddressInput = new EditAddressViewModel.AddressIM(friend.Item.Address);
            viewModel.AddressId = friend.Item.Address.AddressId;
        }
        else
        {
            viewModel.AddressInput = new EditAddressViewModel.AddressIM();
        }

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveAddress(EditAddressViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View("EditAddress", viewModel);
        }

        if (viewModel.AddressId != Guid.Empty)
        {
            var address = (await _addressesService.ReadAddressAsync(viewModel.AddressId, false)).Item;
            address = viewModel.AddressInput.UpdateModel(address);
            await _addressesService.UpdateAddressAsync(new AddressCuDto(address));
        }
        else
        {
            var newAddress = await _addressesService.CreateAddressAsync(viewModel.AddressInput.CreateCuDto());
            var friend = (await _friendsService.ReadFriendAsync(viewModel.FriendId, false)).Item;
            var friendDto = new FriendCuDto(friend)
            {
                AddressId = newAddress.Item.AddressId
            };
            await _friendsService.UpdateFriendAsync(friendDto);
        }

        return RedirectToAction("ViewFriend", new { friendId = viewModel.FriendId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePet(Guid petId, Guid friendId)
    {
        await _petsService.DeletePetAsync(petId);

        return RedirectToAction("ViewFriend", new { friendId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteQuote(Guid quoteId, Guid friendId)
    {
        await _quotesService.DeleteQuoteAsync(quoteId);

        return RedirectToAction("ViewFriend", new { friendId });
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
        viewModel.NrOfVisiblePages = Math.Min(4, viewModel.NrOfPages);
        viewModel.FirstVisiblePage = Math.Min(Math.Max(0, viewModel.ThisPageNr - 2),
                                    Math.Max(0, viewModel.NrOfPages - 4));
    }
}
