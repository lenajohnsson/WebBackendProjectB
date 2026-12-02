using System.Runtime.InteropServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public record CountryCount(string Country, int Count);
    public class FriendsOverviewModel : PageModel
    {
        readonly IAdminService _service;
        readonly IAddressesService _addressesService;
        public Models.DTO.GstUsrInfoAllDto Info { get; set; }
        public List<CountryCount> CountryCounts { get; set; }

        public FriendsOverviewModel(IAdminService service, IAddressesService addressesService)
        {
            _service = service;
            _addressesService = addressesService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            Info = (await _service.GuestInfoAsync()).Item;
            CountryCounts = await CountryCountsAsync();
            return Page();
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
    }
}