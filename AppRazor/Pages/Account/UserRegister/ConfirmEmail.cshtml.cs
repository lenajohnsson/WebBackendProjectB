using System.Text;
using System.Text.Encodings.Web;
using AppMvc.SeidoHelpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Models.Authorization;

namespace AppRazor.Pages.Account.UserRegister
{
    public class ConfirmEmailModel : PageModel
    {
        private readonly UserManager<User> _userManager;
        private readonly IEmailSender _emailSender;

        public ModelValidationResult ValidationResult { get; set; } = new ModelValidationResult(false, null, null);

        public ConfirmEmailModel(UserManager<User> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        public async Task<IActionResult> OnGet(Guid userId, string code, Uri returnUrl)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            var token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            var result = await _userManager.ConfirmEmailAsync(user, token);

            if (result.Succeeded)
            {
                return Page();
            }
            else
            {
                var identityErrors = result.Errors.Select(e => e.Description).ToList();
                ValidationResult = new ModelValidationResult(true, identityErrors, null);

                var userIdNew = await _userManager.GetUserIdAsync(user);
                var codeNew = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                codeNew = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var callbackUrl = Url.Page("/Account/UserRegister/ConfirmEmail", pageHandler: null,
                    values: new { userId = userId, code = code, returnUrl = returnUrl }, protocol: Request.Scheme);

                await _emailSender.SendEmailAsync(user.Email, "Bekräfta din epost",
                    $"Bekräfta ditt epostkonto via <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>Klicka här</a>");

                return Page();
            }
        }
    }
}