
namespace AgenteInteligenteLabirinto
{
    public class Agente
    {
        public Posicao PosicaoAtual { get; set; }

        // Memória do agente
        public double[,,] TabelaQ { get; set; }

        // Parâmetros do Q-Learning
        public double TaxaAprendizado { get; set; }
        public double FatorDesconto { get; set; }

        // Parâmetros para escolha de ações
        public double Epsilon { get; set; }
        public Random Aleatorio { get; set; }

        public Agente(Posicao posicaoInicial)
        {
            PosicaoAtual = posicaoInicial;

            // Inicializa a Tabela Q
            TabelaQ = new double[4, 4, 4];

            // Configura os parâmetros
            TaxaAprendizado = 0.1;
            FatorDesconto = 0.9;

            // Configura a exploração
            Epsilon = 0.2;
            Aleatorio = new Random();
        }

        // Obtém o maior valor das ações em uma posição
        public double ObterMelhorValor(int linha, int coluna)
        {
            double maiorValor = TabelaQ[linha, coluna, 0];

            for (int i = 1; i < 4; i++)
            {
                if (TabelaQ[linha, coluna, i] > maiorValor)
                {
                    maiorValor = TabelaQ[linha, coluna, i];
                }
            }

            return maiorValor;
        }

        // Escolhe uma ação para o agente
        public Acao EscolherAcao(int linha, int coluna)
        {
            double sorteio = Aleatorio.NextDouble();

            // Exploração: escolhe uma ação aleatória
            if (sorteio < Epsilon)
            {
                return (Acao)Aleatorio.Next(4);
            }

            // Aproveitamento: escolhe a melhor ação
            int melhorAcao = 0;

            double maiorValor =
                TabelaQ[linha, coluna, 0];

            for (int i = 1; i < 4; i++)
            {
                if (TabelaQ[linha, coluna, i] > maiorValor)
                {
                    maiorValor = TabelaQ[linha, coluna, i];
                    melhorAcao = i;
                }
            }

            return (Acao)melhorAcao;
        }

        // Realiza o treinamento do agente
        public void Treinar(Ambiente ambiente, int episodios)
        {
            int maximoMovimentos = 100;
            int sucessos = 0;

            for (int episodio = 0; episodio < episodios; episodio++)
            {
                // Reinicia o agente na posição inicial
                PosicaoAtual = new Posicao(0, 0);

                for (int movimento = 0;
                     movimento < maximoMovimentos;
                     movimento++)
                {
                    int linhaAtual = PosicaoAtual.Linha;
                    int colunaAtual = PosicaoAtual.Coluna;

                    // Escolhe uma ação
                    Acao acao = EscolherAcao(linhaAtual, colunaAtual);

                    // Executa o movimento
                    bool movimentoValido = ambiente.MoverAgente(this, acao);

                    // Verifica se chegou à saída
                    bool chegouNaSaida =
                        ambiente.VerificarSeChegouNaSaida(PosicaoAtual);

                    // Calcula a recompensa
                    int recompensa = ambiente.CalcularRecompensa(
                        chegouNaSaida,
                        movimentoValido);

                    int novaLinha = PosicaoAtual.Linha;
                    int novaColuna = PosicaoAtual.Coluna;

                    // Atualiza a Tabela Q
                    AtualizarTabelaQ(
                        linhaAtual,
                        colunaAtual,
                        (int)acao,
                        recompensa,
                        novaLinha,
                        novaColuna,
                        chegouNaSaida);

                    if (chegouNaSaida)
                    {
                        sucessos++;
                        break;
                    }
                }
            }

            Console.WriteLine("Treinamento concluído!");
            Console.WriteLine($"Total de episódios: {episodios}");
            Console.WriteLine($"Saídas encontradas: {sucessos}");
        }


        // Atualiza os valores da Tabela Q
        public void AtualizarTabelaQ(
            int linha,
            int coluna,
            int acao,
            double recompensa,
            int novaLinha,
            int novaColuna,
            bool chegouNaSaida)
        {
            double valorAtual = TabelaQ[linha, coluna, acao];

            double melhorValorFuturo = 0;

            if (!chegouNaSaida)
            {
                melhorValorFuturo =
                    ObterMelhorValor(novaLinha, novaColuna);
            }

            double novoValor = valorAtual +
                TaxaAprendizado *
                (recompensa +
                 FatorDesconto * melhorValorFuturo -
                 valorAtual);

            TabelaQ[linha, coluna, acao] = novoValor;
        }
    }
}
