
namespace AgenteInteligenteLabirinto
{
    public class Ambiente
    {
        public int[,] Labirinto { get; set; }

        public Posicao Saida { get; set; }

        public Ambiente()
        {
            Labirinto = new int[,]
            {
                { 0, 0, 1, 0 },
                { 1, 0, 1, 0 },
                { 0, 0, 0, 0 },
                { 0, 1, 1, 0 }
            };

            Saida = new Posicao(3, 3);
        }

        public bool VerificarSeChegouNaSaida(Posicao posicao)
        {
            return posicao.Linha == Saida.Linha &&
                   posicao.Coluna == Saida.Coluna;
        }

        public bool MoverAgente(Agente agente, Acao acao)
        {
            int novaLinha = agente.PosicaoAtual.Linha;
            int novaColuna = agente.PosicaoAtual.Coluna;

            // Movimentos
            if (acao == Acao.Cima)
            {
                novaLinha--;
            }

            if (acao == Acao.Baixo)
            {
                novaLinha++;
            }

            if (acao == Acao.Esquerda)
            {
                novaColuna--;
            }

            if (acao == Acao.Direita)
            {
                novaColuna++;
            }

            // Verifica os limites das linhas
            if (novaLinha < 0 ||
                novaLinha >= Labirinto.GetLength(0))
            {
                return false;
            }

            // Verifica os limites das colunas
            if (novaColuna < 0 ||
                novaColuna >= Labirinto.GetLength(1))
            {
                return false;
            }

            // Verifica se existe uma parede
            if (Labirinto[novaLinha, novaColuna] == 1)
            {
                return false;
            }

            // Atualiza a posição do agente
            agente.PosicaoAtual.Linha = novaLinha;
            agente.PosicaoAtual.Coluna = novaColuna;

            return true;
        }

        public int CalcularRecompensa(bool chegouNaSaida, bool movimentoValido)
        {
            if (chegouNaSaida)
            {
                return 100;
            }

            if (!movimentoValido)
            {
                return -5;
            }

            return -1;
        }

        // Mostra o labirinto no terminal
        public void ExibirLabirinto(Posicao posicaoAgente)
        {
            Console.WriteLine();

            for (int linha = 0; linha < Labirinto.GetLength(0); linha++)
            {
                for (int coluna = 0; coluna < Labirinto.GetLength(1); coluna++)
                {
                    if (linha == posicaoAgente.Linha &&
                        coluna == posicaoAgente.Coluna &&
                        linha == Saida.Linha &&
                        coluna == Saida.Coluna)
                    {
                        Console.Write(" X ");
                    }
                    else if (linha == posicaoAgente.Linha &&
                             coluna == posicaoAgente.Coluna)
                    {
                        Console.Write(" A ");
                    }
                    else if (linha == Saida.Linha &&
                             coluna == Saida.Coluna)
                    {
                        Console.Write(" E ");
                    }
                    else if (Labirinto[linha, coluna] == 1)
                    {
                        Console.Write(" # ");
                    }
                    else
                    {
                        Console.Write(" . ");
                    }
                }

                // Pula para a próxima linha do labirinto
                Console.WriteLine();
            }

            Console.WriteLine();
        }
    }
}
