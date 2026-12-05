# Cromaria: Análise MDA

**Autores:** Brunno Santana Mota · Pettrus Bernardes Ornelas
**Disciplina:** Tópicos Especiais · **Engine:** Unity 6 · **Gênero:** ação 2D top-down com hordas

> Framework MDA (Hunicke, LeBlanc e Zubek, 2004). O **designer** pensa em Mechanics, depois Dynamics, depois Aesthetics. O **jogador** vive o caminho inverso: sente as Aesthetics, percebe as Dynamics e só então deduz as Mechanics.

---

## 1. Mechanics (regras, ações e sistemas)

| Mecânica | Descrição no protótipo |
| :--- | :--- |
| Movimento | 4 direções, sem diagonal, velocidade constante, colisão com paredes |
| Três tintas | Vermelho, Verde e Azul, trocadas com as teclas `1`, `2` e `3`; a tinta atual aparece no jogador |
| Ataque | Projétil de tinta lançado na direção do último movimento, com intervalo entre tiros |
| **Regra de cor** | O monstro só toma dano de tinta **da mesma cor** que a dele; tinta de outra cor apenas o faz piscar |
| Monstros | Perseguem o jogador em linha reta e causam dano ao encostar |
| Vida do jogador | 3 pontos de vida, com curto período de invencibilidade após cada dano; vida zerada leva ao Game Over e ao reinício da fase |
| Spawn contínuo | Monstros de cor aleatória surgem dentro do mapa, longe do jogador (fora da tela), até um limite de monstros vivos |
| Orbes | Cada monstro derrotado dropa 1 orbe; a coleta é automática ao encostar; contador `X / Y` na tela |
| Portal | Começa apagado; só ativa quando todas as orbes da fase foram coletadas; ao entrar, carrega a próxima fase |
| Mundo ganha cor | Ao completar as orbes, o chão sai do cinza e ganha cor em poucos segundos |
| Fases | Fase 1: 5 orbes e até 6 monstros vivos. Fase 2: 7 orbes, até 16 monstros vivos, mapa maior e obstáculos |
| Câmera | Acompanha o jogador, e os mapas podem ser maiores que a tela |

## 2. Dynamics (comportamentos que emergem das regras)

Nenhuma destas está escrita como regra. Elas surgem da combinação das mecânicas.

- **Triagem de cores sob pressão.** Monstros de cores diferentes chegam ao mesmo tempo, então o jogador decide qual cor atacar primeiro e alterna de tinta o tempo todo.
- **Kiting e alinhamento.** O monstro é mais lento que o jogador e o tiro só sai em 4 direções. O jogador aprende a recuar enquanto se alinha com o alvo antes de atirar.
- **Risco e recompensa da orbe.** A orbe cai onde o monstro morreu, muitas vezes perto de outros monstros. Buscar a orbe expõe o jogador a dano.
- **Escalada de pressão.** Como os monstros surgem continuamente até o limite, demorar a coletar as orbes significa enfrentar uma horda cheia por mais tempo.
- **Custo do erro.** Atirar na cor errada não causa dano e gasta o intervalo entre tiros, o que deixa o jogador vulnerável por um instante.
- **Pico e alívio.** Ao coletar a última orbe, o surgimento de monstros para, o portal acende e o mundo ganha cor: a tensão cai de uma vez.

## 3. Aesthetics (a experiência e a emoção do jogador)

Usando a taxonomia do MDA:

| Estética | Peso | Onde aparece |
| :--- | :--- | :--- |
| **Desafio** | Principal | Decidir a cor certa rapidamente, sobreviver à horda, atravessar o mapa até o portal |
| **Sensação** | Secundária | Tintas coloridas, feedback ao acertar, som da coleta, mundo ganhando cor |
| **Descoberta** | Secundária | Perceber a regra de cor, aprender a ler a horda e escolher o caminho |
| **Fantasia / Narrativa** | Leve | Aventureiro que reacende as lanternas e devolve a cor ao mundo |

Estéticas que o jogo **não** busca: Companheirismo, Expressão e Submissão (jogo de relaxamento).

## 4. Cadeia Mechanics → Dynamics → Aesthetics

| Mechanics | Dynamics | Aesthetics |
| :--- | :--- | :--- |
| Regra de cor + três tintas + troca por teclas | Triagem de cores sob pressão | Desafio |
| Spawn contínuo + perseguição + dano por contato | Escalada de pressão e kiting | Desafio (tensão) |
| Orbe dropada no local da morte + portal condicionado | Risco e recompensa | Desafio e Descoberta |
| Mundo ganha cor + sons | Alívio após o pico de tensão | Sensação e Fantasia |
| Fases com mais orbes, mais monstros e mapas maiores | Curva de dificuldade crescente | Desafio |

## 5. Decisões de design e escopo

- **Spawn contínuo em vez de quantidade fixa de monstros.** Mais divertido no estilo de horda e evita que o jogador fique sem monstros para a cor que precisa. O GDD foi atualizado.
- **Perseguição em vez de patrulha.** Cria pressão constante e é mais simples de implementar e entender.
- **Monstros atravessam paredes.** São movidos por script (corpo cinemático), o que simplifica o movimento. Foi assumido como decisão de escopo do protótipo.
- **Movimento em 4 direções.** Torna o alinhamento do tiro uma decisão do jogador.
- **Arte mínima.** Quadrados coloridos comunicam a mecânica de cor, que é o centro do jogo.

## 6. Limitações conhecidas e próximos passos

- Arte provisória (formas simples coloridas), sem sprites finais.
- Áudio parcial: a coleta de orbe está implementada; ataque, morte do monstro e ativação do portal aceitam clipes de áudio assim que forem adicionados.
- Sem tela de transição entre fases (a próxima fase carrega direto).
- Balanceamento inicial, a ajustar com mais testes de jogo (monstros vivos, intervalo de surgimento e número de orbes).

## 7. Como observar o MDA em um teste de jogo

1. Peça a alguém que jogue a Fase 1 sem explicar a regra de cor.
2. Anote quando a pessoa **percebe** que a cor importa (Descoberta).
3. Observe se ela alterna de tinta com frequência e se recua enquanto atira (Dynamics).
4. Pergunte qual foi o momento mais tenso e o mais satisfatório (Aesthetics).
