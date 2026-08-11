// Define a classe ContaBancaria, que serve como o "molde" ou modelo para criar objetos de conta bancária.
public class ContaBancaria
{
    // ATRIBUTOS: Representam os dados ou características da conta bancária.
    public string Titular;
    public double Saldo;

    // CONSTRUTOR: Método especial executado automaticamente ao criar uma nova conta (usando 'new').
    // Recebe o nome do titular e inicializa o saldo zerado.
    public ContaBancaria(string titular)
    {
        Titular = titular;
        Saldo = 0;
    }

    // MÉTODOS: Definem os comportamentos ou ações que uma ContaBancaria pode realizar.

    // Método para realizar depósitos, somando o valor informado ao saldo atual.
    public void Depositar(double valor)
    {
        Saldo += valor;
    }

    // Método para realizar saques, verificando primeiro se há saldo suficiente.
    public void Sacar(double valor)
    {
        if (Saldo >= valor)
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
        Console.WriteLine($"Titular: {Titular}");
        Console.WriteLine($"Saldo atual: R$ {Saldo:0.00}");
    }
}