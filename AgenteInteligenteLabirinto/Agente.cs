

namespace AgenteInteligenteLabirinto
{
    public class Agente
    {
        public Posicao PosicaoAtual { get; set; }

        public Agente(Posicao posicaoInicial)
        {
            PosicaoAtual = posicaoInicial;
        }
    }
}