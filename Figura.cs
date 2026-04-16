using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal abstract class Figura
    {
        protected string nombre;

        public Figura(string n)
        {
            this.nombre = n;
        }
        public string GetName()
        {
            return nombre;
        }
        public abstract float Area();
    }
}
