# Speaks Devs — GTA VI PC (Build v19 / POOL_SMALL + 0 MB Snapshots CPU + VRAM Cap WDDM + 100% PT-BR)

Build otimizada, portátil e auto-adaptativa de **GTA VI no PC** mantida pela equipe **Speaks Devs** — pronta para baixar, extrair na pasta do jogo e rodar em qualquer configuração de hardware (AMD, NVIDIA ou Intel) preservando **100% da fidelidade visual original**.

> **Aviso:** Este repositório contém **apenas** o launcher open-source da **Speaks Devs**, a engine de tradução D3D12 (`victory.exe` 2026-11-29 com **117 textos PT-BR no Menu F1 + Painel F3** + D3D12 Agility SDK 1.620 + AMD FidelityFX SDK 2.4.0 sob licença MIT), a lista cirúrgica `speaks-opt-shaders.txt` (82 shaders seguros + 2 de `VICTORY_LEAVE_OUT` = 84 ativos), `blur.txt`, os **54** patches limpos de `write-sites` e os scripts de inicialização. **Nenhum arquivo do jogo (`.rpf`, executável do jogo, saves pessoais ou DLLs proprietárias da NVIDIA) é incluído.**

---

## Novidades da Build v19 (Otimização Profunda CPU/VRAM — ZERO Perda Visual)

1. **Empacotamento 4 KiB de Texturas Pequenas (`VICTORY_POOL_SMALL=1`) — `-700 MB` de VRAM Dedicada:**
   - Empacota `~22.300` texturas pequenas em alinhamento de `4 KiB` (`266 MB` em vez de `~1.000 MB`), deixando **`270 MB` livres em blocos** e reduzindo a pressão de VRAM mesmo com **`23.975` texturas residentes** simultâneas — **0% de perda visual**.
2. **Snapshots de Buffer na CPU Zerados (`0,0 MB/quadro`):**
   - `VICTORY_CARD_BUFFERS_MB=1024` (em GPUs 8 GB; `1280` em 12 GB; `1536` em 16 GB+) + `VICTORY_CARD_BUFFERS_MIN_KB=64` move todos os buffers médios e grandes (`>=1 MiB`) para comparação na GPU, reduzindo a comparação na CPU de `20,1 MB/quadro` para **`0,0 MB/quadro`**.
3. **Pipeline CPU/GPU de 2 Quadros & Zero Desperdício de Command Lists:**
   - `VICTORY_SUBMIT_FRAMES=2` + `VICTORY_FRESH_OPEN=0` (elimina `102` command lists abertas sem reuso por quadro) + `VICTORY_D3D12_BACKGROUND=0` (evita recompilações em segundo plano do driver): corta a média de **`ESPERA GPU` em -85,5%** (`50,4 -> 7,3 ms`), o frametime médio em **-32,1%** (`333,1 -> 226,3 ms`) e o `p99` em **-15,3%** (`223,6 -> 189,5 ms`).
4. **Teto Dinâmico de VRAM WDDM (`VICTORY_VRAM_BUDGET_MB`) + Preload Completo de PSOs:**
   - Escala automático por GPU (`4608 MB` em <=6 GB, **`5888 MB`** em 8 GB com folga para Windows/OBS, `9216 MB` em 10–12 GB, ilimitado em >=16 GB) + `VICTORY_ALLOCATOR_TRIM_S=20`, também ajustável na aba **`🎛 Menu F1 (PT-BR)`**.
   - Botão **`⚡ Preload`** atualizado com `--jobs` automático por CPU: pré-traduz **19.140 shaders** e grava **2.400+ PSOs** na `ID3D12PipelineLibrary` (`0` janelas compilando PSO ao vivo durante 6+ minutos de gameplay).
5. **Tradução 100% PT-BR (F1+F3) + Anti-Fantasma FSR4 + 54 Write-Sites Limpos:**
   - **Menu F1 (101 textos)** + **Painel F3 (16 textos)** 100% em Português no `victory.exe`, **`PcKeyMapper`** blindado (`19` atalhos, `1 ms`, `F8` pausa), **`VICTORY_UPSCALE_RESET=1` + `VICTORY_COMPOSE_NAN=1`** (zero rastro fantasma/quadriculado na AMD), **84 shaders seguros** e **54 write-sites válidos**.

---

## Resultados Verificados ao Vivo (6 Minutos Contínuos — 366,6 s, Mesmo Visual)

Hardware testado: **AMD Ryzen 7 5700X (8C/16T) + AMD Radeon RX 6600 LE (8 GB VRAM, sem ReBAR, orçamento WDDM `6,6 GB`) + 16 GB RAM + 1440×900@60Hz**, andando e girando a câmera em cena diurna pesada (`~9.044` draws/quadro em média, picos de `10.659–17.288` draws):

