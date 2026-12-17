
using AgenteInteligenteLabirinto;

Posicao posicaoInicial = new Posicao(0, 0);

Agente agente = new Agente(posicaoInicial);

Ambiente ambiente = new Ambiente();

// Testa um movimento inválido
Agente agenteTeste = new Agente(new Posicao(0, 0));

bool movimentoValido = ambiente.MoverAgente(
    agenteTeste,
    Acao.Cima);

int recompensa = ambiente.CalcularRecompensa(
    false,
    movimentoValido);

Console.WriteLine("Teste de movimento inválido:");
Console.WriteLine($"Movimento válido: {movimentoValido}");
Console.WriteLine($"Recompensa recebida: {recompensa}");
Console.WriteLine();

Console.WriteLine("==================================");
Console.WriteLine(" AGENTE INTELIGENTE - LABIRINTO");
Console.WriteLine("==================================");

Console.WriteLine("Projeto iniciado com sucesso!");
Console.WriteLine("Ambiente do labirinto criado!");

Console.WriteLine();
Console.WriteLine("Labirinto inicial:");
ambiente.ExibirLabirinto(agente.PosicaoAtual);

Console.WriteLine(
    $"Posição inicial: Linha {agente.PosicaoAtual.Linha}, Coluna {agente.PosicaoAtual.Coluna}");

Console.WriteLine();

Console.WriteLine("Iniciando treinamento do agente...");

// Realiza 1000 episódios de treinamento
agente.Treinar(ambiente, 1000);

Console.WriteLine();
Console.WriteLine("Testando o caminho aprendido...");

// Desativa a exploração aleatória
agente.Epsilon = 0;

// Volta o agente para o início
agente.PosicaoAtual = new Posicao(0, 0);

// Executa até 20 movimentos
for (int i = 0; i < 20; i++)
{
    int linha = agente.PosicaoAtual.Linha;
    int coluna = agente.PosicaoAtual.Coluna;

    Acao acao = agente.EscolherAcao(linha, coluna);

    ambiente.MoverAgente(agente, acao);

    Console.WriteLine(
        $"Movimento: {acao} | Posição: ({agente.PosicaoAtual.Linha}, {agente.PosicaoAtual.Coluna})");

    ambiente.ExibirLabirinto(agente.PosicaoAtual);

    if (ambiente.VerificarSeChegouNaSaida(agente.PosicaoAtual))
    {
        Console.WriteLine("O agente encontrou a saída!");
        break;
    }

    if (i == 19)
    {
        Console.WriteLine("O agente não encontrou a saída no limite de movimentos.");
    }
}

Console.WriteLine();
Console.WriteLine("Treinamento finalizado!");
Console.WriteLine("==================================");
