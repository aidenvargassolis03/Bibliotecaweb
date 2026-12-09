
using Bibliotecaweb.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using System.Linq;


namespace Bibliotecaweb.Controllers
{
    public class UsuariosController : Controller
    {
        private static List<Usuario> usuarios = new List<Usuario>()
        {
            new Usuario
            {
                Id = "301230456",
                Nombre = "Carlos",
                Apellidos = "Rodriguez Mora",
                Telefono = "88881234",
                Activo = true
            },
            new Usuario
            {
                Id = "204560789",
                Nombre = "Maria",
                Apellidos = "Fernandez Solis",
                Telefono = "87775678",
                Activo = true
            },
            new Usuario
            {
                Id = "109870654",
                Nombre = "Andres",
                Apellidos = "Vargas Lopez",
                Telefono = "89994567",
                Activo = false
            }
        };

        [HttpGet]
        public IActionResult Index()
        {
            return View(usuarios);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Crear(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                usuarios.Add(usuario);
                return RedirectToAction("Index");
            }
            return View(usuario);
        }


        [HttpGet]
        public IActionResult BuscarPorId(string id)
        {
            var resultado = usuarios
                .Where(u => u.Id == id)
                .ToList();

            return View("Buscar", resultado);
        }

        [HttpGet]
        public IActionResult BuscarPorNombre(string nombre)
        {
            var resultado = usuarios
                .Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return View("Buscar", resultado);
        }

        [HttpGet]
        public IActionResult Buscar()
        {
            return View("Buscar", new List<Usuario>()); 
        }

    }
}

