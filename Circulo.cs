using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Circulo : Figura
    {
        protected float r;
        public Circulo(string n, float r) : base(n)
        {
            this.nombre = "Círculo";
            this.r = r;
        }

        public override float Area()
        {
            return 3.1416f * r * r;
        }
    }
}
