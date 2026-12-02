using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ListOfFriendsModel : PageModel
    {
        readonly IFriendsService _service;

        public ListOfFriendsModel(IFriendsService service)
        {
            _service = service;
        }

        [BindProperty]
        public bool UseSeeds { get; set; } = true;

        public List<IFriend> Friends { get; set; }
        public int NrOfFriends { get; set; }

        public int NrOfPages { get; set; }
        public int PageSize { get; set; } = 5;
        public int ThisPageNr { get; set; } = 0;
        public int PreviousPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrOfVisiblePages { get; set; } = 0;

        public async Task<IActionResult> OnGetAsync(int pageNr)
        {
            ThisPageNr = pageNr;

            var response = await _service.ReadFriendsAsync(UseSeeds, false, null, ThisPageNr, PageSize);
            Friends = response.PageItems;
            NrOfFriends = response.DbItemsCount;

            UpdatePageination(response.DbItemsCount);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var response = await _service.ReadFriendsAsync(UseSeeds, false, null, ThisPageNr, PageSize);
            Friends = response.PageItems;
            NrOfFriends = response.DbItemsCount;

            UpdatePageination(response.DbItemsCount);
            return Page();
        }

        private void UpdatePageination(int nrOfItems)
        {
            NrOfPages = (int)Math.Ceiling((double)nrOfItems / PageSize);
            PreviousPageNr = Math.Max(0, ThisPageNr - 1);
            NextPageNr = Math.Min(NrOfPages - 1, ThisPageNr + 1);
            NrOfVisiblePages = Math.Min(10, NrOfPages);
        }
    }
}