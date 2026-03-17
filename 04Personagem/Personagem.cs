using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public abstract class Personagem
    {
        private string Nome { get; set; }
        private int Vida { get; set; }

        public abstract void Atacar();
        public void Defender()
        {
            Console.WriteLine($"Defesa");
        } 
    }
}