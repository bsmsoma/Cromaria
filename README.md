# 🎨 Cromaria — Game Design Document

> Ação / aventura 2D top-down: enfrente monstros de tinta e devolva luz e cor a um mundo mergulhado na escuridão.

**Autores:** Brunno Santana Mota · Pettrus Bernardes Ornelas
**Projeto acadêmico** · Engine: Unity 6 (`6000.5.7f1`) · Linguagem: C#

---

## 1. Visão Geral

| | |
| :--- | :--- |
| **Gênero** | Ação / Aventura 2D Top-Down |
| **Plataforma** | Desktop |
| **Público-alvo** | Estudantes / jogadores casuais |

**Proposta:** um aventureiro enfrenta hordas de monstros de tinta num mundo que perdeu a cor. **Cada monstro tem uma cor e só pode ser derrotado por uma tinta igual à sua**, o que transforma cada combate numa decisão rápida: qual cor usar agora? Ao vencer os monstros, o jogador reacende as lanternas de cada área e devolve luz e cor ao mundo.

---

## 2. História e Tema

O mundo de **Cromaria** era mantido vivo por lanternas que espalhavam luz e cor por todas as regiões. Uma névoa sombria apagou as lanternas e, da tinta que escorreu delas, nasceram monstros que agora guardam cada área e mantêm o mundo no escuro.

**Tema visual:** contraste entre luz e sombra. Cada área começa escura e dessaturada e ganha cor quando sua lanterna é acesa.

---

## 3. Mecânicas Principais

### 3.1 Movimento do Jogador
- Movimento livre em 4 direções (cima, baixo, esquerda, direita), sem diagonal.
- Movimento contínuo enquanto a tecla estiver pressionada, com velocidade constante.
- Colisão com paredes e obstáculos do mapa.
- A última direção de movimento define a direção do ataque.

### 3.2 Combate
- O ataque (projétil de tinta) sai na direção do último movimento.
- O jogador alterna entre três tintas: **Vermelho**, **Verde** e **Azul**.
- Monstros possuem vida e só tomam dano de tinta **da mesma cor** que a deles. Tinta de outra cor não causa dano.
- Valores de dano e cooldown são iniciais e serão ajustados no balanceamento.

### 3.3 Inimigos
- Cada fase possui uma quantidade fixa de monstros.
- Comportamento básico:
  - patrulha simples ou movimento aleatório;
  - ao encostar no jogador, causa dano;
  - ao morrer, desaparece do mapa e **dropa 1 orbe obrigatoriamente**.

### 3.4 Orbes
- Cada monstro dropa exatamente **1 orbe**.
- Orbes ficam visíveis no chão após a morte do inimigo.
- O jogador coleta automaticamente ao encostar.
- Orbes coletadas são acumuladas na fase atual.

### 3.5 Portal de Fase
- Cada mapa possui **1 portal**, que inicia **desativado**.
- Só é ativado quando **todas** as orbes da fase forem coletadas.
- Ao colidir com o portal:
  - orbes suficientes → carrega a próxima fase;
  - orbes insuficientes → nada acontece.

---

## 4. Sistema de Fases

**Estrutura de uma fase:**
- Mapa fechado (paredes delimitando a área).
- Quantidade definida de monstros.
- Orbes necessárias = quantidade de monstros da fase.
- Um portal posicionado em local fixo.

**Progressão:** fases sequenciais com dificuldade crescente (mais inimigos, mapas maiores).

---

## 5. Interface do Usuário (HUD)
- Vida do jogador.
- Tinta selecionada.
- Contador de orbes coletadas (ex.: `3 / 5`).
- Indicação visual do portal: desativado = fechado / escuro; ativado = aberto / brilhante.

---

## 6. Estados do Jogo
Menu inicial → Jogando → Fase concluída (transição) → Game Over (quando o jogador perde toda a vida).

---

## 7. Regras do Jogo
- Não é possível avançar de fase sem coletar todas as orbes.
- Cada monstro dropa apenas uma orbe.
- Orbes não são carregadas entre fases.
- O jogador reinicia a fase ao perder toda a vida.

---

## 8. Áudio
- Som de ataque.
- Som de inimigo sendo derrotado.
- Som ao coletar orbe.
- Som de ativação do portal.

---

## 🕹️ Controles

| Ação | Teclado / Mouse | Controle |
| :--- | :--- | :--- |
| **Mover** | `W` `A` `S` `D` ou setas | Analógico esquerdo / D-pad |
| **Atacar** | Clique esquerdo ou `Enter` | Botão oeste (X / □) |
| **Trocar tinta** | `1` Vermelho · `2` Verde · `3` Azul | — |

---

## 🚧 Status do Desenvolvimento

| Sistema | Responsável | Status |
| :--- | :--- | :--- |
| Movimento, troca de tinta e ataque | Dev A (Pettrus) | ✅ Feito |
| Vida do jogador, Game Over e reinício | Dev A (Pettrus) | ✅ Feito |
| HUD (vida e tinta) | Dev A (Pettrus) | ✅ Feito |
| Inimigo (cor, patrulha, dano, drop) | Dev B (Brunno) | 🔨 Script pronto, falta prefab/teste |
| Orbes e contador `X / Y` | Dev B (Brunno) | ⏳ Pendente |
| Portal e troca de fase | Dev B (Brunno) | ⏳ Pendente |
| Menu, transição de fase e áudio | — | ⏳ Pendente |

---

## 🗂️ Estrutura do Projeto

```
Assets/_Project/
├── Prefabs/          Player, Projetil, Canvas (HUD)
├── Scenes/           Test_DevA (cena de teste do player)
└── Scripts/
    ├── Shared/       InkColor + RegrasTinta (regra de cor)
    ├── Player/       ControleJogador, Projetil, VidaJogador, HUDJogador
    └── Enemy/        Inimigo
```

**Tags usadas:** `Player`, `Enemy`, `Projectile`, `Wall`, `Orb`, `Portal`.

**Branches:** `main` (estável) · `dev-a` (player) · `dev-b` (inimigos, orbes, portal).

---

## 🚀 Como Executar

1. Clone o repositório:
   ```bash
   git clone https://github.com/bsmsoma/Cromaria.git
   ```
2. Abra a pasta no **Unity Hub** com a versão `6000.5.7f1` (URP 2D, Input System).
3. Abra a cena `Assets/_Project/Scenes/Test_DevA.unity` e aperte Play.

---

## 📄 Licença

Projeto desenvolvido para fins educacionais.
