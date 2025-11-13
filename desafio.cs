using System;

class Program
{

    static void Main()
    {
        string[] nomes = { "1", "2", "3", "4", "5", "6", "7", "8", "9", "10" };
    
        Console.WriteLine("digite o nome que deseja buscar: ");
        string nomeBuscado = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < nomes.Length; i++)
        {
            if (nomes[i].Equals(nomeBuscado, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Encontra-se na posição: " + i);
                encontrado = true;
                break;
            }
        } 
   
         if (!encontrado)
        {
         Console.WriteLine("Nome não encontrado.");
        }
    }
}