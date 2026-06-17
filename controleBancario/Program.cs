using controleBancario.Model;

Cliente c = new Cliente("João", "12345678901");
ContaCorrente cc = new ContaCorrente(c, 100.00);

Console.WriteLine($"Titular: {cc.Titular.Nome}");
Console.WriteLine($"Saldo inicial: {cc.Saldo}");

cc.Depositar(50.00);
Console.WriteLine($"Após depósito de 50: {cc.Saldo}");

bool sucesso = cc.Sacar(30.00);
Console.WriteLine($"Saque de 30 realizado: {sucesso}");
Console.WriteLine($"Saldo final: {cc.Saldo}");