using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Models.DTO;
using Models.Interfaces;
using Services.Interfaces;

namespace AppRazor.Pages
{
    public class EditAddressModel : PageModel
    {
        readonly IFriendsService _friendService;
        readonly IAddressesService _addressesService;


        [BindProperty]
        public Guid FriendId { get; set; }

        [BindProperty]
        public Guid AddressId { get; set; }

        [BindProperty]
        public AddressIM AddressInput { get; set; }

        public EditAddressModel(IFriendsService friendService, IAddressesService addressesService)
        {
            _friendService = friendService;
            _addressesService = addressesService;
        }

        public async Task<IActionResult> OnGetAsync(Guid? friendId)
        {
            FriendId = friendId.Value;
            var friend = await _friendService.ReadFriendAsync(friendId.Value, false);

            if (friend.Item.Address != null)
            {
                AddressInput = new AddressIM(friend.Item.Address);
                AddressId = friend.Item.Address.AddressId;
            }
            else
            {
                AddressInput = new AddressIM();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            if (AddressId != Guid.Empty)
            {
                var address = (await _addressesService.ReadAddressAsync(AddressId, false)).Item;
                address = AddressInput.UpdateModel(address);
                await _addressesService.UpdateAddressAsync(new AddressCuDto(address));
            }
            else
            {
                var newAddress = await _addressesService.CreateAddressAsync(AddressInput.CreateCuDto());
                var friend = (await _friendService.ReadFriendAsync(FriendId, false)).Item;
                var friendDto = new FriendCuDto(friend)
                {
                    AddressId = newAddress.Item.AddressId
                };
                await _friendService.UpdateFriendAsync(friendDto);
            }

            return RedirectToPage("/ViewFriend", new { friendId = FriendId });
        }

        public class AddressIM
        {
            [Required(ErrorMessage = "Postadress är obligatoriskt")]
            public string StreetAddress { get; set; }

            [Required(ErrorMessage = "Postnummer är obligatoriskt")]
            public int? ZipCode { get; set; }

            [Required(ErrorMessage = "Stad är obligatoriskt")]
            public string City { get; set; }

            [Required(ErrorMessage = "Land är obligatoriskt")]
            public string Country { get; set; }

            public AddressIM() { }

            public AddressIM(IAddress address)
            {
                StreetAddress = address.StreetAddress;
                ZipCode = address.ZipCode;
                City = address.City;
                Country = address.Country;
            }

            public IAddress UpdateModel(IAddress model)
            {
                model.StreetAddress = StreetAddress;
                model.ZipCode = ZipCode.Value;
                model.City = City;
                model.Country = Country;

                return model;
            }

            public AddressCuDto CreateCuDto() => new()
            {
                AddressId = null,
                StreetAddress = StreetAddress,
                ZipCode = ZipCode.Value,
                City = City,
                Country = Country
            };
        }
    }
}