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
    }
}