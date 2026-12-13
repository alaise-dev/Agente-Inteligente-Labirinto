
using AgenteInteligenteLabirinto;

namespace AgenteInteligenteLabirinto.Tests
{
    public class TestesPosicao
    {
        [Fact]
        public void DeveCriarPosicaoCorretamente()
        {
            Posicao posicao = new Posicao(2, 3);

            Assert.Equal(2, posicao.Linha);
            Assert.Equal(3, posicao.Coluna);
        }

        [Fact]
        public void DeveIniciarNaPosicaoCorreta()
        {
            Posicao posicaoInicial = new Posicao(0, 0);

            Agente agente = new Agente(posicaoInicial);

            Assert.Equal(0, agente.PosicaoAtual.Linha);
            Assert.Equal(0, agente.PosicaoAtual.Coluna);
        }

        [Fact]
        public void DeveCriarLabirintoCorretamente()
        {
            Ambiente ambiente = new Ambiente();

            Assert.NotNull(ambiente.Labirinto);
            Assert.Equal(4, ambiente.Labirinto.GetLength(0));
            Assert.Equal(4, ambiente.Labirinto.GetLength(1));
        }

        [Fact]
        public void DevePossuirQuatroAcoes()
        {
            int quantidadeAcoes = Enum.GetValues(typeof(Acao)).Length;

            Assert.Equal(4, quantidadeAcoes);
        }

        [Fact]
        public void DeveDefinirSaidaCorretamente()
        {
            Ambiente ambiente = new Ambiente();

            Assert.Equal(3, ambiente.Saida.Linha);
            Assert.Equal(3, ambiente.Saida.Coluna);
        }

        [Fact]
        public void DeveIdentificarQuandoAgenteChegaNaSaida()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicao = new Posicao(3, 3);

            bool chegou = ambiente.VerificarSeChegouNaSaida(posicao);

            Assert.True(chegou);
        }
        [Fact]
        public void DeveIdentificarQuandoAgenteAindaNaoChegouNaSaida()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicao = new Posicao(0, 0);

            bool chegou = ambiente.VerificarSeChegouNaSaida(posicao);

