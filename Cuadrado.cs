using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Cuadrado : Rectangulo
    {
        protected float l;
        public Cuadrado(string n, float l) : base(n,l,l)
        {
            this.nombre = "Cuadrado";
            this.l = l;
        }

        public override float Area()
        {
            return l*l;
        }
    }
}
