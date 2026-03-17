using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public abstract class Animal
    {

        private string Nome { get; set; }
        private int idade { get; set; }

        public void Comer()
        {
            Console.WriteLine($"{Nome} está comendo");
        }
        public void Dormir()
        {
            Console.WriteLine($"{Nome} está dormindo");
        }
        public abstract void FazerSom(string nome);

    }
}