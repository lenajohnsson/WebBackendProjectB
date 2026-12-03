using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public record CityCount(string City, int FriendCount, int PetCount);
    public class FriendsPetsCitiesModel : PageModel
    {
        readonly IAdminService _service;
        readonly IFriendsService _friendsService;
        public Models.DTO.GstUsrInfoAllDto? Info { get; set; }
        public List<CityCount>? CityCounts { get; set; }
        public string? Country { get; set; }

        public FriendsPetsCitiesModel(IAdminService service, IFriendsService friendsService)
        {
            _service = service;
            _friendsService = friendsService;
        }

        public async Task<IActionResult> OnGetAsync(string? country)
        {
            Info = (await _service.GuestInfoAsync()).Item;
            Country = country;
            CityCounts = await GetFriendPetCountsByCityAsync(country);
            return Page();
        }

        private async Task<List<CityCount>> GetFriendPetCountsByCityAsync(string? country)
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
    }
}