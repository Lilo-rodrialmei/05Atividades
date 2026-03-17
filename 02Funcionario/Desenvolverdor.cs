using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Desenvolverdor : Funcionario
    {
        public override void Bonus()
        {
            Console.WriteLine($"O desenvolverdor ganhara um aumento");
        }
    }
}
