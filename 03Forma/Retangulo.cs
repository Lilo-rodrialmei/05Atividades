using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Retangulo : Forma
    {
        private double Largura { get; set; }
        private double Altura { get; set; }

        public override void CalcularArea()
        {
            Console.WriteLine($"A area do retangulo é Largura * Altura");
        } 
              public override void CalcularPerimetro()
        {
            Console.WriteLine($"O perimetro do retangulo é Largura + Altura");
        } 
    }
}

