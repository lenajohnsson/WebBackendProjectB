using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class SeedModel : PageModel
    {
        readonly IAdminService _adminService;

        public int NrOfFriends { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Ange antal vänner att seeda")]
        public int NrOfItemsToSeed { get; set; } = 10;

        [BindProperty]
        public bool RemoveSeeds { get; set; } = true;

        public SeedModel(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public async Task<IActionResult> OnGetAsync()
        {
            await LoadNrOfFriendsAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (RemoveSeeds)
            {
                await _adminService.RemoveSeedAsync(true);
                await _adminService.RemoveSeedAsync(false);
            }
            await _adminService.SeedAsync(NrOfItemsToSeed);
            return RedirectToPage("/Members/Seed");
        }

        private async Task LoadNrOfFriendsAsync()
        {
            var info = await _adminService.GuestInfoAsync();
            NrOfFriends = info.Item.Db.NrSeededFriends + info.Item.Db.NrUnseededFriends;
        }
    }
}
