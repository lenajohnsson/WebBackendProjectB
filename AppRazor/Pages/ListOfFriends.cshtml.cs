using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        readonly IFriendsService _friendService;

        [BindProperty]
        public bool UseSeeds { get; set; } = true;
        public List<IFriend> Friends { get; set; }
        public int NrOfFriends { get; set; }

        [BindProperty(SupportsGet = true)]
        public string Country { get; set; }
        public List<SelectListItem> Countries { get; set; } = [];

        public int NrOfPages { get; set; }
        public int PageSize { get; set; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PreviousPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrOfVisiblePages { get; set; } = 0;
        public int FirstVisiblePage { get; set; } = 0;

        public ListOfFriendsModel(IFriendsService friendService)
        {
            _friendService = friendService;
        }

        public async Task<IActionResult> OnGetAsync(int pageNr)
        {
            ThisPageNr = pageNr;

            await LoadFriends();

            await GetCountries();

            return Page();
        }

        public async Task<IActionResult> OnPostSearchAsync()
        {
            ThisPageNr = 0;

            await LoadFriends();

            await GetCountries();

            return Page();
        }

        private async Task LoadFriends()
        {
            var response = await _friendService.ReadFriendsAsync(UseSeeds, false, null, 0, int.MaxValue);
            Friends = response.PageItems;

            if (Country == "NoAddress")
            {
                Friends = Friends
                    .Where(f => f.Address == null)
                    .ToList();
            }
            else if (!string.IsNullOrWhiteSpace(Country))
            {
                Friends = Friends
                    .Where(f => f.Address?.Country == Country)
                    .ToList();
            }

            NrOfFriends = Friends.Count;

            Friends = Friends
                .Skip(ThisPageNr * PageSize)
                .Take(PageSize)
                .ToList();

            UpdatePageination(NrOfFriends);
        }

        private async Task GetCountries()
        {
            var response = await _friendService.ReadFriendsAsync(UseSeeds, false, null, 0, int.MaxValue);

            Countries = response.PageItems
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

            Countries.Insert(0, new SelectListItem
            {
                Value = "NoAddress",
                Text = "Saknar adress"
            });
        }

        private void UpdatePageination(int nrOfItems)
        {
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);
            PreviousPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            NrOfVisiblePages = Math.Min(4, NrOfPages);
            FirstVisiblePage = Math.Min(Math.Max(0, ThisPageNr - 2), Math.Max(0, NrOfPages - 4));
        }
    }
}