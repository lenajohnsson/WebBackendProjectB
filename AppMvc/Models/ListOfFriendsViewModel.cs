using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Models.Interfaces;

namespace AppMvc.Models
{
    public class ListOfFriendsViewModel
    {
        [BindProperty]
        public bool UseSeeds { get; set; } = true;
        public List<IFriend> Friends { get; set; } = [];
        public int NrOfFriends { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? Country { get; set; }
        public List<SelectListItem> Countries { get; set; } = [];

        public int NrOfPages { get; set; }
        public int PageSize { get; set; } = 10;
        public int ThisPageNr { get; set; } = 0;
        public int PreviousPageNr { get; set; } = 0;
        public int NextPageNr { get; set; } = 0;
        public int NrOfVisiblePages { get; set; } = 0;
    }
}