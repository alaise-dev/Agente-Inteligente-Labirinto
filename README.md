# Projeto de Inteligência Artificial – Agente no Labirinto

## Sobre o projeto

Este projeto foi desenvolvido como parte da disciplina de Inteligência Artificial do Instituto Federal de Sergipe (IFS), Campus Itabaiana. Nesse contexto, a proposta consiste em criar um programa em C# capaz de aprender a encontrar a saída de um labirinto por meio da Aprendizagem por Reforço.

Para isso, foi desenvolvido um agente que percorre o ambiente, identifica os caminhos possíveis e procura evitar os obstáculos até alcançar seu objetivo. Inicialmente, como não conhece o melhor caminho, ele precisa realizar tentativas e aprender com as consequências de cada movimento.

Dessa maneira, por meio de recompensas e punições, o agente consegue aperfeiçoar suas escolhas ao longo do treinamento, utilizando as experiências anteriores para tomar decisões cada vez melhores.

## Tema escolhido

O tema escolhido para o desenvolvimento do projeto foi **Aprendizagem por Reforço**, uma área da Inteligência Artificial em que um agente aprende por meio de suas próprias experiências e das consequências de suas ações.

Nesse sentido, está sendo utilizado o algoritmo **Q-Learning**, que permite ao agente aprender quais ações são mais vantajosas em cada posição do labirinto. Assim, ele consegue armazenar os conhecimentos adquiridos e utilizá-los para tomar decisões durante a navegação.

## Objetivo

O principal objetivo deste projeto é desenvolver um agente capaz de aprender a encontrar a saída de um labirinto, aplicando os conceitos de Aprendizagem por Reforço.

Além disso, busca-se compreender, na prática, como um agente pode aprender por meio de tentativas, recompensas e punições. Consequentemente, espera-se que, durante o treinamento, ele consiga melhorar suas decisões e encontrar caminhos mais adequados para alcançar o objetivo.

## Linguagem e tecnologias utilizadas

O projeto foi desenvolvido em **C#**, utilizando o **.NET 10.0** e conceitos de programação orientada a objetos. Dessa forma, o código foi organizado para separar as responsabilidades de cada classe e facilitar a compreensão e a manutenção do sistema.

Além disso, foram utilizadas as seguintes ferramentas: Visual Studio para o desenvolvimento, Git e GitHub para o controle de versão e armazenamento do código e testes unitários para verificar o funcionamento das funcionalidades implementadas.

## Como o projeto funciona

O ambiente é formado por um labirinto representado por uma matriz, contendo uma posição inicial, uma saída, caminhos livres e obstáculos. Nesse espaço, o agente pode se movimentar em quatro direções: cima, baixo, esquerda e direita.

Durante a navegação, o ambiente verifica se cada movimento realizado é válido. A partir dessa verificação, o agente recebe uma recompensa ou uma punição, de acordo com o resultado da ação:

- **+100:** quando consegue encontrar a saída;
- **-5:** quando tenta realizar um movimento inválido;
- **-1:** quando realiza um movimento válido, representando o custo de cada passo.

Dessa maneira, durante o treinamento, o agente utiliza o algoritmo Q-Learning para atualizar sua Tabela Q, responsável por armazenar os valores aprendidos para cada ação em cada posição do labirinto.

Assim, a cada experiência, esses valores podem ser modificados de acordo com as recompensas recebidas. Consequentemente, depois de várias tentativas, o agente pode utilizar o conhecimento acumulado para escolher um caminho até a saída.

## Classes do projeto

Para organizar o desenvolvimento e facilitar a divisão das responsabilidades, foram criadas classes que representam os principais elementos do sistema:

- **Ambiente:** responsável por armazenar e representar o labirinto, verificar os movimentos e identificar quando o agente chega à saída.
- **Agente:** representa o personagem que percorre o labirinto, escolhe as ações e realiza o treinamento utilizando o Q-Learning.
- **Posicao:** guarda as coordenadas que indicam onde o agente está localizado.
- **Acao:** define os quatro movimentos que o agente pode realizar durante a navegação.

Além dessas classes, o projeto conta com uma estrutura de testes automatizados. Dessa forma, é possível verificar diferentes funcionalidades e identificar possíveis problemas durante o desenvolvimento.

## Como executar o projeto

### Requisitos

Para executar o sistema, é necessário possuir:

- .NET 10.0 SDK instalado;
- Git instalado, caso queira clonar o repositório;
- Visual Studio ou outro editor compatível com C#.

### Executando pelo terminal

Primeiramente, clone o repositório:

```bash
git clone https://github.com/alaise-dev/Agente-Inteligente-Labirinto.git
```

