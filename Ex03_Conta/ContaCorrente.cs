namespace Ex03_Conta
{
    public class ContaCorrente
    {
        // Atributos privados
        private readonly int _numeroConta;  // nunca muda
        private string _titular;
        private double _saldo;
        private readonly double _limite;

        // Construtor: número e titular; saldo=0, limite=500
        public ContaCorrente(int numeroConta, string titular)
        {
            _numeroConta = numeroConta;
            _titular = titular;
            _saldo = 0;
            _limite = 500;
        }

        // Propriedades
        public int NumeroConta
        {
            get { return _numeroConta; } // somente leitura
        }

        public string Titular
        {
            get { return _titular; }
            set { _titular = value; } // pode mudar (ex: casamento)
        }

        public double Saldo
        {
            get { return _saldo; } // somente leitura direta
        }

        public double Limite
        {
            get { return _limite; }
        }

        // Campo calculado: saldo disponível + limite
        public double SaldoTotal
        {
            get { return _saldo + _limite; }
        }

        // Campo calculado: status da conta
        public string StatusConta
        {
            get { return _saldo < 0 ? "Negativo" : "Positivo"; }
        }

        // Deposita valor positivo
        public bool Depositar(double valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine("⚠️ Valor de depósito inválido. Informe um valor positivo.");
                return false;
            }

            _saldo += valor;
            Console.WriteLine($"✅ Depósito de R${valor:F2} realizado. Novo saldo: R${_saldo:F2}");
            return true;
        }

        // Saca valor se disponível dentro do SaldoTotal
        public bool Sacar(double valor)
        {
            if (valor <= 0)
            {
                Console.WriteLine("⚠️ Valor de saque inválido. Informe um valor positivo.");
                return false;
            }

            if (valor > SaldoTotal)
            {
                Console.WriteLine($"❌ Saldo insuficiente. Saldo total disponível: R${SaldoTotal:F2}");
                return false;
            }

            _saldo -= valor;
            Console.WriteLine($"✅ Saque de R${valor:F2} realizado. Novo saldo: R${_saldo:F2}");
            return true;
        }

        public override string ToString()
        {
            return $"Conta: {_numeroConta} | Titular: {_titular} | Saldo: R${_saldo:F2} | Limite: R${_limite:F2}";
        }
    }
}
