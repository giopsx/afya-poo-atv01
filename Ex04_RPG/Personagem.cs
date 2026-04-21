namespace Ex04_RPG
{
    public class Personagem
    {
        // Atributos privados
        private readonly string _nome;
        private readonly string _classe;
        private int _nivel;
        private double _vidaAtual;
        private double _vidaMaxima;

        // Construtor: nome e classe definem a vida máxima inicial
        public Personagem(string nome, string classe)
        {
            _nome = nome;
            _classe = classe;
            _nivel = 1;

            if (classe == "Guerreiro")
                _vidaMaxima = 150;
            else if (classe == "Mago")
                _vidaMaxima = 80;
            else
                _vidaMaxima = 100; // classe genérica como fallback

            _vidaAtual = _vidaMaxima; // começa com vida cheia
        }

        // Propriedades somente leitura
        public string Nome { get { return _nome; } }
        public string Classe { get { return _classe; } }
        public int Nivel { get { return _nivel; } }
        public double VidaAtual { get { return _vidaAtual; } }
        public double VidaMaxima { get { return _vidaMaxima; } }

        // Campo calculado: verifica se está morto
        public bool EstaMorto { get { return _vidaAtual <= 0; } }

        // Recebe dano — vida nunca fica abaixo de 0
        public void ReceberDano(double pontos)
        {
            if (pontos <= 0)
            {
                Console.WriteLine("⚠️ Valor de dano inválido.");
                return;
            }

            _vidaAtual -= pontos;
            if (_vidaAtual < 0) _vidaAtual = 0;

            Console.WriteLine($"💥 {_nome} recebeu {pontos} de dano! HP: {_vidaAtual}/{_vidaMaxima}");

            if (EstaMorto)
                Console.WriteLine($"💀 {_nome} morreu!");
        }

        // Cura — vida nunca ultrapassa a máxima; não funciona se morto
        public void Curar(double pontos)
        {
            if (EstaMorto)
            {
                Console.WriteLine($"❌ {_nome} está morto e não pode ser curado.");
                return;
            }

            if (pontos <= 0)
            {
                Console.WriteLine("⚠️ Valor de cura inválido.");
                return;
            }

            _vidaAtual += pontos;
            if (_vidaAtual > _vidaMaxima) _vidaAtual = _vidaMaxima;

            Console.WriteLine($"💚 {_nome} recuperou {pontos} de vida! HP: {_vidaAtual}/{_vidaMaxima}");
        }

        // Sobe de nível — não funciona se morto; +10% vida máxima e restaura vida
        public void SubirNivel()
        {
            if (EstaMorto)
            {
                Console.WriteLine($"❌ {_nome} está morto e não pode subir de nível.");
                return;
            }

            if (_nivel >= 99)
            {
                Console.WriteLine($"⚠️ {_nome} já está no nível máximo (99).");
                return;
            }

            _nivel++;
            _vidaMaxima *= 1.10; // +10% de vida máxima
            _vidaAtual = _vidaMaxima; // restaura vida completamente

            Console.WriteLine($"⬆️  {_nome} subiu para o nível {_nivel}! Nova vida máxima: {_vidaMaxima:F1}");
        }

        // Ressuscita o personagem mantendo o nível atual
        public void Ressuscitar()
        {
            if (!EstaMorto)
            {
                Console.WriteLine($"⚠️ {_nome} não está morto.");
                return;
            }

            _vidaAtual = _vidaMaxima;
            Console.WriteLine($"✨ {_nome} foi ressuscitado! HP restaurado: {_vidaAtual}/{_vidaMaxima}");
        }

        public override string ToString()
        {
            return $"{_nome} ({_classe}) - Lvl {_nivel} - HP: {_vidaAtual}/{_vidaMaxima}";
        }
    }
}
