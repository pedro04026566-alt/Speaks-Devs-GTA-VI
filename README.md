# Speaks Devs — GTA VI PC (Build v11 / Engine v9)

Build otimizada, portátil e auto-adaptativa de **GTA VI no PC** mantida pela equipe **Speaks Devs** — pronta para baixar, extrair na pasta do jogo e rodar em qualquer configuração de hardware (AMD, NVIDIA ou Intel).

> **Aviso:** Este repositório contém **apenas** o launcher open-source da **Speaks Devs**, a engine de tradução D3D12 (`victory.exe` v9), os filtros seguros de shaders RT, os patches de `write-sites` e os scripts de inicialização. **Nenhum arquivo do jogo (`.rpf`, executável do jogo ou saves pessoais) é incluído.**

---

## Download Rápido (Pronto para Jogar)

Baixe o pacote compilado pronto em:
- **[`releases/SpeaksDevs-GTA6-v11.zip`](releases/SpeaksDevs-GTA6-v11.zip)** (~9.15 MB) — ou acesse diretamente a pasta [`build/`](build/).

---

## Como Instalar e Usar

1. Extraia todo o conteúdo de **`SpeaksDevs-GTA6-v11.zip`** dentro da pasta onde está o seu `game_scarlett_master.exe` (ou em uma subpasta dentro dela).
2. Abra **`SpeaksDevs.exe`** (ou clique duas vezes em **`Iniciar GTA 6 - Speaks Devs.bat`**).
3. Na primeira abertura, o launcher **Speaks Devs** detecta automaticamente:
   - **GPU e VRAM** (DXGI — AMD / NVIDIA / Intel)
   - **CPU** (núcleos físicos e threads lógicas)
   - **Memória RAM** disponível e espaço livre em disco
   - **Monitor nativo** (resolução exata e taxa de atualização em Hz)
   ...e aplica automaticamente o perfil ideal para o seu PC!
4. Se o executável do jogo não for detectado automaticamente, clique em **Procurar...** e selecione `game_scarlett_master.exe`.
5. Clique em **INICIAR GTA 6**.

---

## Principais Otimizações da Build v11

| Otimização | Efeito Medido no Mundo Aberto |
|---|---|
| **Bypass de Guardas (`STORE_BESIDE=1` + `GUARD_REST=15000`)** | Reduziu travas de guarda de `158.8 ms` → `9.2–15.8 ms` (**10×–17× mais rápido**) |
| **24 Patches Binários (`victory-write-sites.txt`)** | Elimina escritas redundantes na carga, cortando *page faults* em **5.1×** (`21.449` → `4.225`) |
| **Fila DMA Dedicada (`RELAY_COPY=1` + `FETCH_CHECK=1`)** | Reduziu esperas de leitura GPU→CPU de `31.4 ms` → `5.3 ms` (**5.9× mais rápido**) |
| **Agrupamento Seguro (`JOIN_PARTS=5`, `JOIN_LISTS=24`, `FILL_TITLE=1`)** | Cortou submissões e subiu a ocupação útil da GPU de **`30%` → `55–69%`** |
| **Correção de Objetos Sumindo (`INDIRECT_REST=0`)** | Impede que um registro indireto estourado zere a geometria restante da lista |
| **Streaming & RAM 16 GB (`DSTORAGE_IO=direct`, `INPLACE=0`, `TEXTURE_KEEP=1`)** | Destravou o *prefetch* de texturas (`14.110` → `770–1.153` pendentes) sem travar em 8 GB VRAM |
| **Visual PC Nítido + GI Dinâmica (`AMBIENT=0.90`, `MOST=1.15`)** | Fim das paredes pretas em áreas sombreadas + 720p (`0.6667`) + CAS `0.45` + AF `16×` + `decorationResolutionShift=1` |
| **Filtro Expandido RT (`rt_safe_extra_hashes.txt`)** | Pula `1.090` shaders pesados de Ray Tracing com segurança e `0` erros em teste contínuo de 6 minutos |

---

## Controles e Dicas

- **Teclado & Mouse GTA PC:** ativo por padrão no launcher (`16` atalhos, *polling* de `2 ms`).
- **`F3`:** ativa/desativa o HUD de FPS e VRAM na tela a qualquer momento (`VICTORY_PANEL=0` por padrão para economizar CPU/GPU).
- **`F8`:** pausa/retoma a tradução de teclado para controles Xbox.
- **Menor delay nos controles:** se preferir resposta mais imediata no lugar de quadros interpolados, desmarque **Gerador de Quadros 2×** no launcher.
- **Trocou de hardware ou monitor?** Clique em **Auto-Detectar PC** no topo do launcher.

---

## Como Compilar o Launcher a Partir do Código-Fonte

O launcher em [`launcher/SpeaksDevsLauncher.cs`](launcher/SpeaksDevsLauncher.cs) é escrito em C# WPF puro (zero dependências externas) e compila diretamente com o `.NET Framework 4.x` já presente no Windows:

```cmd
launcher\build.cmd build\SpeaksDevs.exe
```

---

**Mantido por [Speaks Devs](https://github.com/pedro04026566-alt/Speaks-Devs-GTA-VI)**
