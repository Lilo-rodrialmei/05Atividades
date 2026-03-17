using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public abstract class Funcionario
    {
        private string Nome { get; set; }
        private double Salario { get; set; }

        public void trabalhar()
        {
            Console.WriteLine($"");
        }
        
        public abstract void Bonus();
    }
}