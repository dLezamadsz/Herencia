using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Figura> figuras = new List<Figura>();
            while (true)
            {
                Console.WriteLine("1 - Agregar\n2 - Ver figuras\n3 - Salir");
                string n = Console.ReadLine();
                switch (n)
                {
                    default: break;
                    case "1": break;
                    case "2": break;
                }
            }
        }

        public void Agregar(List<Figura> figuras)
        {
            Console.WriteLine("Selecciona la figura que deseas agregar:\n1 - Rectángulo\n2 - Cuadrado\n3 - Círculo\n4 - Triángulo");
            string n = Console.ReadLine();

            if (n == "1")
            {
                //Rectángulo
                Console.WriteLine("Ingresa la base:");
                float b = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingresa la altura:");
                float h = int.Parse(Console.ReadLine());
                Rectangulo rect = new Rectangulo("Rectángulo",b,h);
                figuras.Add(rect);
            }
            else if(n == "2")
            {
                //Cuadrado
                Console.WriteLine("Ingresa el lado:");
                float l = int.Parse(Console.ReadLine());
                Cuadrado cuad = new Cuadrado("Cuadrado",l);
                figuras.Add(cuad);
            }
            else if (n == "3")
            {
                //Círculo
                Console.WriteLine("Ingresa el radio:");
                float r = int.Parse(Console.ReadLine());
                Circulo circ = new Circulo("Círculo", r);
                figuras.Add(circ);
            }
            else if (n == "4")
            {
                //Triángulo
                Console.WriteLine("Ingresa la base:");
                float b = int.Parse(Console.ReadLine());
                Console.WriteLine("Ingresa la altura:");
                float h = int.Parse(Console.ReadLine());
                Triangulo tri = new Triangulo("Triángulo", b, h);
                figuras.Add(tri);
            }
            else
            {
                Console.WriteLine("No se puede realizar la operación");
            }

        }

        public void VerFiguras(List<Figura> figuras)
        {
            for(int i = 0; i < figuras.Count; i++)
            {
                Console.WriteLine($"{i}. {figuras[i].GetName()} - Área: {figuras[i].Area()}u^2");
            }
        }
    }
}
