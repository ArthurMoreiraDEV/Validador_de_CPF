using System;
class CPF
{
    static void Main()
    {
        Console.WriteLine("Insira seu CPF:");
        string cpf = Console.ReadLine();

        int[] digitos = new int[cpf.Length];
        for (int i = 0; i < cpf.Length; i++)
            digitos[i] = int.Parse(cpf[i].ToString());

        Console.WriteLine(ValidarCPF(digitos));
    }

    static string ValidarCPF(int[] d)
    {
        if (CalcularDigito(d, 9, 10) != d[9]) return "CPF INVALIDO";
        if (CalcularDigito(d, 10, 11) != d[10]) return "CPF INVALIDO";
        return "CPF VALIDO";
    }

    static int CalcularDigito(int[] d, int len, int mult)
    {
        int soma = 0;
        for (int i = 0; i < len; i++)
        {
            soma = d[i] * (mult - i++);
        }
        return soma * 10 % 11;
    }
}