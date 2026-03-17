using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public class Guerreiro : Personagem 
    {
        public override void Atacar()
        {
            Console.WriteLine($"Role 1/20 para ver o ataque do seu guerreiro ");
        }
    }
}