Em seguida, entre na pasta do projeto:

```bash
cd Agente-Inteligente-Labirinto
```

Por fim, execute o programa:

```bash
dotnet run --project AgenteInteligenteLabirinto/AgenteInteligenteLabirinto.csproj
```

### Executando os testes

Além de executar o programa, também é possível verificar o funcionamento dos testes automatizados. Para isso, utilize o comando:

```bash
dotnet test AgenteInteligenteLabirinto.Tests/AgenteInteligenteLabirinto.Tests.csproj
```

## Resultados alcançados

Ao longo do desenvolvimento, foram implementadas as principais funcionalidades do projeto, incluindo a criação do labirinto, a movimentação do agente, o sistema de recompensas e punições e o algoritmo Q-Learning.

Como resultado, em uma execução registrada, após **1.000 episódios de treinamento**, o agente encontrou a saída em todos os episódios. Posteriormente, com a exploração aleatória desativada para testar o conhecimento adquirido, ele conseguiu utilizar os valores aprendidos na Tabela Q para encontrar a saída em seis movimentos.

O caminho encontrado foi:

```text
(0,0) → (0,1) → (1,1) → (2,1) → (2,2) → (2,3) → (3,3)
```

Além desse resultado, foram desenvolvidos **23 testes unitários**, os quais foram executados com sucesso. Portanto, os testes contribuíram para verificar o comportamento das funcionalidades implementadas e aumentar a confiabilidade do sistema.

### Exemplo de resultado bem-sucedido

A seguir, apresenta-se um trecho da saída do programa que demonstra o resultado obtido durante uma execução:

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

Diante desse resultado, observa-se que, nessa execução, o agente conseguiu utilizar o conhecimento adquirido durante o treinamento para alcançar o objetivo proposto.

### Exemplo de comportamento em uma tentativa inválida

Por outro lado, também foi realizado um teste para demonstrar o comportamento do ambiente diante de um movimento inválido.

Por exemplo, quando o agente está na posição inicial `(0,0)` e tenta se movimentar para cima, o movimento é recusado, pois ultrapassaria os limites do labirinto.

Nesse caso, o ambiente retorna o seguinte resultado:

```text
Movimento válido: False
Recompensa recebida: -5
```

É importante destacar que esse resultado representa uma tentativa de movimento inválida, e não uma falha na execução do programa. Dessa forma, é possível observar que o ambiente identifica corretamente a ação e aplica a punição prevista.

## Análise das limitações

Apesar dos resultados positivos alcançados, o projeto ainda apresenta algumas limitações que podem ser consideradas em futuras melhorias.

Entre elas, destacam-se:

- O agente foi desenvolvido para um labirinto fixo de 4x4 posições.
- Os parâmetros de treinamento foram definidos manualmente, utilizando taxa de aprendizado de 0,1, fator de desconto de 0,9 e epsilon de 0,2.
- O agente possui um limite de 100 movimentos por episódio durante o treinamento.
- O processo utiliza escolhas aleatórias durante a exploração e, por esse motivo, os resultados podem variar entre diferentes execuções.
- O sistema ainda pode ser melhorado para trabalhar com labirintos de tamanhos diferentes e ambientes mais complexos.

Portanto, embora o sistema tenha apresentado resultados positivos no ambiente proposto, ainda existem possibilidades de aperfeiçoamento. Como melhorias futuras, podem ser considerados o ajuste dos parâmetros de treinamento, o aperfeiçoamento da escolha das ações e a implementação de novos labirintos.

## Integrantes

- Alaise Caetano Grigorio
- Wesley dos Santos

## Considerações finais

O desenvolvimento deste projeto permitiu aplicar, na prática, conceitos de Inteligência Artificial e Aprendizagem por Reforço por meio do algoritmo Q-Learning.
Durante esse processo, foram implementados o ambiente do labirinto, a movimentação do agente, o sistema de recompensas e punições, a Tabela Q e os testes automatizados. Além disso, foi possível acompanhar como o agente utiliza suas experiências para melhorar suas decisões ao longo do treinamento.

Com base nos resultados obtidos, verificou-se que o agente conseguiu aprender um caminho até a saída do labirinto proposto. Dessa forma, o projeto contribuiu não apenas para a compreensão do funcionamento da Aprendizagem por Reforço, mas também para o aprendizado sobre programação em C#, organização de código, testes e controle de versão com Git e GitHub.

Por fim, conclui-se que os objetivos principais do projeto foram alcançados dentro das condições estabelecidas. Entretanto, como possibilidades de trabalhos futuros, pretende-se melhorar o processo de treinamento e permitir que o agente navegue em labirintos de diferentes tamanhos e níveis de dificuldade.
