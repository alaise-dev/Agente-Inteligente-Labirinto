# Projeto de Inteligência Artificial – Agente no Labirinto

## Sobre o projeto

Este projeto foi desenvolvido como parte da disciplina de Inteligência Artificial do Instituto Federal de Sergipe (IFS), Campus Itabaiana. A proposta é criar um programa em C# capaz de aprender a encontrar a saída de um labirinto por meio da Aprendizagem por Reforço.

Para isso, foi desenvolvido um agente que percorre o ambiente, identifica os caminhos possíveis e tenta evitar os obstáculos até alcançar seu objetivo. Inicialmente, ele não conhece o melhor caminho, então precisa realizar tentativas e aprender com os resultados de cada movimento.

A partir de recompensas e punições, o agente consegue melhorar suas escolhas ao longo do treinamento, utilizando as experiências anteriores para tomar decisões.

## Tema escolhido

O tema escolhido para o desenvolvimento do projeto foi **Aprendizagem por Reforço**, uma área da Inteligência Artificial em que um agente aprende por meio de suas próprias experiências e das consequências de suas ações.

Neste projeto, está sendo utilizado o algoritmo **Q-Learning**, que permite ao agente aprender quais ações são mais vantajosas em cada posição do labirinto.

## Objetivo

O principal objetivo é desenvolver um agente capaz de aprender a encontrar a saída de um labirinto, aplicando os conceitos de Aprendizagem por Reforço.

Além disso, o projeto busca compreender, na prática, como um agente pode aprender por meio de tentativas, recompensas e punições, melhorando suas decisões ao longo do treinamento.

## Linguagem e tecnologias utilizadas

O projeto foi desenvolvido em **C#**, utilizando o **.NET 10.0** e conceitos de programação orientada a objetos para organizar o código e separar as responsabilidades de cada classe.

Também foram utilizados o Visual Studio para o desenvolvimento, o Git e o GitHub para o controle de versão e o armazenamento do código, além de testes unitários para verificar o funcionamento do sistema.

## Como o projeto funciona

O ambiente é formado por um labirinto representado por uma matriz, contendo uma posição inicial, uma saída, caminhos livres e obstáculos. Nesse espaço, o agente pode se movimentar em quatro direções: cima, baixo, esquerda e direita.

A cada tentativa, o ambiente verifica se o movimento realizado é válido. Dependendo do resultado, o agente recebe uma recompensa ou uma punição:

- **+100:** quando consegue encontrar a saída;
- **-5:** quando tenta realizar um movimento inválido;
- **-1:** quando realiza um movimento válido, representando o custo de cada passo.

Durante o treinamento, o agente utiliza o algoritmo Q-Learning para atualizar sua Tabela Q, que armazena os valores aprendidos para cada ação em cada posição do labirinto. Dessa maneira, após várias experiências, ele pode utilizar esse conhecimento para escolher um caminho até a saída.

## Classes do projeto

Para organizar o desenvolvimento, foram criadas classes que representam os principais elementos do sistema:

- **Ambiente:** responsável por armazenar e representar o labirinto, verificar os movimentos e identificar quando o agente chega à saída.
- **Agente:** representa o personagem que percorre o labirinto, escolhe as ações e realiza o treinamento utilizando o Q-Learning.
- **Posicao:** guarda as coordenadas que indicam onde o agente está localizado.
- **Acao:** define os quatro movimentos que o agente pode realizar durante a navegação.

Além dessas classes, o projeto conta com uma estrutura de testes automatizados para verificar diferentes funcionalidades do sistema.

## Como executar o projeto

### Requisitos

- .NET 10.0 SDK instalado;
- Git instalado, caso queira clonar o repositório;
- Visual Studio ou outro editor compatível com C#.

### Executando pelo terminal

Primeiro, clone o repositório:

```bash
git clone https://github.com/alaise-dev/Agente-Inteligente-Labirinto.git
```

Entre na pasta do projeto:

