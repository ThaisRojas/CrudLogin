using Microsoft.AspNetCore.Mvc;
using ApiCrud.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authorization;

namespace ApiCrud.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private static List<Producto> productos = new List<Producto>();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(productos);
        }

        [HttpPost]
        public IActionResult Post(Producto p)
        {
            productos.Add(p);
            return Ok(p);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Producto p)
        {
            var prod = productos.FirstOrDefault(x => x.Id == id);
            if (prod == null) return NotFound();

            prod.Nombre = p.Nombre;
            prod.Precio = p.Precio;

            return Ok(prod);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var prod = productos.FirstOrDefault(x => x.Id == id);
            if (prod == null) return NotFound();

            productos.Remove(prod);
            return Ok();
        }
    }
}