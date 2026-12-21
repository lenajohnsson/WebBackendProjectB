using System.ComponentModel.DataAnnotations;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.Models
{
    public class EditAddressViewModel
    {
        public Guid FriendId { get; set; }
        public Guid AddressId { get; set; }
        public AddressIM AddressInput { get; set; }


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