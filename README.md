# 🎨 Cromaria

> Um jogo de ação e aventura 2D Top-Down onde você combate hordas de monstros de tinta para devolver a luz e a cor a um mundo mergulhado na escuridão.

---

## 📖 Sobre o Projeto

O mundo de **Cromaria** era mantido vivo por lanternas mágicas que espalhavam luz e cor por todas as regiões. No entanto, uma névoa sombria apagou essas lanternas e, da tinta que escorreu delas, nasceram criaturas que agora guardam cada área e mantêm o mundo na penumbra.

Neste jogo, você assume o papel de um aventureiro que precisa enfrentar essas criaturas. O grande diferencial do combate está na estratégia rápida: **cada monstro possui uma cor específica e só pode ser derrotado por uma tinta da mesma cor**. Ao eliminar os inimigos e coletar suas orbes, você reativa os portais, reacende as lanternas e restaura a saturação e a vida de cada região.

---

## 🎮 Características e Mecânicas Principais

* **Identidade Visual Dinâmica:** Forte contraste entre luz e sombra. Cada fase começa escura e dessaturada, ganhando cores vibrantes conforme o jogador avança e conclui os objetivos.
* **Combate Cromático:** Ataques direcionados com base no último movimento do personagem. O jogador precisa alternar para a tinta da mesma cor do inimigo para conseguir feri-lo; tintas de outras cores não causam dano.
* **Exploração e Progressão:** 
  * Movimentação fluida em 4 direções (Cima, Baixo, Esquerda, Direita) com sistema de colisão.
  * Inimigos com padrões de patrulha que causam dano por contato e dropam **1 Orbe** ao serem derrotados.
  * **Sistema de Portais:** Cada fase possui um portal inicialmente desativado. Ele só é aberto quando **todas** as orbes dos monstros daquela fase são coletadas.
* **Dificuldade Crescente:** Fases sequenciais com mapas progressivamente maiores e maior quantidade de inimigos.

---

## 🖥️ Interface e Estados do Jogo

* **HUD (Interface de Usuário):**
  * Barra/indicador de vida do jogador.
  * Contador de orbes coletadas na fase atual (ex: `3/5`).
  * Feedback visual do estado do portal (escuro/fechado vs. brilhante/aberto).
* **Fluxo de Telas:** Menu Inicial $\rightarrow$ Gameplay $\rightarrow$ Transição de Fase $\rightarrow$ Game Over (com reinício rápido da fase atual).
* **Feedback Sonoro:** Efeitos dedicados para ataques, derrota de inimigos, coleta de orbes e ativação do portal.

---

## 🛠️ Tecnologias Utilizadas

*(Preencha esta seção com a engine e linguagens usadas no projeto, por exemplo:)*
* **Engine:** [Unity / Godot / Pygame / Construct / Outra]
* **Linguagem:** [C# / GDScript / Python / Outra]
* **Arte & Áudio:** [Aseprite / Piskel / Audacity / Outra]

---

## 🚀 Como Executar o Projeto

*(Adapte os passos abaixo de acordo com a ferramenta utilizada para desenvolver o jogo)*

1. Clone este repositório:
   ```bash
   git clone https://github.com/seu-usuario/cromaria.git
   ```
2. Abra a pasta do projeto na sua engine (ou instale as dependências necessárias).
3. Execute a cena principal (`MainMenu` ou `Fase1`).

---

## 🕹️ Controles

*(Ajuste as teclas conforme a implementação do seu código)*

| Ação | Tecla |
| :--- | :--- |
| **Mover** | `W`, `A`, `S`, `D` ou `Setas Direcionais` |
| **Atacar** | `Espaço` ou `Clique Esquerdo` |
| **Trocar Cor da Tinta** | `Q` / `E` ou `1`, `2`, `3` |

---

## 👥 Autores

Projeto desenvolvido como trabalho acadêmico por:

* **Brunno Santana Mota**
* **Pettrus Bernardes Ornelas**

---

## 📄 Licença

Este projeto foi desenvolvido para fins educacionais. Sinta-se à vontade para explorar o código!
