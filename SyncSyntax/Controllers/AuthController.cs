using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SyncSyntax.Models.ViewModels;

namespace SyncSyntax.Controllers
{
    public class AuthController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager; // used for user related tasks
        private readonly RoleManager<IdentityRole> _roleManager; // used for role management
        private readonly SignInManager<IdentityUser> _signInManager;

        // Register
        // Login
        // Logout

        public AuthController(
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // check validation
            if(ModelState.IsValid)
            {
                // Create IdentityUser object
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email
                };

                // create user
                var result = await _userManager.CreateAsync(user, model.Password);

                // if user created
                if(result.Succeeded)
                {
                    // If the user role exists in database
                    if(!await _roleManager.RoleExistsAsync("User")) 
                    {
                        await _roleManager.CreateAsync(new IdentityRole("User"));
                    }

                    await _userManager.AddToRoleAsync(user, "User");
                    await _signInManager.SignInAsync(user, true);

                    return RedirectToAction("Index", "Post");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if(ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(model.Email);
                
                if(user == null)
                {
                    ModelState.AddModelError("", "Email or Password is incorrect");
                    return View(model);
                }

                // lockoutOnFailure: If user give wrong password or email lock it.
                var signInResult = await _signInManager.PasswordSignInAsync(user, model.Password, true, false);
                
                if(!signInResult.Succeeded)
                {
                    ModelState.AddModelError("", "Email or Password is incorrect");
                    return View(model);
                }

                return RedirectToAction("Index", "Post");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Post");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
