using CatalogoPersonal.Models;
using Microsoft.AspNetCore.Mvc;

namespace CatalogoPersonal.Controllers
{
    public class CatalogoController : Controller
    {
        private static List<Item> _items = new()
{
            new Item {
                Id = 1,
Titulo = "500 dias con summer",
Genero= "Romance",
Ano= 2001,
Descripcion = "Pelicula que trata sobre ..."
},

new Item
{
Id= 2,
Titulo = "John Wick",
Genero= "Accion",
Ano= 1997,
Descripcion = "Pelicula que trata sobre ..."
},
new Item
{
Id= 3,
Titulo = "Angry birds la pelicula",
Genero= "Animacion",
Ano= 2018,
Descripcion = "Pelicula que trata sobre ..."
},
new Item
{
Id= 4,
Titulo = "Lego batman la pelicula",
Genero= "Animacion",
Ano= 2020,
Descripcion = "Pelicula que trata sobre ..."
},
new Item
{
Id= 2,
Titulo = "Dragon ball la pelicula",
Genero= "Accion",
Ano= 2010,
Descripcion = "Pelicula que trata sobre ..."
},
new Item { /* Datos del videojuego NieR: Automata */ }
};

        public IActionResult Index(string? genero)
        {
            var resultado = string.IsNullOrEmpty(genero)
            ? _items
            : _items.Where(i => i.Genero == genero).ToList();
            ViewBag.Generos = _items.Select(i => i.Genero).Distinct().ToList();
            ViewBag.GeneroActual = genero;
            return View(resultado);
        }
        // Detalle
        public IActionResult Detalle(int id)
        {
            var item = _items.FirstOrDefault(i => i.Id == id);
            return item == null ? NotFound() : View(item);
        }

        // Formulario — GET
        public IActionResult Agregar()
        {
            return View();
        }
        // Formulario — POST
        [HttpPost]
        public IActionResult Agregar(Item item)
        {
            item.Id = _items.Count + 1;
            _items.Add(item);
            return RedirectToAction("Index");
        }
    }
}


