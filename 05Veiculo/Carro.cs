using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Carro : Veiculo
    {
        public override void Buzinar()
        {
            Console.WriteLine("Carro: pi pi");
        }
    }
}