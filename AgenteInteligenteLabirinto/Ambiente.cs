

namespace AgenteInteligenteLabirinto
{
    public class Ambiente
    {
        public int[,] Labirinto { get; set; }

        public Ambiente()
        {
            Labirinto = new int[,]
            {
                { 0, 0, 1, 0 },
                { 1, 0, 1, 0 },
                { 0, 0, 0, 0 },
                { 0, 1, 1, 0 }
            };
        }
    }
}