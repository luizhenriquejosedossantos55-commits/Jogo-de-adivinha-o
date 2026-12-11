using System;

namespace aleatory.Models

{
   public class Aleatory
    {
        public int Numero { get; set; }

        public int NumAleatory { get; set; }

        public void Randon()
        {
            int NumAleatory = Random.Shared.Next(1, 101);

            Console.WriteLine(NumAleatory);
        }

        public void Verificar(int Numero, int NumAleatory)
        {
            if(Numero == NumAleatory)
            {
                Console.WriteLine("Parabéns, Você acertou!");
            }

            else if(Numero > NumAleatory)
            {
                Console.WriteLine("Alto");
            }

            else
            {
                Console.WriteLine("Baixo");
            }
        }
    }

}