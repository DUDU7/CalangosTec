using CalangosTec.Data; 
using CalangosTec.Models;
using CalangosTec.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Microsoft.EntityFrameworkCore;

namespace CalangosTec.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // 1. Criamos a variável do banco

        // 2. Injetamos o banco no construtor (igual fizemos nos outros controllers)
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            // --- MÉTRICAS GERAIS (O que já tínhamos) ---
            ViewBag.TotalDoadores = _context.Doadores.Count();
            ViewBag.TotalFuncionarios = _context.Funcionarios.Count();

            // Usamos (int?) para evitar erro se o banco estiver vazio (retorna nulo em vez de quebrar)
            ViewBag.TotalEntradas = _context.Doacoes.Sum(d => (int?)d.Quantidade) ?? 0;
            ViewBag.TotalSaidas = _context.Saidas.Sum(s => (int?)s.Quantidade) ?? 0;

            ViewBag.SaldoEstoque = ViewBag.TotalEntradas - ViewBag.TotalSaidas;

            // --- NOVO: FEED DE ATIVIDADES RECENTES ---

            // Buscar as 5 últimas doações, trazendo o nome do Doador junto
            ViewBag.RecentDoacoes = _context.Doacoes
                .Include(d => d.Doador) // Junta com a tabela Doador
                .OrderByDescending(d => d.DataDoacao) // Ordena do mais novo pro mais velho
                .Take(5) // Pega só 5
                .ToList();

            // Buscar as 5 últimas saídas, trazendo o nome do Donatário junto
            ViewBag.RecentSaidas = _context.Saidas
                .Include(s => s.Donatario)
                .OrderByDescending(s => s.DataSaida)
                .Take(5)
                .ToList();

            // Simulando um status da equipe (em um sistema real, isso viria de login/logout)
            ViewBag.EquipeOnline = _context.Funcionarios.Take(3).ToList();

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