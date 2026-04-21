using Ex01_Lampada;

Console.WriteLine("=== TESTE: Lâmpada Inteligente ===\n");

Lampada lamp = new Lampada("Philips", "LED");
Console.WriteLine(lamp);

Console.WriteLine("\n-- Tentando ajustar brilho desligada --");
lamp.AjustarBrilho(50);

Console.WriteLine("\n-- Ligando a lâmpada --");
lamp.Alternar();
Console.WriteLine(lamp);

Console.WriteLine("\n-- Ajustando brilho para 70% --");
lamp.AjustarBrilho(70);
Console.WriteLine(lamp);

Console.WriteLine("\n-- Desligando e ligando novamente (brilho mantido) --");
lamp.Alternar();
lamp.Alternar();
Console.WriteLine(lamp);

Console.WriteLine("\n-- Tentando valor inválido --");
lamp.AjustarBrilho(150);