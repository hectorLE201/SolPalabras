using System.Text;

namespace Palabras.Helpers
{
    public static class InversorHelper
    {
        //La palabra se invierte usando Array.Reverse, pero también se podría usar un StringBuilder para construir la palabra invertida de manera más eficiente.
        public static string InvertirPalabraReverse(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return palabra;

            char[] caracteres = palabra.ToCharArray();
            Array.Reverse(caracteres);
            return new string(caracteres);
        }

        //Esta la invierte de forma "manual" con un ciclo for, recorriendo la palabra desde el final hasta el principio y construyendo un nuevo string con los caracteres en orden invertido.
        public static string InvertirPalabraManual(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return palabra;

            char[] resultado = new char[palabra.Length];
            for (int i = 0; i < palabra.Length; i++)
            {
                resultado[i] = palabra[palabra.Length - 1 - i];
            }
            return new string(resultado);
        }

        //Este método utiliza un StringBuilder para construir la palabra invertida de manera más eficiente, evitando la creación de múltiples objetos string intermedios.
        public static string InvertirPalabraStringBuilder(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return palabra;
            StringBuilder sb = new StringBuilder(palabra.Length);
            for (int i = palabra.Length - 1; i >= 0; i--)
            {
                sb.Append(palabra[i]);
            }
            return sb.ToString();

        }

        public static bool EsPalindromo(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return false;

            string palabraOriginal = palabra.ToLower();
            //string palabraSinEspacios = palabra.Replace(" ", "").ToLower();
            string palabraInvertida = InvertirPalabraReverse(palabraOriginal);
            return palabraOriginal == palabraInvertida;
        }

        public static int ContarVocales(string palabra)
        {
            if (string.IsNullOrEmpty(palabra))
                return 0;

            
            int contador = 0;
            char[] vocales = { 'a', 'e', 'i', 'o', 'u', 'á', 'é', 'í', 'ó', 'ú' };
            //Las pasamos a minúscula para que la comparación sea insensible a mayúsculas y minúsculas, y luego recorremos cada carácter de la palabra, incrementando el contador cada vez que encontramos una vocal.
            foreach (char c in palabra.ToLower())
            {
                if (vocales.Contains(c))
                {
                    contador++;
                }
            }
            return contador;
        }

        public static string InvertirFrase(string frase)
        {
            if (string.IsNullOrEmpty(frase))
                return frase;
            string[] palabras = frase.Split(' ');
            //Array.Reverse(palabras); Esta es la versión corta
            for (int i = 0; i < palabras.Length; i++)
            {
                palabras[i] = InvertirPalabraReverse(palabras[i]);
            }
            return string.Join(" ", palabras);
        }
    }
}
