using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOERÍA_DE_PILAS_SEM4
{
    internal class Nodo
    {
        private int dato;
        private Nodo sgnt;

        public int Dato { get => dato; set => dato = value; }
        internal Nodo Sgnt { get => sgnt; set => sgnt = value; }
    }
}
