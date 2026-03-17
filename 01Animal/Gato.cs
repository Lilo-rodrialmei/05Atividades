using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
     public class Gato : Animal
    {
        public override void FazerSom (string nome)
        {
            Console.WriteLine($"{nome}: Miau Miau");
        }
    }
}