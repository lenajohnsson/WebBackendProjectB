using System.ComponentModel.DataAnnotations;
using AppMvc.SeidoHelpers;
using Models.DTO;
using Models.Interfaces;

namespace AppMvc.Models
{
    public class EditFriendViewModel
    {
        public Guid FriendId { get; set; }
        public FriendIM FriendInput { get; set; }
        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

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