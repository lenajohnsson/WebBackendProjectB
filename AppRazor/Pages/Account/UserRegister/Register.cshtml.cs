using System.ComponentModel.DataAnnotations;
using System.Text;
using AppMvc.SeidoHelpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Models.Authorization;

namespace AppRazor.Pages.Account.UserRegister
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<User> _signInManager;
        private readonly UserManager<User> _userManager;
        private readonly IUserStore<User> _userStore;
        private readonly IEmailSender _emailSender;
        private readonly IUserEmailStore<User> _emailStore;

        [BindProperty]
        public UserIM RegUser { get; set; }

        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        public RegisterModel(SignInManager<User> signInManager, UserManager<User> userManager, IUserStore<User> userStore, IEmailSender emailSender)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _userStore = userStore;
            _emailSender = emailSender;

            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            _emailStore = (IUserEmailStore<User>)_userStore;
        }

        public IActionResult OnGetAsync(string returnUrl = null)
        {
            RegUser = new UserIM();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var returnUrl = Url.Content("~/Account/UserRegister/RegisterConfirmation");

            if (!ModelState.IsValidPartially(out ModelValidationResult validationResult))
            {
                ValidationResult = validationResult;
                return Page();
            }

            var user = RegUser.UpdateModel(new User());

            await _userStore.SetUserNameAsync(user, user.Email, CancellationToken.None);
            await _emailStore.SetEmailAsync(user, user.Email, CancellationToken.None);

            var result = await _userManager.CreateAsync(user, RegUser.Password);
            if (result.Succeeded)
            {
                var userId = await _userManager.GetUserIdAsync(user);
                var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var callbackUrl = Url.Page("/Account/UserRegister/ConfirmEmail", pageHandler: null,
                    values: new { userId, code, returnUrl }, protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(user.Email, "Bekräfta din epost",
                    $"Bekräfta ditt epostkonto via <a href='{callbackUrl}'>Klicka här</a>");

                if (_userManager.Options.SignIn.RequireConfirmedAccount)
                {
                    return RedirectToPage("RegisterConfirmation", new { email = user.Email, returnUrl });
                }
                else
                {
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }
            }
            else
            {
                var identityErrors = result.Errors.Select(e => e.Description).ToList();
                ValidationResult = new ModelValidationResult(true, identityErrors, null);
                return Page();
            }
        }

        private IUserEmailStore<User> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }

            return (IUserEmailStore<User>)_userStore;
        }

        public class UserIM
        {
            [Required(ErrorMessage = "Förnamn är obligatoriskt")]
            public string FirstName { get; set; }

            [Required(ErrorMessage = "Efternamn är obligatoriskt")]
            public string LastName { get; set; }

            [Required(ErrorMessage = "Epost är obligatoriskt")]
            [EmailAddress]
            [Display(Name = "Epost")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Lösenord är obligatoriskt")]
            [StringLength(100, ErrorMessage = "{0} måste vara minst {2} och max {1} tecken långt", MinimumLength = 6)]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            [Required(ErrorMessage = "Bekräfta lösenord är obligatoriskt")]
            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "Lösenordet matchar inte")]
            public string ConfirmPassword { get; set; }

            public User UpdateModel(User model)
            {
                model.FirstName = FirstName;
                model.LastName = LastName;
                model.Email = Email;
                return model;
            }

            public UserIM() { }

            public UserIM(UserIM org)
            {
                FirstName = org.FirstName;
                LastName = org.LastName;
                Email = org.Email;
            }

            public UserIM(User model)
            {
                FirstName = model.FirstName;
                LastName = model.LastName;
                Email = model.Email;
            }
        }
    }
}