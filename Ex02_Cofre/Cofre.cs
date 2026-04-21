namespace Ex02_Cofre
{
    public class Cofre
    {
        // Atributos privados
        private readonly string _dono;
        private string _senha;
        private bool _estaAberto;
        private int _tentativasErradas;
        private bool _bloqueado;

        // Construtor: dono e senha inicial
        public Cofre(string dono, string senha)
        {
            _dono = dono;
            _senha = senha;
            _estaAberto = false;
            _tentativasErradas = 0;
            _bloqueado = false;
        }

        // Propriedades públicas (somente leitura para o exterior)
        public string Dono
        {
            get { return _dono; }
        }

        public bool EstaAberto
        {
            get { return _estaAberto; }
        }

        public int TentativasErradas
        {
            get { return _tentativasErradas; }
        }

        public bool Bloqueado
        {
            get { return _bloqueado; }
        }

        // Tenta abrir o cofre com a senha informada
        public string Abrir(string senhaInformada)
        {
            if (_bloqueado)
                return "❌ Cofre BLOQUEADO! Número máximo de tentativas atingido.";

            if (_estaAberto)
                return "⚠️ O cofre já está aberto.";

            if (senhaInformada == _senha)
            {
                _estaAberto = true;
                _tentativasErradas = 0;
                return "✅ Cofre aberto com sucesso!";
            }
            else
            {
                _tentativasErradas++;
                int restantes = 3 - _tentativasErradas;

                if (_tentativasErradas >= 3)
                {
                    _bloqueado = true;
                    return "❌ Senha incorreta. Cofre BLOQUEADO após 3 tentativas erradas!";
                }

                return $"❌ Senha incorreta. Tentativas restantes: {restantes}.";
            }
        }

        // Fecha o cofre
        public string Fechar()
        {
            if (!_estaAberto)
                return "⚠️ O cofre já está fechado.";

            _estaAberto = false;
            return "🔒 Cofre fechado.";
        }

        // Altera a senha somente se o cofre estiver aberto e a senha antiga for correta
        public string AlterarSenha(string senhaAntiga, string novaSenha)
        {
            if (!_estaAberto)
                return "⚠️ O cofre precisa estar aberto para alterar a senha.";

            if (senhaAntiga != _senha)
                return "❌ Senha antiga incorreta.";

            _senha = novaSenha;
            return "✅ Senha alterada com sucesso!";
        }

        // Reseta o bloqueio do cofre
        public string ResetarBloqueio()
        {
            if (!_bloqueado)
                return "⚠️ O cofre não está bloqueado.";

            _bloqueado = false;
            _tentativasErradas = 0;
            return "🔓 Bloqueio resetado. Você pode tentar novamente.";
        }

        public override string ToString()
        {
            string estado = _estaAberto ? "Aberto" : "Fechado";
            string bloqueio = _bloqueado ? " [BLOQUEADO]" : "";
            return $"Cofre de [{_dono}] | Estado: {estado}{bloqueio} | Tentativas erradas: {_tentativasErradas}";
        }
    }
}
