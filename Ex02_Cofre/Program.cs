using Ex02_Cofre;

Console.WriteLine("=== TESTE: Cofre Digital ===\n");

Cofre cofre = new Cofre("Giovanna", "1234");
Console.WriteLine(cofre);

Console.WriteLine("\n-- Tentativa com senha errada --");
Console.WriteLine(cofre.Abrir("0000"));
Console.WriteLine(cofre.Abrir("9999"));
Console.WriteLine(cofre.Abrir("1111"));

Console.WriteLine("\n-- Tentando abrir cofre bloqueado --");
Console.WriteLine(cofre.Abrir("1234"));

Console.WriteLine("\n-- Resetando bloqueio --");
Console.WriteLine(cofre.ResetarBloqueio());

Console.WriteLine("\n-- Abrindo com senha correta --");
Console.WriteLine(cofre.Abrir("1234"));
Console.WriteLine(cofre);

Console.WriteLine("\n-- Alterando senha --");
Console.WriteLine(cofre.AlterarSenha("1234", "4321"));

Console.WriteLine("\n-- Fechando e abrindo com senha nova --");
Console.WriteLine(cofre.Fechar());
Console.WriteLine(cofre.Abrir("4321"));
Console.WriteLine(cofre);