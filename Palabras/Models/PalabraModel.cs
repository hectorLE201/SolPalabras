using System.ComponentModel.DataAnnotations;

namespace Palabras.Models
{
    public class PalabraModel
    {
        [Display(Name ="Palabra original")]
        [Required(ErrorMessage ="Debes ingresar al menos una palabra")]
        [StringLength(50,MinimumLength = 1, ErrorMessage = "La palabra o frase debe tener entre 1 y 50 caracteres")]

        public string PalabraOriginal { get; set; } = string.Empty;

        [Display(Name ="Palabra invertida")]
        public string PalabraInvertida { get; set; } = string.Empty;

        [Display(Name ="¿Es palíndromo?")]
        public bool EsPalindromo { get; set; }

        [Display(Name ="Longitud")]
        public int Longitud { get; set; }

        [Display(Name ="Número de vocales")]
        public int NumeroVocales { get; set; }

    }
}
