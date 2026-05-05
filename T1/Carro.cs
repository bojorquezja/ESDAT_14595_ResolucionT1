using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T1
{
    internal class Carro{
        public string marca { get; set; }
        public int puertas { get; set; }
        public double ccmotor { get; set; }

        public Carro(string marca, int puertas, double ccmotor){
            this.marca = marca;
            this.puertas =puertas;
            this.ccmotor = ccmotor;
        }

        public override string ToString(){
            return $"{marca} ({ccmotor} cc)";
        }
    }
}
