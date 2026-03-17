using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Cachorro : Animal
    {
        public override void FazerSom (string Nome)
        {
            Console.WriteLine($"{Nome}: Au Au");
        }
    }
}