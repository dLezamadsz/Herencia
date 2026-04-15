using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Triangulo : Figura
    {
        protected float b;
        protected float h;
        public Triangulo(string n, float b, float h) : base(n)
        {
            this.nombre = "Triángulo";
            this.b = b;
            this.h = h;
        }

        public override float Area()
        {
            return (b*h)/2f;
        }
    }
}
