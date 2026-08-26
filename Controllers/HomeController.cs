using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using DesenvolvendoUmaAplicaçãoWebMVC.Models;

namespace DesenvolvendoUmaAplicaçãoWebMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        var clientes = new List<Cliente>
        {
            new(1, "Ana Souza", "123.456.789-01", "ana@email.com", "Mel"),
            new(2, "Bruno Lima", "234.567.890-12", "bruno@email.com", "Thor"),
            new(3, "Carla Mendes", "345.678.901-23", "carla@email.com", "Luna"),
            new(4, "Diego Alves", "456.789.012-34", "diego@email.com", "Nina"),
            new(5, "Elaine Costa", "567.890.123-45", "elaine@email.com", "Bidu")
        };

        var fornecedores = new List<Fornecedor>
        {
            new(1, "Pet Farma", "12.345.678/0001-90", "contato@petfarma.com"),
            new(2, "Mundo Animal", "23.456.789/0001-01", "contato@mundoanimal.com"),
            new(3, "Casa dos Pets", "34.567.890/0001-12", "contato@casadospets.com"),
            new(4, "Vet Suprimentos", "45.678.901/0001-23", "contato@vetsuprimentos.com"),
            new(5, "Distribuidora Bicho Feliz", "56.789.012/0001-34", "contato@bichofeliz.com")
        };

        ViewBag.Clientes = clientes;
        ViewBag.Fornecedores = fornecedores;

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
