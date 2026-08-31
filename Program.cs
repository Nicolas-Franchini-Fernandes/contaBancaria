// 1. CRIAÇÃO E INSTANCIAÇÃO DO OBJETO
Console.WriteLine("Criação de conta bancária");
Console.Write("Nome do titular: ");

// Lê o nome do titular digitado no console (garante string vazia se for nulo)
string titular = Console.ReadLine() ?? "";

// Instancia um novo objeto da classe ContaBancaria chamando o construtor
ContaBancaria conta = new ContaBancaria(titular);


double deposito = 0;

while (deposito <= 0){
// 2. OPERAÇÃO DE DEPÓSITO
Console.Write("Digite o valor de depósito: ");
// Tenta converter a entrada do usuário para um número decimal (double)
if (double.TryParse(Console.ReadLine(), out deposito))
{
    // Chama o método Depositar da instância 'conta'
    conta.Depositar(deposito);
}
else
{
    Console.WriteLine("Valor de depósito inválido.");
}
}

while (true) {
    Console.Write("Digite o valor de saque: ");
    if (double.TryParse(Console.ReadLine(), out double saque)&& saque >0)
    {
        // Chama o método Sacar da instância 'conta'
        conta.Sacar(saque);
        break;
    }
    else
    {
        Console.WriteLine("Valor de saque inválido.");
    }
}
// 4. EXIBIÇÃO DO SALDO FINAL
// Chama o método que exibe as informações e o saldo atualizado da conta
conta.ExibirSaldo();