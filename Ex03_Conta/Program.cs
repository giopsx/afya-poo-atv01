using Ex03_Conta;

Console.WriteLine("=== TESTE: Conta Corrente Universitária ===\n");

ContaCorrente conta = new ContaCorrente(12345, "Giovanna Silva");
Console.WriteLine(conta);
Console.WriteLine($"Saldo Total: R${conta.SaldoTotal:F2} | Status: {conta.StatusConta}");

Console.WriteLine("\n-- Depósito de R$200 --");
conta.Depositar(200);
Console.WriteLine(conta);

Console.WriteLine("\n-- Saque de R$600 (usa parte do limite) --");
conta.Sacar(600);
Console.WriteLine(conta);
Console.WriteLine($"Status: {conta.StatusConta}");

Console.WriteLine("\n-- Tentando sacar mais do que o saldo total --");
conta.Sacar(300);

Console.WriteLine("\n-- Mudando titular --");
conta.Titular = "Giovanna Souza";
Console.WriteLine(conta);

Console.WriteLine("\n-- Depósito para sair do negativo --");
conta.Depositar(500);
Console.WriteLine(conta);
Console.WriteLine($"Status: {conta.StatusConta}");