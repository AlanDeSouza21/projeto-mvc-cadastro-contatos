// Referencia o namespace System.Diagnostics 
// ? Isso traz a classe Activity (usada mais abaixo) que pertence ao assembly System.Diagnostics
using System.Diagnostics;

// Referencia o namespace Controle_contatos.Models 
// ? Normalmente traz classes como ErrorViewModel que estão no arquivo Models/ErrorViewModel.cs (ou similar)
using Controle_contatos.Models;

// Referencia o namespace Microsoft.AspNetCore.Mvc 
// ? Traz as classes base Controller, IActionResult, ViewResult, atributos como [ResponseCache], etc.
// Esse é o namespace principal do ASP.NET Core MVC
using Microsoft.AspNetCore.Mvc;

namespace Controle_contatos.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Referencia o método View() herdado da classe base Controller
            // ? Por padrão procura e renderiza o arquivo Views/Home/Index.cshtml
            return View();
        }

        public IActionResult Privacy()
        {
            // Referencia o método View() herdado da classe base Controller
            // ? Por padrão procura e renderiza o arquivo Views/Home/Privacy.cshtml
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            // Referencia a classe ErrorViewModel que está no namespace Controle_contatos.Models
            // ? Normalmente definida no arquivo Models/ErrorViewModel.cs
            // Cria uma instância dessa classe e passa como model para a view
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}