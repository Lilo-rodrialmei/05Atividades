using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Atividade_dia_16
{
    public abstract class Veiculo
    {
        private string Marca { get; set; }
        private string Modelo { get; set; }
        private int Ano { get; set; }


        public void ligar()
        {
            Console.WriteLine($"Ligar");
        }

        public void Desligar()
        {
            Console.WriteLine($"Desligar");
        }

        public abstract void Buzinar(); 
    }
}