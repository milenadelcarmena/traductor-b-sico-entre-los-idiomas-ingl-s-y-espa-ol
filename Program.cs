using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

class TraductorBasico
{
    static void Main()
    {
        // Diccionario inicial inglés -> español
        Dictionary<string, string> diccionario = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {"time", "tiempo"},
            {"person", "persona"},
            {"year", "año"},
            {"way", "camino"},
            {"day", "día"},
            {"thing", "cosa"},
            {"man", "hombre"},
            {"world", "mundo"},
            {"life", "vida"},
            {"hand", "mano"},
            {"part", "parte"},
            {"child", "niño"},
            {"eye", "ojo"},
            {"woman", "mujer"},
            {"place", "lugar"},
            {"work", "trabajo"},
            {"week", "semana"},
            {"case", "caso"},
            {"point", "punto"},
            {"government", "gobierno"},
            {"company", "empresa"}
        };

        while (true)
        {
            Console.WriteLine("==================== MENÚ ====================");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabras al diccionario");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            if (opcion == "0")
            {
                Console.WriteLine("Saliendo del programa. ¡Hasta luego!");
                break;
            }
            else if (opcion == "1")
            {
                TraducirFrase(diccionario);
            }
            else if (opcion == "2")
            {
                AgregarPalabra(diccionario);
            }
            else
            {
                Console.WriteLine("Opción no válida. Intente nuevamente.");
            }

            Console.WriteLine();
        }
    }

    static void TraducirFrase(Dictionary<string, string> diccionario)
    {
        Console.Write("Frase ingresada: ");
        string frase = Console.ReadLine();

        // Separar la frase en palabras y signos de puntuación
        var tokens = Regex.Matches(frase, @"[\w']+|[^\w\s]", RegexOptions.IgnoreCase);

        StringBuilder traduccion = new StringBuilder();

        foreach (Match token in tokens)
        {
            string palabra = token.Value;
            string palabraLimpia = palabra.ToLower();

            if (diccionario.ContainsKey(palabraLimpia))
            {
                string traducida = AjustarMayusculas(diccionario[palabraLimpia], palabra);
                traduccion.Append(traducida);
            }
            else
            {
                traduccion.Append(palabra);
            }

            traduccion.Append(" ");
        }

        string resultado = traduccion.ToString().Trim();
        Console.WriteLine("Traducción parcial: " + resultado);
    }

    static void AgregarPalabra(Dictionary<string, string> diccionario)
    {
        Console.Write("Ingrese la palabra en inglés: ");
        string palabraIngles = Console.ReadLine().Trim();

        if (string.IsNullOrWhiteSpace(palabraIngles))
        {
            Console.WriteLine("Palabra inválida.");
            return;
        }

        Console.Write("Ingrese su traducción al español: ");
        string traduccion = Console.ReadLine().Trim();

        if (string.IsNullOrWhiteSpace(traduccion))
        {
            Console.WriteLine("Traducción inválida.");
            return;
        }

        if (diccionario.ContainsKey(palabraIngles))
        {
            Console.WriteLine($"La palabra '{palabraIngles}' ya existe en el diccionario con la traducción '{diccionario[palabraIngles]}'. ¿Desea actualizarla? (S/N)");
            string respuesta = Console.ReadLine();
            if (!respuesta.Equals("S", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("No se modificó la palabra.");
                return;
            }
        }

        diccionario[palabraIngles] = traduccion;
        Console.WriteLine($"Palabra '{palabraIngles}' agregada/actualizada con la traducción '{traduccion}'.");
    }

    static string AjustarMayusculas(string traduccion, string original)
    {
        if (string.IsNullOrEmpty(original)) return traduccion;

        if (original.ToUpper() == original)
            return traduccion.ToUpper();

        if (char.IsUpper(original[0]))
            return char.ToUpper(traduccion[0]) + traduccion.Substring(1);

        return traduccion.ToLower();
    }
}

