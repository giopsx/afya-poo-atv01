using Ex04_RPG;

Console.WriteLine("=== TESTE: Personagem de RPG ===\n");

Personagem guerreiro = new Personagem("Arthas", "Guerreiro");
Personagem mago = new Personagem("Gandalf", "Mago");

Console.WriteLine(guerreiro);
Console.WriteLine(mago);

Console.WriteLine("\n-- Guerreiro recebe dano e cura --");
guerreiro.ReceberDano(50);
guerreiro.Curar(20);
Console.WriteLine(guerreiro);

Console.WriteLine("\n-- Mago sobe de nível --");
mago.SubirNivel();
Console.WriteLine(mago);

Console.WriteLine("\n-- Guerreiro morre --");
guerreiro.ReceberDano(200);
Console.WriteLine(guerreiro);

Console.WriteLine("\n-- Tentativas com personagem morto --");
guerreiro.Curar(50);
guerreiro.SubirNivel();

Console.WriteLine("\n-- Ressuscitando o guerreiro --");
guerreiro.Ressuscitar();
Console.WriteLine(guerreiro);

Console.WriteLine("\n-- Guerreiro sobe nível após ressurreição --");
guerreiro.SubirNivel();
Console.WriteLine(guerreiro);