using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public record CountryFriendCount(string Country, int FriendCount);
    public class FriendsOverviewModel : PageModel
    {
        readonly IAdminService _service;
        readonly IFriendsService _friendsService;
        public Models.DTO.GstUsrInfoAllDto? Info { get; set; }
        public List<CountryFriendCount>? CountryFriendCounts { get; set; }

        public FriendsOverviewModel(IAdminService service, IFriendsService friendsService)
        {
            _service = service;
            _friendsService = friendsService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Info = (await _service.GuestInfoAsync()).Item;
            CountryFriendCounts = await GetFriendCountsByCountryAsync();
            return Page();
        }

        private async Task<List<CountryFriendCount>> GetFriendCountsByCountryAsync()
        {
            var allFriends = await _friendsService.ReadFriendsAsync(true, false, null, 0, int.MaxValue);

            return allFriends.PageItems
                .GroupBy(f => f.Address?.Country ?? "Saknar adress")
                .Select(c => new CountryFriendCount(c.Key, c.Count()))
                .OrderBy(cc => cc.Country == "Saknar adress" ? 1 : 0)
                .ThenBy(cc => cc.Country)
                .ToList();
        }
    }
}