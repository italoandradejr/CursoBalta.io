using ControleDeProdutos.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace ControleDeProdutos.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            ViewBag.ProdutosCadastrados = _context.ProdutoModel.Count();
            ViewBag.TotalProdutosEstoque = _context.ProdutoModel.Sum(o=>o.QuantidadeEmEstoque);
            ViewBag.EstoqueBaixo = _context.ProdutoModel.Where(x=>x.QuantidadeEmEstoque <3).ToList().Take(3);
            ViewBag.AjustarEstrategiaVenda = _context.ProdutoModel.Where(o=>o.QuantidadeEmEstoque > 10).ToList().Take(3);

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
