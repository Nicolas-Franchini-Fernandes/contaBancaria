// Define a classe ContaBancaria, que serve como o "molde" ou modelo para criar objetos de conta bancária.
public class ContaBancaria
{
    // ATRIBUTOS: Representam os dados ou características da conta bancária.
    public string Titular;
    public double Saldo;
    // MÉTODOS: Definem os comportamentos ou ações que uma ContaBancaria pode realizar.

    public ContaBancaria(string titular)
    {
        Titular = titular;
        Saldo = 0;
    }

    // Método para realizar depósitos, somando o valor informado ao saldo atual.
    public void Depositar(double valor)
    {
        if (valor>= 0)
        {
            Saldo += valor;
        }
        else
        {
            Console.WriteLine("O valor de depósito não pode ser negativo!");
        }
    }

    // Método para realizar saques, verificando primeiro se há saldo suficiente.
    public void Sacar(double valor)
    {
        if (valor <= 0)
        {
            Console.WriteLine("O valor de saque deve ser positivo!");
        }
        else if (valor <= Saldo)
        {
            Saldo -= valor;
        }
        else
        {
            Console.WriteLine("Saldo insuficiente!");
        }
    }

    // Método para exibir o nome do titular e o saldo formatado em reais.
    public void ExibirSaldo()
    {
        Console.WriteLine("==========================");
        Console.WriteLine($"Titular: {Titular}");
        Console.WriteLine($"Saldo atual: R$ {Saldo:0.00}");
        Console.WriteLine("==========================");
    }
}