# Projeto de Inteligência Artificial - Agente no Labirinto

## Sobre o projeto

Este projeto está sendo desenvolvido para a disciplina de Inteligência Artificial do Instituto Federal de Sergipe (IFS), Campus Itabaiana.

A ideia é criar um programa em C# onde um agente consiga aprender a encontrar a saída de um labirinto. Para isso, ele terá que andar pelo ambiente, desviar dos obstáculos e tentar chegar até o objetivo.
No começo, o agente não saberá qual caminho seguir. Com o passar das tentativas, ele deverá aprender quais movimentos são melhores através de recompensas e punições.

## Tema escolhido

Aprendizagem por Reforço.

## Objetivo

Desenvolver um agente que consiga aprender a sair de um labirinto, utilizando conceitos de Inteligência Artificial.

## Linguagem utilizada

- C#

## Como o projeto vai funcionar

O labirinto terá um ponto de início, uma saída, caminhos livres e obstáculos.

O agente poderá realizar quatro movimentos:

- Cima;
- Baixo;
- Esquerda;
- Direita.

Cada movimento poderá gerar uma recompensa ou uma punição, dependendo do que acontecer. Assim, o agente poderá aprender com suas tentativas e melhorar suas escolhas.

## Classes planejadas

- **Ambiente:** será responsável pelo labirinto.
- **Agente:** representará o personagem que irá percorrer o labirinto.
- **Posicao:** guardará a localização do agente.
- **Acao:** representará os movimentos que poderão ser realizados.

## Autor

Alaise Caetano Grigorio

## Status do projeto

Projeto em desenvolvimento.
