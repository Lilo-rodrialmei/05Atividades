using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Gerente : Funcionario
    {
         public override void Bonus()
        {
            Console.WriteLine($"O gerente ganhara um aumento");
        }
    }
}