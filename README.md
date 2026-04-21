# Atividade 01 - Programação Orientada a Objetos

Exercícios em C# desenvolvidos para a disciplina de POO do curso de Ciência da Computação.

## Exercícios

### Ex01 - Lâmpada Inteligente
Classe que simula uma lâmpada inteligente com controle de estado e brilho.
- Encapsulamento de atributos
- Tecnologia imutável (`readonly`)
- Validação de brilho (0 a 100)
- Brilho mantido ao desligar/ligar

### Ex02 - Cofre Digital
Classe que simula um cofre com senha e sistema de bloqueio.
- Bloqueio após 3 tentativas erradas
- Alteração de senha apenas com cofre aberto
- Estado `EstaAberto` somente leitura

### Ex03 - Conta Corrente Universitária
Classe que simula uma conta bancária universitária.
- Número da conta imutável (`readonly`)
- Campos calculados: `SaldoTotal` e `StatusConta`
- Saque com suporte a cheque especial (limite R$500)

### Ex04 - Personagem de RPG
Classe que simula um personagem de RPG com sistema de vida e níveis.
- Classes: Guerreiro (150 HP) e Mago (80 HP)
- Sistema de morte e ressurreição
- Subir nível aumenta 10% da vida máxima

## Tecnologias
- C# / .NET 10
- Visual Studio Code

## Como executar

```bash
cd Ex01_Lampada
dotnet run
```