using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dia07_ExtraMetodos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine();
            Console.WriteLine("=== EL PRESUPUESTADOR ===");
            Console.WriteLine();

            double alto = 2.0;
            double longitud = 9.0;
            double precio = 15.0;

            //Llamar a los métodos

            double areaMuro = CalcularAreaMuro(longitud, alto);
            Console.WriteLine("Área: " + areaMuro + " m²");

            double coste = CalcularCoste(areaMuro, precio);
            Console.WriteLine("Coste de muro: " + coste + "EUR/m²");

            string clasificacion = ClasificarMuro(longitud);
            Console.WriteLine("Clasificación: " + clasificacion);

            MostrarSeparador();

            MostrarFichaMuro("Muro de Fachada Norte", longitud, alto, precio);
            MostrarFichaMuro("Muro de Fachada Sur", 18, alto, precio);
            MostrarFichaMuro("Muro de Fachada Este", longitud, 5, precio);
        }

        static double CalcularAreaMuro(double longitud, double alto)
        {
            return longitud * alto;

        }

        static double CalcularCoste(double areaMuro, double precio)
        {
            return areaMuro * precio;
        }

        static string ClasificarMuro(double longitud)
        {
            if (longitud < 3)
                return "Muro corto";
            else if (longitud < 6)
                return "Muro medio";
            else return "Muro largo";
        }

        static void MostrarSeparador()
        {
            Console.WriteLine();
            Console.WriteLine("===================");
            Console.WriteLine();
        }

        static void MostrarFichaMuro(string nombre, double longitud, double alto, double precio)
        {
            Console.WriteLine();
            Console.WriteLine("=== FICHA: " + nombre + " ===");
            Console.WriteLine();
            Console.WriteLine("Área: " + CalcularAreaMuro(longitud, alto) + " m²");
            Console.WriteLine("Precio: " + CalcularCoste((CalcularAreaMuro(longitud, alto)), precio) + " EUR");
            Console.WriteLine("Clasificación: " + ClasificarMuro(longitud));

        } 



    }
}
