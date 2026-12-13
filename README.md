# Projeto de Inteligência Artificial – Agente no Labirinto

## Sobre o projeto

Este projeto está sendo desenvolvido como parte da disciplina de Inteligência Artificial do Instituto Federal de Sergipe (IFS), Campus Itabaiana. A proposta é criar um programa em C# capaz de aprender a encontrar a saída de um labirinto por meio da Aprendizagem por Reforço.

Para isso, foi desenvolvido um agente que percorre o ambiente, identifica os caminhos possíveis e tenta evitar os obstáculos até alcançar seu objetivo. Inicialmente, ele não conhece o melhor caminho, então precisa realizar tentativas e aprender com os resultados de cada movimento.

A partir de recompensas e punições, o agente consegue melhorar suas escolhas ao longo do treinamento, utilizando as experiências anteriores para tomar decisões.

## Tema escolhido

O tema escolhido para o desenvolvimento do projeto foi **Aprendizagem por Reforço**, uma área da Inteligência Artificial em que um agente aprende por meio de suas próprias experiências e das consequências de suas ações.

Neste projeto, está sendo utilizado o algoritmo **Q-Learning**, que permite ao agente aprender quais ações são mais vantajosas em cada posição do labirinto.

## Objetivo

O principal objetivo é desenvolver um agente capaz de aprender a encontrar a saída de um labirinto, aplicando os conceitos de Aprendizagem por Reforço.

Além disso, o projeto busca compreender, na prática, como um agente pode aprender por meio de tentativas, recompensas e punições, melhorando suas decisões ao longo do treinamento.

## Linguagem e tecnologias utilizadas

O projeto está sendo desenvolvido em **C#**, utilizando o **.NET 10.0** e os conceitos de programação orientada a objetos para organizar o código e separar as responsabilidades de cada classe.

Também estão sendo utilizados o Visual Studio para o desenvolvimento, o Git e o GitHub para o controle de versão e o armazenamento do código, além de testes unitários para verificar o funcionamento do sistema.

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

## Resultados alcançados

Até o momento, já foram implementadas as principais funcionalidades do projeto, incluindo a criação do labirinto, a movimentação do agente, o sistema de recompensas e punições e o algoritmo Q-Learning.

Após 1.000 episódios de treinamento, o agente conseguiu utilizar os valores aprendidos na Tabela Q para encontrar a saída do labirinto em um teste posterior, realizando o percurso em seis movimentos.
Também foram desenvolvidos testes unitários para verificar o funcionamento das classes e das funcionalidades implementadas. Até o momento, **23 testes foram executados com sucesso**.

## Integrantes

- Alaise Caetano Grigorio
- Wesley dos Santos

## Status do projeto

O projeto continua em desenvolvimento. Com a implementação do Q-Learning e dos testes automatizados, a próxima etapa será realizar ajustes, melhorar a apresentação do sistema e preparar a demonstração final, buscando deixar o funcionamento do agente cada vez mais claro.
