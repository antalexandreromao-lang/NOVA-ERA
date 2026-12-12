# NOVA ERA — protótipo battle royale

Esta versão transforma a base NOVA ERA em um protótipo original de battle royale, inspirado no gênero, sem copiar personagens, marcas, mapas ou arquivos proprietários de outros jogos.

## O que foi adicionado

- Sequência de transporte aéreo, salto e descida até a cidade.
- HUD de partida com fase, zona e munição.
- Três armas originais: rifle, SMG e shotgun.
- Munição, recarga com `R` e troca com `1`, `2` e `3`.
- Loot espalhado pelo mapa para trocar arma ou pegar munição.
- Zona segura visual e dano fora da zona.
- Integração automática na cena `Assets/Town Shooter/game_scene/main_scene.unity`.

## Como testar

1. Abra o projeto com Unity 2019.3.5f1 ou uma versão compatível.
2. Abra `Assets/menu/mainmenu.unity` e pressione Play.
3. Clique em Play no menu.
4. Aguarde a fase de avião e queda; depois use `WASD`, mouse, clique esquerdo, `R`, `1`, `2` e `3`.
5. Aproxime-se dos cubos coloridos no mapa para coletar loot.

A cena usa UI runtime e primitives para que o protótipo funcione sem depender de novos pacotes ou assets externos. O próximo passo recomendado é trocar a aeronave e o loot de protótipo por prefabs visuais, criar botões touch para Android e substituir a zona circular por um sistema de mapa/minimapa.

## Controles Android

No Android, a metade esquerda da tela funciona como joystick virtual; arraste a metade direita para mirar. Os botões de combate ficam no canto direito: `ATIRAR`, `REC`, `1`, `2`, `3` e `CURA`. O projeto usa o identificador `com.novaera.game` e o nome de produto `NOVA ERA`.
