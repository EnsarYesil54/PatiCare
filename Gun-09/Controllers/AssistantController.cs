using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace VetTakip.Controllers;
[Authorize(Roles="Uye")]
public class AssistantController:Controller {
 public IActionResult Index()=>View();
 [HttpPost,ValidateAntiForgeryToken,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
 public IActionResult Token()=>SignIn(User,"McpToken");
}
