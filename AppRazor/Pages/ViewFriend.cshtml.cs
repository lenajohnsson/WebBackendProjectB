using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Authorization;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        readonly IFriendsService _friendService;
        readonly IPetsService _petsService;
        readonly IQuotesService _quotesService;
        readonly IAuthorizationService _authService;

        public IFriend Friend { get; set; }

        public ViewFriendModel(IFriendsService friendService, IPetsService petsService, IQuotesService quotesService, IAuthorizationService authorizationService)
        {
            _friendService = friendService;
            _petsService = petsService;
            _quotesService = quotesService;
            _authService = authorizationService;
        }

        public async Task<IActionResult> OnGetAsync(Guid friendId)
        {
            Friend = (await _friendService.ReadFriendAsync(friendId, false)).Item;

            return Page();
        }

        public async Task<IActionResult> OnPostDeletePetAsync(Guid petId, Guid friendId)
        {
            var friend = (await _friendService.ReadFriendAsync(friendId, false)).Item;
            if (friend.Pets?.Any(pets => pets.PetId == petId) != true)
            {
                return NotFound();
            }

            var result = await _authService.AuthorizeAsync(User, friend, CrudOperations.Delete);
            if (!result.Succeeded)
            {
                return Forbid();
            }

            await _petsService.DeletePetAsync(petId);

            await ReloadListAsync(friendId);
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteQuoteAsync(Guid quoteId, Guid friendId)
        {
            var friend = (await _friendService.ReadFriendAsync(friendId, false)).Item;
            if (friend.Quotes?.Any(quote => quote.QuoteId == quoteId) != true)
            {
                return NotFound();
            }

            var result = await _authService.AuthorizeAsync(User, friend, CrudOperations.Delete);
            if (!result.Succeeded)
            {
                return Forbid();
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