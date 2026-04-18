using System;
using System.Collections.Generic;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Lab4_Productos_C12486.Models;

namespace Lab4_Productos_C12486.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            // Evitar que la vista reciba null: pasar una lista (vacía si no hay datos)
            return View(new List<Producto>());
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
