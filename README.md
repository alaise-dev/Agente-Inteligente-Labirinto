# Projeto de Inteligência Artificial – Agente no Labirinto

## Sobre o projeto

Este projeto está sendo desenvolvido como parte da disciplina de Inteligência Artificial do Instituto Federal de Sergipe (IFS), Campus Itabaiana.
A proposta surgiu da ideia de criar um programa em C# capaz de aprender a encontrar a saída de um labirinto. Para isso, será desenvolvido um agente que deverá percorrer o ambiente, identificar os caminhos possíveis e evitar os obstáculos até conseguir chegar ao seu objetivo.

No início, o agente não terá conhecimento sobre qual caminho seguir. Por isso, precisará realizar algumas tentativas e aprender com os resultados de cada movimento. Através de recompensas e punições, a ideia é que ele consiga melhorar suas escolhas ao longo do tempo.

## Tema escolhido

O tema escolhido para o desenvolvimento do projeto foi **Aprendizagem por Reforço**, uma área da Inteligência Artificial em que um agente aprende por meio de suas próprias experiências e das consequências de suas ações.

## Objetivo

O principal objetivo é desenvolver um agente que consiga aprender a encontrar a saída de um labirinto, utilizando os conceitos de Aprendizagem por Reforço. Dessa forma, pretende-se compreender melhor como esse tipo de aprendizagem funciona na prática.

## Linguagem utilizada

O projeto está sendo desenvolvido em **C#**, utilizando os conceitos de programação orientada a objetos para organizar o código e separar as responsabilidades de cada classe.

## Como o projeto vai funcionar

O ambiente será formado por um labirinto com uma posição inicial, uma saída, caminhos livres e obstáculos. Dentro desse espaço, o agente poderá se movimentar em quatro direções: cima, baixo, esquerda e direita.

A cada tentativa, o ambiente verificará o resultado do movimento. Dependendo da situação, o agente poderá receber uma recompensa ou uma punição. Assim, com o passar das experiências, ele deverá aprender quais movimentos são mais vantajosos para conseguir chegar até a saída.

## Classes planejadas

Para organizar o desenvolvimento, foram definidas algumas classes que representam os principais elementos do projeto:

- **Ambiente:** responsável por armazenar e representar o labirinto, incluindo os caminhos e obstáculos.
- **Agente:** representa o personagem que irá percorrer o labirinto.
- **Posicao:** guarda as coordenadas que indicam onde o agente está localizado.
- **Acao:** representa os movimentos que o agente poderá realizar durante a navegação.

## Autora

Alaise Caetano Grigorio

## Status do projeto

O projeto está em desenvolvimento. Até o momento, já foram criadas as classes principais, estruturado o ambiente do labirinto e implementados os primeiros testes unitários. As próximas etapas serão voltadas para o desenvolvimento da aprendizagem do agente.