            Assert.False(chegou);
        }

        [Fact]
        public void DeveMoverAgenteParaCima()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicaoInicial = new Posicao(2, 1);
            Agente agente = new Agente(posicaoInicial);

            bool moveu = ambiente.MoverAgente(agente, Acao.Cima);

            Assert.True(moveu);
            Assert.Equal(1, agente.PosicaoAtual.Linha);
            Assert.Equal(1, agente.PosicaoAtual.Coluna);
        }

        [Fact]
        public void NaoDeveMoverAgenteParaUmaParede()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicaoInicial = new Posicao(2, 0);
            Agente agente = new Agente(posicaoInicial);

            bool moveu = ambiente.MoverAgente(agente, Acao.Cima);

            Assert.False(moveu);
            Assert.Equal(2, agente.PosicaoAtual.Linha);
            Assert.Equal(0, agente.PosicaoAtual.Coluna);
        }

        [Fact]
        public void DeveMoverAgenteParaBaixo()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicaoInicial = new Posicao(1, 1);
            Agente agente = new Agente(posicaoInicial);

            bool moveu = ambiente.MoverAgente(agente, Acao.Baixo);

            Assert.True(moveu);
            Assert.Equal(2, agente.PosicaoAtual.Linha);
            Assert.Equal(1, agente.PosicaoAtual.Coluna);
        }

        [Fact]
        public void DeveMoverAgenteParaEsquerda()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicaoInicial = new Posicao(2, 2);
            Agente agente = new Agente(posicaoInicial);

            bool moveu = ambiente.MoverAgente(agente, Acao.Esquerda);

            Assert.True(moveu);
            Assert.Equal(2, agente.PosicaoAtual.Linha);
            Assert.Equal(1, agente.PosicaoAtual.Coluna);
        }

        [Fact]
        public void DeveMoverAgenteParaDireita()
        {
            Ambiente ambiente = new Ambiente();

            Posicao posicaoInicial = new Posicao(2, 1);
            Agente agente = new Agente(posicaoInicial);

            bool moveu = ambiente.MoverAgente(agente, Acao.Direita);

            Assert.True(moveu);
            Assert.Equal(2, agente.PosicaoAtual.Linha);
            Assert.Equal(2, agente.PosicaoAtual.Coluna);
        }
        [Fact]
        public void DeveDarRecompensaAoChegarNaSaida()
        {
            Ambiente ambiente = new Ambiente();

            int recompensa = ambiente.CalcularRecompensa(true, true);

            Assert.Equal(100, recompensa);
        }
        [Fact]
        public void DeveAplicarPunicaoQuandoMovimentoForInvalido()
        {
            Ambiente ambiente = new Ambiente();

            int recompensa = ambiente.CalcularRecompensa(false, false);

            Assert.Equal(-5, recompensa);
        }
        [Fact]
        public void DeveAplicarCustoParaMovimentoValido()
        {
            Ambiente ambiente = new Ambiente();

            int recompensa = ambiente.CalcularRecompensa(false, true);

            Assert.Equal(-1, recompensa);
        }

        [Fact]
        public void DeveCriarTabelaQCorretamente()
        {
            Posicao posicaoInicial = new Posicao(0, 0);

            Agente agente = new Agente(posicaoInicial);

            Assert.NotNull(agente.TabelaQ);
            Assert.Equal(4, agente.TabelaQ.GetLength(0));
            Assert.Equal(4, agente.TabelaQ.GetLength(1));
            Assert.Equal(4, agente.TabelaQ.GetLength(2));
        }
        [Fact]
        public void DeveConfigurarTaxaDeAprendizado()
        {
            Posicao posicao = new Posicao(0, 0);

            Agente agente = new Agente(posicao);

            Assert.Equal(0.1, agente.TaxaAprendizado);
        }
        [Fact]
        public void DeveConfigurarFatorDesconto()
        {
            Posicao posicao = new Posicao(0, 0);

            Agente agente = new Agente(posicao);

            Assert.Equal(0.9, agente.FatorDesconto);
        }

        [Fact]
        public void DeveObterMaiorValorDaTabelaQ()
        {
            Posicao posicao = new Posicao(0, 0);

            Agente agente = new Agente(posicao);

            agente.TabelaQ[0, 0, 0] = 2;
            agente.TabelaQ[0, 0, 1] = 5;
            agente.TabelaQ[0, 0, 2] = -1;
            agente.TabelaQ[0, 0, 3] = 8;

            double maiorValor = agente.ObterMelhorValor(0, 0);

            Assert.Equal(8, maiorValor);
        }

        [Fact]
        public void DeveAtualizarTabelaQCorretamente()
        {
            Posicao posicao = new Posicao(0, 0);

            Agente agente = new Agente(posicao);

            // Define uma recompensa de 100
            double recompensa = 100;

            // Atualiza o valor da ação Direita
            agente.AtualizarTabelaQ(
                0,
                0,
                (int)Acao.Direita,
                recompensa,
                0,
                1,
                true
            );

            // Verifica o valor atualizado
            Assert.Equal(10, agente.TabelaQ[0, 0, (int)Acao.Direita]);
        }

        [Fact]
        public void DeveEscolherUmaAcaoValida()
        {
            Posicao posicao = new Posicao(0, 0);
            Agente agente = new Agente(posicao);

            agente.Epsilon = 0;

            Acao acao = agente.EscolherAcao(0, 0);

            Assert.Contains(acao, Enum.GetValues<Acao>());
        }

        [Fact]
        public void DeveAprenderDuranteOTreinamento()
        {
            Posicao posicao = new Posicao(0, 0);
            Agente agente = new Agente(posicao);
            Ambiente ambiente = new Ambiente();

            agente.Treinar(ambiente, 1000);

            double somaValores = 0;

            foreach (double valor in agente.TabelaQ)
            {
                somaValores += Math.Abs(valor);
            }

            Assert.True(somaValores > 0);
        }

        [Fact]
        public void DeveEncontrarSaidaDepoisDoTreinamento()
        {
            Posicao posicao = new Posicao(0, 0);
            Agente agente = new Agente(posicao);
            Ambiente ambiente = new Ambiente();

            agente.Treinar(ambiente, 1000);

            agente.Epsilon = 0;
            agente.PosicaoAtual = new Posicao(0, 0);

            bool encontrouSaida = false;

            for (int i = 0; i < 20; i++)
            {
                int linha = agente.PosicaoAtual.Linha;
                int coluna = agente.PosicaoAtual.Coluna;

                Acao acao = agente.EscolherAcao(linha, coluna);

                ambiente.MoverAgente(agente, acao);

                if (ambiente.VerificarSeChegouNaSaida(
                    agente.PosicaoAtual))
                {
                    encontrouSaida = true;
                    break;
                }
            }

            Assert.True(encontrouSaida);
        }

    }
}
