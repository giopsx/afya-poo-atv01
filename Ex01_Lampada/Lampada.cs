namespace Ex01_Lampada
{
    public class Lampada
    {
        // Atributos privados (encapsulamento)
        private string _marca;
        private readonly string _tecnologia; // imutável após criação
        private bool _ligada;
        private int _brilho;

        // Construtor obrigatório: marca e tecnologia
        public Lampada(string marca, string tecnologia)
        {
            _marca = marca;
            _tecnologia = tecnologia;
            _ligada = false;  // começa desligada
            _brilho = 100;    // brilho inicial em 100%
        }

        // Propriedades públicas
        public string Marca
        {
            get { return _marca; }
            set { _marca = value; }
        }

        public string Tecnologia
        {
            get { return _tecnologia; } // somente leitura
        }

        public bool Ligada
        {
            get { return _ligada; }
        }

        public int Brilho
        {
            get { return _brilho; }
        }

        // Alterna o estado da lâmpada (liga/desliga)
        public void Alternar()
        {
            _ligada = !_ligada;
            Console.WriteLine(_ligada ? "Lâmpada LIGADA." : "Lâmpada DESLIGADA.");
        }

        // Ajusta o brilho apenas se ligada e valor entre 0 e 100
        public void AjustarBrilho(int novoBrilho)
        {
            if (!_ligada)
            {
                Console.WriteLine("Não é possível ajustar o brilho com a lâmpada desligada.");
                return;
            }

            if (novoBrilho < 0 || novoBrilho > 100)
            {
                Console.WriteLine("Brilho inválido. Informe um valor entre 0 e 100.");
                return;
            }

            _brilho = novoBrilho;
            Console.WriteLine($"Brilho ajustado para {_brilho}%.");
        }

        public override string ToString()
        {
            string estado = _ligada ? "Ligada" : "Desligada";
            return $"Lâmpada [{_marca}] | Tecnologia: {_tecnologia} | Estado: {estado} | Brilho: {_brilho}%";
        }
    }
}