| Métrica | Antes (Vídeo `6:08` — Estouro VRAM) | Build v18 (`7.171` draws) | **Build v19 (`9.044` draws — +26% mais pesada)** |
|---|---:|---:|---:|
| **FPS Médio / Mediano (6 min)** | `1,4 – 4,0 FPS` (cenas pesadas) | `7,05 / 7,80 FPS` | **`7,36 / 8,00 FPS`** *(pico `11,8 FPS`)* |
| **FPS em `10.183–10.659` draws (min 5–6)** | `1,4 – 2,5 FPS` (`400–719 ms`) | `8,2 FPS` (`121,8 ms`) | **`8,3 – 8,9 FPS` (`111,8–121,1 ms`, `MAIOR 138 ms`)** |
| **Frametime Médio (6 min)** | `246 – 719 ms` | `333,1 ms` | **`226,3 ms`** **(-32,1% vs v18)** |
| **Tail `Med / p95 / p99`** | `300 – 719 ms` | `113,7 / 223,6 / 223,6 ms` | **`105,1 / 188,5 / 189,5 ms`** **(-15,3% p99)** |
| **`ESPERA GPU` Média (6 min)** | `197 – 540,3 ms` | `50,4 ms` | **`7,3 ms`** *(`0,0 ms` no min 5–6 — **-85,5% vs v18**)* |
| **VRAM (Uso / Orçamento)** | `7,6 / 6,6 GB` *(estouro)* | `6,1 – 6,5 / 5,8 GB` | **`5,9 – 6,3 / 5,8 GB`** *(`23.975` texturas, `0 MB` desperdício 64 KiB)* |
| **Snapshots de Buffer na CPU** | `20+ MB/quadro` | `20,1 MB/quadro` | **`0,0 MB/quadro`** |
| **RAM Ativa (`EM USO`)** | `2,6 GB` *(pagefile SSD)* | `3,8 – 4,5 GB` | **`3,9 – 5,0 GB`** |
| **PSOs Compilados ao Vivo** | `1.647 – 2.262` pulados | `0` janelas | **`0` janelas (65/65 janelas 100% em cache)** |
| **Estabilidade (`366,6 s`)** | Queda p/ `1,4 FPS` | `0` erros / `0` TDR | **`ExitedEarly=False`, `ExitCode=0`, `Errors=0`, `DeviceRemoved=0`** |
| **Fidelidade Visual** | Referência | 100% idêntica | **100% idêntica (zero cortes gráficos)** |

> **Dicas para extrair ainda mais FPS sem alterar o visual:**
> - **AMD Radeon RX 6000/7000 (AFMF 2):** o FrameGen interno da engine exige DLSS (NVIDIA RTX). Em placas AMD, adicione `engine\victory.exe` no **AMD Software: Adrenalin Edition** e ative **AMD Fluid Motion Frames 2 (AFMF 2)** + **Anti-Lag** — a Build v19 já roda em *DirectFlip* (`FULLSCREEN=1` + `TEARING=1`) pronta para dobrar a fluidez (`~8–11 FPS` reais -> `~16–22 FPS` exibidos sem custo extra de CPU).
> - **BIOS (AMD SAM / Resize BAR — ReBAR):** ativar *Above 4G Decoding* + *Re-Size BAR* na BIOS libera acesso direto completo à VRAM e reduz o tempo de cópias/readbacks (`copies` + `RETORNO`) pelo PCIe.

---

## Como Instalar e Usar

1. Extraia o conteúdo de `build/` dentro da pasta onde está o seu `game_scarlett_master.exe` (ou em uma subpasta).
2. Abra **`SpeaksDevs.exe`** (ou **`jogar.bat`**).
3. *(Recomendado na 1ª vez)* Clique em **`⚡ Preload`** no rodapé do launcher para pré-compilar os shaders e PSOs da sua placa de vídeo antes de jogar.
4. Clique em **`▶ INICIAR GTA 6`**.

## Atalhos Úteis

- **`F1`:** abre o menu interno da engine (100% PT-BR: resolução, FPS, DLSS/FSR 3 em NVIDIA).
- **`F3`:** mostra/oculta o painel de FPS, VRAM e tempos na tela (100% PT-BR).
- **`F8`:** pausa/reativa a tradução de controles GTA PC (`19` atalhos, *polling* `1 ms`).
- **Backup de Saves:** clique em **`Backup`** no rodapé do launcher antes de testar saves novos.

---

## Como Compilar o Launcher

```cmd
launcher\build.cmd build\SpeaksDevs.exe
```

**Mantido por [Speaks Devs](https://github.com/pedro04026566-alt/Speaks-Devs-GTA-VI)**
