using Microsoft.AspNetCore.Mvc;
using Palabras.Models;
using Palabras.Helpers;

namespace Palabras.Controllers
{
    public class PalabrasController : Controller
    {
        public IActionResult Index()
        {
            //Modelo para la vista, aunque en este caso no se le asignan valores específicos, ya que la vista se encargará de procesar la palabra ingresada por el usuario.
            var model = new PalabraModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Invertir(PalabraModel model)
        {
            //Validamos que el modelo sea el correcto (Que hayan ingresado una palabra)
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }
            //Validamos que no esté vacío
            if (string.IsNullOrWhiteSpace(model.PalabraOriginal))
            {
                return View("Index", model);
            }

            //Lógica de inversión (ESto se podría separar en un servicio o helper para mantener el controlador más limpio, pero lo dejo aquí para que sea más fácil de entender)
            string palabra = model.PalabraOriginal.Trim();

            //Aquí podríamos usar el método que prefiramos para invertir la palabra, pero tomamos ahora el más eficiente
            model.PalabraInvertida = InversorHelper.InvertirPalabraStringBuilder(palabra);

            //Calculamos las información adicional de la palabra
            model.EsPalindromo = InversorHelper.EsPalindromo(palabra);
            model.Longitud = palabra.Length;
            model.NumeroVocales = InversorHelper.ContarVocales(palabra);

            //Para que no se pierda la palabra original
            model.PalabraOriginal = palabra;

            return View("Index", model);
        }


        [HttpGet]
        public IActionResult InvertirFrase(string frase) 
        {
            if (String.IsNullOrWhiteSpace(frase))
            {
                return Json(new { error = "Ingrese una frase válida"});
            }
            string resultado = InversorHelper.InvertirFrase(frase);
            return Json(new { original = frase, invertida = resultado });
        }

        //Palabra/ApiInvertir(para consumo desde json)
        [HttpGet]
        public IActionResult ApiInvertir(string palabra) 
        {
            if (String.IsNullOrWhiteSpace(palabra))
            {
                return BadRequest(new { error = "Ingrese una palabra válida"});
            }

            var resultado = new            
            {
                original = palabra,
                invertida = InversorHelper.InvertirPalabraStringBuilder(palabra),
                esPalindromo = InversorHelper.EsPalindromo(palabra),
                longitud = palabra.Length,
                numeroVocales = InversorHelper.ContarVocales(palabra)
            };

            return Ok(resultado);
        }

    }
}
