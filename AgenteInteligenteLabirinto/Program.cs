


using AgenteInteligenteLabirinto;

Posicao posicaoInicial = new Posicao(0, 0);

Agente agente = new Agente(posicaoInicial);

Ambiente ambiente = new Ambiente();

Console.WriteLine("Projeto iniciado com sucesso!");
Console.WriteLine($"Posição inicial: Linha {agente.PosicaoAtual.Linha}, Coluna {agente.PosicaoAtual.Coluna}");
Console.WriteLine("Ambiente do labirinto criado!");
