using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Circulo : Forma
    {
        private double Raio { get; set; }

        public override void CalcularArea()
        {
            Console.WriteLine($"A area do circulo é 3.14 * Raio * Raio ");
        }
        public override void CalcularPerimetro()
        {
            Console.WriteLine($"O perimetro do circulo é 2 * 3.14 * {Raio}");
        }
    }
}