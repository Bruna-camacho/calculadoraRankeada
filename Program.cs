using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a quantidade de vitórias: ");
        int vitorias = int.Parse(Console.ReadLine());

        Console.Write("Digite a quantidade de derrotas: ");
        int derrotas = int.Parse(Console.ReadLine());

        int saldo = CalcularSaldo(vitorias, derrotas);
        string nivel = DefinirNivel(vitorias);

        Console.WriteLine($"\nO Herói tem de saldo de {saldo} está no nível de {nivel}");

        Console.ReadKey(); 
    }

    static int CalcularSaldo(int vitorias, int derrotas)
    {
        return vitorias - derrotas;
    }

    static string DefinirNivel(int vitorias)
    {
        if (vitorias <= 10)
            return "Ferro";
        else if (vitorias >= 11 && vitorias <= 20)
            return "Bronze";
        else if (vitorias >= 21 && vitorias <= 50)
            return "Prata";
        else if (vitorias >= 51 && vitorias <= 80)
            return "Ouro";
        else if (vitorias >= 81 && vitorias <= 90)
            return "Diamante";
        else if (vitorias >= 91 && vitorias <= 100)
            return "Lendário";
        else
            return "Imortal";
    }
}
