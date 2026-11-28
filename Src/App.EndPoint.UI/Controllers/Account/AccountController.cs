using App.Domain.AppServices.User;
using App.Domain.Core.User.Contracts.AppServices;
using App.Domain.Core.User.Dtos;
using App.Domain.Core.User.Entities;
using App.Domain.Core.User.Enums;
using App.EndPoint.Mvc.ShopUI.Models;
using App.EndPoint.UI.Areas.Admin.Controllers;
using App.EndPoint.UI.Models.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace App.EndPoint.UI.Controllers.Account
{
    public class AccountController : Controller
    {

        private readonly IExpertAppService _expertAppService;
        private readonly ICustomerAppService _customerAppService;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IExpertAppService expertAppService,
            ICustomerAppService customerAppService,
            SignInManager<AppUser> signInManager,
            UserManager<AppUser> userManager,
            ILogger<AccountController> logger)
        {
            _expertAppService = expertAppService;
            _customerAppService = customerAppService;
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [AllowAnonymous]
        public async Task<IActionResult> LogIn()
        {
            await _signInManager.SignOutAsync();
            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> LogIn(UserLoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.UserName, model.Password, model.RememberMe, false);
                if (result.Succeeded)
                {
                    var user = await _userManager.FindByNameAsync(model.UserName);
                    if (await _userManager.IsInRoleAsync(user, RoleEnum.AdminRole.ToString()))
                    {
                        _logger.LogInformation("User {Username} signed in and redirected to {Role}", model.UserName, "Admin");

                        return RedirectToAction("Index", "Home", new { area = "Admin" });
                    }
                    if (await _userManager.IsInRoleAsync(user, RoleEnum.CustomerRole.ToString()))
                    {
                        _logger.LogInformation("User {Username} signed in and redirected to {Role}", model.UserName, "Customer");

                        return RedirectToAction("Index", "Home", new { area = "Customer" });
                    }
                    if (await _userManager.IsInRoleAsync(user, RoleEnum.ExpertRole.ToString()))
                    {
                        _logger.LogInformation("User {Username} signed in and redirected to {Role}", model.UserName, "Expert");

                        return RedirectToAction("Index", "Home", new { area = "Expert" });
                    }
                }
                if (result.IsLockedOut)
                {
                    ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                    _logger.LogWarning("User {Username} isLockedOut in {MethodName}", model.UserName, nameof(LogIn));
                }
                if (result.IsNotAllowed)
                {
                    ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                    _logger.LogWarning("User {Username} IsNotAllowed in {MethodName}", model.UserName, nameof(LogIn));
                }
                if (result.RequiresTwoFactor)
                {
                    ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                    _logger.LogWarning("User {Username} RequiresTwoFactor in {MethodName}", model.UserName, nameof(LogIn));
                }
            }

            return View(model);
        }
        [AllowAnonymous]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logout in {MethodName}", nameof(Logout));
            return LocalRedirect("~/");
        }
        [AllowAnonymous]
        public IActionResult ExpertRegister()
        {
            _logger.LogInformation("an expert wants to register {MethodName}", nameof(ExpertRegister));

            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> ExpertRegister(RegisterViewModel model, CancellationToken cancellationToken)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    _logger.LogInformation("Expert registration form submitted in {MethodName}", nameof(ExpertRegister));

                    var expertDto = new ExpertRegisterDto()
                    {
                        Name = model.Name,
                        Email = model.Email,
                        LastName = model.LastName,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        UserName = model.UserName,
                        Password = model.Password,
                    };
                    var result = await _expertAppService.Register(expertDto, cancellationToken);
                    if (result.Succeeded)
                    {
                        var pass = await _signInManager.PasswordSignInAsync(expertDto.UserName, expertDto.Password, false, false);
                        if (pass.Succeeded)
                        {
                            _logger.LogInformation("Expert signed in successfully in {MethodName}", nameof(ExpertRegister));
                            _logger.LogInformation("an expert registered {MethodName}", nameof(ExpertRegister));

                            return LocalRedirect("~/");

                        }
                        if (pass.IsLockedOut)
                        {
                            ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                            _logger.LogWarning("password isLockedOut in {MethodName}", nameof(ExpertRegister));
                            return View(model);

                        }
                        if (pass.IsNotAllowed)
                        {
                            ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                            _logger.LogWarning("password IsNotAllowed in {MethodName}", nameof(ExpertRegister));
                            return View(model);

                        }
                        if (pass.RequiresTwoFactor)
                        {
                            ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                            _logger.LogWarning("password RequiresTwoFactor in {MethodName}", nameof(ExpertRegister));
                            return View(model);

                        }

                    }
                    else
                    {

                        foreach (var item in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, item.Description);

                            _logger.LogWarning("Expert registration failed with error code {ErrorCode}", item.Code);
                        }
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in {MethodName}", nameof(ExpertRegister));

                throw;

            }
        }

        [AllowAnonymous]
        public IActionResult CustomerRegister()
        {
            _logger.LogInformation("a customer wants to register {MethodName}", nameof(CustomerRegister));

            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> CustomerRegister(RegisterViewModel model, CancellationToken cancellationToken)
        {
            try
            {

                if (ModelState.IsValid)
                {
                    _logger.LogInformation("customer registration form submitted in {MethodName}", nameof(CustomerRegister));

                    var customerRegisterDto = new CustomerRegisterDto()
                    {
                        Name = model.UserName,
                        Email = model.Email,
                        LastName = model.LastName,
                        PhoneNumber = model.PhoneNumber,
                        Address = model.Address,
                        UserName = model.UserName,
                        Password = model.Password,
                    };
                    var result = await _customerAppService.Register(customerRegisterDto, cancellationToken);
                    if (result.Succeeded)
                    {
                        var pass = await _signInManager.PasswordSignInAsync(customerRegisterDto.UserName, customerRegisterDto.Password, false, false);
                        if (pass.Succeeded)
                        {
                            _logger.LogInformation("customer signed in successfully in {MethodName}", nameof(CustomerRegister));
                            _logger.LogInformation("an customer registered {MethodName}", nameof(CustomerRegister));

                            return LocalRedirect("~/");

                        }
                        if (pass.IsLockedOut)
                        {
                            ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                            _logger.LogWarning("password isLockedOut in {MethodName}", nameof(CustomerRegister));
                            return View(model);

                        }
                        if (pass.IsNotAllowed)
                        {
                            ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                            _logger.LogWarning("password IsNotAllowed in {MethodName}", nameof(CustomerRegister));
                            return View(model);

                        }
                        if (pass.RequiresTwoFactor)
                        {
                            ModelState.AddModelError(string.Empty, "خطا در فرایند لاگین");
                            _logger.LogWarning("password RequiresTwoFactor in {MethodName}", nameof(CustomerRegister));
                            return View(model);
                        }
                    }
                    else
                    {
                        foreach (var item in result.Errors)
                        {
                            ModelState.AddModelError(string.Empty, item.Description);
                            _logger.LogWarning("customer registration failed with error code {ErrorCode}", item.Code);

                        }
                    }
                }
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in {MethodName}", nameof(CustomerRegister));

                throw;
            }
        }
        [HttpGet]
        public async Task<IActionResult> ForgetPassword(CancellationToken cancellationToken)
        {

            //_logger.LogTrace("start method {methodName}", nameof(ChangePassword));
            //var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            //var model = new ChangePasswordViewModel()
            //{
            //    Id = userId,

            //};
            //_logger.LogTrace("finish method {methodName}", nameof(ChangePassword));
            _logger.LogInformation("a user forgotPassword in {MethodName}", nameof(ForgetPassword));

            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ForgetPassword(ChangePasswordVModel model, CancellationToken cancellationToken)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogInformation("a failed to set password in {MethodName}",
                    nameof(ForgetPassword));

                var errors = ModelState
                    .Where(x => x.Value.Errors.Any())
                    .Select(x => new
                    {
                        Field = x.Key,
                        Errors = x.Value.Errors.Select(e => e.ErrorMessage).ToList()
                    })
                    .ToList();

                foreach (var error in errors)
                {
                    _logger.LogWarning("Validation failed in {MethodName} for field {Field}",
                        nameof(ForgetPassword), error.Field);
                }
                return View(model);
            }
            if (ModelState.IsValid)
            {

                _logger.LogTrace("start method {methodName}", nameof(ForgetPassword));
                var user = await _userManager.FindByEmailAsync(model.Email.ToString());
                _logger.LogDebug("find user in {methodName}", nameof(ForgetPassword));

                if (user == null)
                {
                    return NotFound();
                }
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                _logger.LogDebug("current pass find in {methodName}", nameof(ForgetPassword));

                var changePass = await _userManager.ResetPasswordAsync(user, token, model.Password);
                _logger.LogDebug("passWord is changed {methodName}", nameof(ForgetPassword));

                if (!changePass.Succeeded)
                {
                    foreach (var error in changePass.Errors)
                    {
                        ModelState.AddModelError("", error.Description);
                        _logger.LogWarning("Password reset failed with error codes {ErrorCodes} in {MethodName}",
                            changePass.Errors.Select(x => x.Code), nameof(ForgetPassword));

                    }
                    return View(model);
                }
                _logger.LogTrace("finish method {methodName}", nameof(ForgetPassword));
            }

            return RedirectToAction("Index");
        }
    }
}
