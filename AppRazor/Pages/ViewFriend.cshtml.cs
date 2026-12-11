using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class ViewFriendModel : PageModel
    {
        readonly IFriendsService _friendService;

        public IFriend Friend { get; set; }

        public ViewFriendModel(IFriendsService friendService)
        {
            _friendService = friendService;
        }

        public async Task<IActionResult> OnGetAsync(Guid friendId)
        {
            Friend = (await _friendService.ReadFriendAsync(friendId, false)).Item;

            return Page();
        }
    }
}