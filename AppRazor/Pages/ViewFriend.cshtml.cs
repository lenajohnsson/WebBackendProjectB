using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        readonly IFriendsService _friendService;
        readonly IPetsService _petsService;
        readonly IQuotesService _quotesService;

        public IFriend Friend { get; set; }

        public ViewFriendModel(IFriendsService friendService, IPetsService petsService, IQuotesService quotesService)
        {
            _friendService = friendService;
            _petsService = petsService;
            _quotesService = quotesService;
        }

        public async Task<IActionResult> OnGetAsync(Guid friendId)
        {
            Friend = (await _friendService.ReadFriendAsync(friendId, false)).Item;

            return Page();
        }

        public async Task<IActionResult> OnPostDeletePetAsync(Guid petId, Guid friendId)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            await _petsService.DeletePetAsync(petId);

            await ReloadListAsync(friendId);
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteQuoteAsync(Guid quoteId, Guid friendId)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                return Challenge();
            }

            await _quotesService.DeleteQuoteAsync(quoteId);

            await ReloadListAsync(friendId);
            return Page();
        }

        private async Task ReloadListAsync(Guid friendId)
        {
            Friend = (await _friendService.ReadFriendAsync(friendId, false)).Item;
        }
    }
}