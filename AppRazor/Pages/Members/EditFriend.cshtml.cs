using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class EditFriendModel : PageModel
    {
        readonly IFriendsService _friendsService;
        [BindProperty]
        public Guid FriendId { get; set; }
        [BindProperty]
        public FriendIM FriendInput { get; set; }

        public EditFriendModel(IFriendsService friendsService)
        {
            _friendsService = friendsService;
        }

        public async Task<IActionResult> OnGetAsync(Guid? friendId)
        {
            if (friendId.HasValue)
            {
                FriendId = friendId.Value;
                var friend = await _friendsService.ReadFriendAsync(friendId.Value, false);

                FriendInput = new FriendIM(friend.Item);
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (FriendInput.Birthday > DateTime.Today)
            {
                ModelState.AddModelError("FriendInput.Birthday", "Födelsedagen kan inte vara i framtiden");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var friend = (await _friendsService.ReadFriendAsync(FriendId, false)).Item;
            friend = FriendInput.UpdateModel(friend);
            await _friendsService.UpdateFriendAsync(new FriendCuDto(friend));

            return RedirectToPage("/ViewFriend", new { friendId = FriendId });
        }

        public class FriendIM
        {
            [Required(ErrorMessage = "Förnamn är obligatoriskt")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "Efternamn är obligatoriskt")]
            public string LastName { get; set; }

            [DataType(DataType.Date)]
            public DateTime? Birthday { get; set; }

            public FriendIM() { }

            public FriendIM(IFriend friend)
            {
                FirstName = friend.FirstName;
                LastName = friend.LastName;
                Birthday = friend.Birthday;
            }

            public IFriend UpdateModel(IFriend model)
            {
                model.FirstName = FirstName;
                model.LastName = LastName;
                model.Birthday = Birthday;

                return model;
            }

            public FriendCuDto CreateCuDto() => new()
            {
                FriendId = null,
                FirstName = FirstName,
                LastName = LastName,
                Birthday = Birthday
            };
        }
    }
}