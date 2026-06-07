using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ControleDeProdutos.Models;
using ControleDeProdutos.Seguranca;

namespace ControleDeProdutos.Controllers
{
    public class LoginController : Controller
    {
        private readonly AppDbContext _context;

        public LoginController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public async Task<IActionResult> Index()
        {
            return View();
        }


        [HttpPost("ValidarCredenciais")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ValidarCredenciais([Bind("Email,Senha")] LoginModel loginModel)
        {
            if (ModelState.IsValid)
            {
                var cripto = new Criptografia();
                loginModel.Senha = cripto.Criptografar(loginModel.Senha);

                var usuario = await _context.UsuarioModel.Where(u => u.Email == loginModel.Email && u.Senha == loginModel.Senha).FirstOrDefaultAsync();

                if(usuario != null)
                {
                    return RedirectToAction("Index", "Home");
                }
            }
            return View("Index");
        }
    }
}
