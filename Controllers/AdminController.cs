using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AdminController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    // Gerenciar usuarios
    public async Task<IActionResult> Usuarios()
    {
        var usuarios = _userManager.Users.ToList();
        var rolesPorUsuario = new Dictionary<string,string>();

        foreach(var usuario in usuarios)
        {
            var roles = await _userManager.GetRolesAsync(usuario); 
            var role = roles.FirstOrDefault() ?? "Sem Perfil";
            rolesPorUsuario.Add(usuario.Id, role);
        }
        ViewBag.RolesUsuarios = rolesPorUsuario;
        return View(usuarios);
    }

    // Gerenciar roles
    public async Task<IActionResult> Roles()
    {
        var roles = _roleManager.Roles.ToList();
        return View(roles);
    }

    public async Task<IActionResult> ExcluirUsuario(string id)
    {
        var usuario = await _userManager.FindByIdAsync(id);
        if (usuario != null)
        {
            var resultado = await _userManager.DeleteAsync(usuario);
            if (resultado.Succeeded)
            {
                return RedirectToAction("Usuarios");
            }
            else
            {
                ModelState.AddModelError("","Erro ao Excluir o usuário.");
            }
        }
        else
        {
            ModelState.AddModelError("","Usuário não encontrado.");
        }
        return RedirectToAction("Usuarios");
    }
}