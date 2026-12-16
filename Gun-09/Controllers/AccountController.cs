using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
namespace VetTakip.Controllers;
public class AccountController(SignInManager<IdentityUser> signIn, UserManager<IdentityUser> users) : Controller {
 public IActionResult Denied()=>StatusCode(403,"Bu sayfaya erişim yetkiniz yok.");
 public IActionResult Register()=>View();
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterInput input){if(!ModelState.IsValid)return View(input);var user=new IdentityUser{UserName=input.Email,Email=input.Email};var result=await users.CreateAsync(user,input.Password);if(result.Succeeded){await users.AddToRoleAsync(user,"Uye");await signIn.SignInAsync(user,false);return RedirectToAction("Index","Home");}foreach(var error in result.Errors)ModelState.AddModelError("",error.Description);return View(input);}
 public IActionResult Login(string? returnUrl=null){ViewBag.ReturnUrl=returnUrl;return View();}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginInput input,string? returnUrl=null){if(!ModelState.IsValid)return View(input);var result=await signIn.PasswordSignInAsync(input.Email,input.Password,input.RememberMe,false);if(result.Succeeded)return Url.IsLocalUrl(returnUrl)?LocalRedirect(returnUrl!):RedirectToAction("Index","Home");ModelState.AddModelError("","E-posta veya parola hatalı.");return View(input);}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await signIn.SignOutAsync();return RedirectToAction("Index","Home");}
}
public class RegisterInput{[Required,EmailAddress]public string Email{get;set;}="";[Required,MinLength(6),DataType(DataType.Password)]public string Password{get;set;}="";[Required,Compare(nameof(Password)),DataType(DataType.Password)]public string ConfirmPassword{get;set;}="";}
public class LoginInput{[Required,EmailAddress]public string Email{get;set;}="";[Required,DataType(DataType.Password)]public string Password{get;set;}="";public bool RememberMe{get;set;}}
