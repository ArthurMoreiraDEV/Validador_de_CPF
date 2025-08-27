using System;
class CPF
{
    static void Main(string[] args)
    {
        Console.WriteLine("insira seu cpf:");
        string cpf = Console.ReadLine();
        int[] digito = new int[cpf.Length];
        for (int i = 0; i < cpf.Length; i++)
        {
            digito[i] = int.Parse(cpf[i].ToString());
        }
        Console.WriteLine("{0}",Calculo1D(digito));
    }
    static string Calculo1D(int[] digito)
    {
        int somav1 = 0, m;
        for (int a = 0, i = 10; a < 9; a++, i--)
        {
            m = digito[a] * i;
            somav1 += m;
        }
        if ((somav1 * 10) % 11 == digito[9])
        {
           return Calculo2D(digito) ;
        }
        else
        {
            return "CPF INVALIDO";
        }
    }
    static string Calculo2D(int[] digito)
    {
        int somav1 = 0, m;
        for (int a = 0, i = 11; a < 10; a++, i--)
        {
            m = digito[a] * i;
            somav1 += m;
        }
        if ((somav1 * 10) % 11 == digito[10])
        {
            return "CPF VALIDO";
        }
        else
        {
            return "CPF INVALIDO";
        }
    }
}