```bash
cd Agente-Inteligente-Labirinto
```

Execute o programa:

```bash
dotnet run --project AgenteInteligenteLabirinto/AgenteInteligenteLabirinto.csproj
```

### Executando os testes

Para executar os testes automatizados, utilize:

```bash
dotnet test AgenteInteligenteLabirinto.Tests/AgenteInteligenteLabirinto.Tests.csproj
```

## Resultados alcançados

Foram implementadas as principais funcionalidades do projeto, incluindo a criação do labirinto, a movimentação do agente, o sistema de recompensas e punições e o algoritmo Q-Learning.

Em uma execução registrada, após **1.000 episódios de treinamento**, o agente encontrou a saída em todos os episódios. Em seguida, com a exploração aleatória desativada, conseguiu utilizar os valores aprendidos na Tabela Q para encontrar a saída em um teste, realizando o percurso em seis movimentos.

O caminho encontrado foi:

```text
(0,0) → (0,1) → (1,1) → (2,1) → (2,2) → (2,3) → (3,3)
```

Também foram desenvolvidos **23 testes unitários**, que foram executados com sucesso.

### Exemplo de resultado bem-sucedido

Trecho da saída do programa:

```text
Treinamento concluído!
Total de episódios: 1000
Saídas encontradas: 1000

Testando o caminho aprendido...
Movimento: Direita | Posição: (0, 1)
Movimento: Baixo | Posição: (1, 1)
Movimento: Baixo | Posição: (2, 1)
Movimento: Direita | Posição: (2, 2)
Movimento: Direita | Posição: (2, 3)
Movimento: Baixo | Posição: (3, 3)

O agente encontrou a saída!
```

Esse resultado demonstra que, nessa execução, o agente conseguiu utilizar o conhecimento adquirido durante o treinamento para alcançar o objetivo.

### Exemplo de comportamento em uma tentativa inválida

Quando o agente está na posição inicial `(0,0)` e tenta se movimentar para cima, o movimento é recusado porque ultrapassaria os limites do labirinto.

Nesse caso, o ambiente deve retornar:

```text
Movimento válido: False
Recompensa recebida: -5
```

Esse exemplo representa uma tentativa de movimento inválida, e não uma falha na execução do programa. O registro deve ser confirmado na demonstração do sistema.

## Análise das limitações

Apesar dos resultados positivos, o projeto apresenta algumas limitações:

- O agente foi desenvolvido para um labirinto fixo de 4x4 posições.
- Os parâmetros de treinamento foram definidos manualmente, utilizando taxa de aprendizado de 0,1, fator de desconto de 0,9 e epsilon de 0,2.
- O agente possui um limite de 100 movimentos por episódio durante o treinamento.
- O processo utiliza escolhas aleatórias durante a exploração, portanto os resultados podem variar entre diferentes execuções.
- O sistema ainda pode ser melhorado para trabalhar com labirintos de tamanhos diferentes e ambientes mais complexos.

Essas limitações mostram possibilidades de melhorias futuras, como ajustar os parâmetros de treinamento, aperfeiçoar a escolha das ações e permitir a criação de novos labirintos.

## Integrantes

- Alaise Caetano Grigorio
- Wesley dos Santos

## Considerações finais

O desenvolvimento do projeto permitiu aplicar, na prática, conceitos de Inteligência Artificial e Aprendizagem por Reforço por meio do algoritmo Q-Learning.

Durante o processo, foram implementados o ambiente do labirinto, a movimentação do agente, o sistema de recompensas e punições, a Tabela Q e os testes automatizados.

Os resultados obtidos demonstraram que o agente conseguiu aprender um caminho até a saída do labirinto proposto. Além disso, o projeto contribuiu para o aprendizado sobre programação em C#, organização de código, testes e controle de versão com Git e GitHub.

Como trabalhos futuros, pretende-se melhorar o treinamento e permitir que o agente navegue em labirintos de diferentes tamanhos e níveis de dificuldade.
