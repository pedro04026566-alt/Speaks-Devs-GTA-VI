# Speaks Devs — GTA VI PC (Build v12 / Engine v9)

Build otimizada, portátil e auto-adaptativa de **GTA VI no PC** mantida pela equipe **Speaks Devs** — pronta para baixar, extrair na pasta do jogo e rodar em qualquer configuração de hardware (AMD, NVIDIA ou Intel).

> **Aviso:** Este repositório contém **apenas** o launcher open-source da **Speaks Devs**, a engine de tradução D3D12 (`victory.exe` v9), os filtros seguros de shaders RT, os patches limpos de `write-sites` e os scripts de inicialização. **Nenhum arquivo do jogo (`.rpf`, executável do jogo ou saves pessoais) é incluído.**

---

## Download Rápido (Pronto para Jogar)

Baixe o pacote compilado pronto na página de **[Releases (`v12.0`)](https://github.com/pedro04026566-alt/Speaks-Devs-GTA-VI/releases/latest)** ou diretamente em:
- **[`releases/SpeaksDevs-GTA6-v12.zip`](releases/SpeaksDevs-GTA6-v12.zip)** — ou acesse os arquivos individuais na pasta [`build/`](build/).

---

## Novidades da Build v12 (Port PC + Estabilidade Anti-TDR/OOM)

1. **`settings.xml` PC criado automaticamente na 1ª execução:** quem baixa a build num PC limpo já inicia com o perfil visual nítido de PC (`AF 16×`, `VRS Off`, `Motion Blur Off`, `CleanSharp`, `decorationResolutionShift=1`, `maxTexUpgradesPerFrame=96`, `VSync 0`, resolução nativa do monitor) desde o primeiro boot.
2. **GPU de Alto Desempenho automática no Windows:** o launcher registra `engine\victory.exe` em `HKCU\Software\Microsoft\DirectX\UserGpuPreferences` (`GpuPreference=2;`), garantindo que notebooks e PCs com GPU integrada + dedicada usem a placa dedicada automaticamente.
3. **Controles GTA PC aprimorados (`19` atalhos, *polling* `1 ms`):** adicionados `Alt Esq.` (D-Pad ↓ / personagem/zoom), `B` (R3 / olhar atrás) e `T` (D-Pad ↑ / celular) sem conflito com teclas nativas, com latência de varredura reduzida pela metade (`2 ms` → `1 ms`).
4. **Backup de Saves com 1 clique:** novo botão **Backup** no rodapé do launcher cria uma cópia datada (`saves-backup-yyyyMMdd-HHmmss`) da pasta de saves sem sobrescrever backups antigos.
5. **Estabilidade Anti-TDR/OOM em 16 GB RAM / 8 GB VRAM:** `VICTORY_PRESSURE_FREE_MB=256` / `CLEAR=512`, `VICTORY_TEXTURE_ROOM_PERCENT=90`, `VICTORY_EARLY_TEXTURES_MS=20`, `VICTORY_TEXTURE_STAGE_MS=35` e `victory-write-sites.txt` limpo (`24` offsets válidos, `0` avisos — removido o offset inválido `4da9442`).

---

## Como Instalar e Usar

1. Extraia todo o conteúdo de **`SpeaksDevs-GTA6-v12.zip`** dentro da pasta onde está o seu `game_scarlett_master.exe` (ou em uma subpasta dentro dela).
2. Abra **`SpeaksDevs.exe`** (ou clique duas vezes em **`Iniciar GTA 6 - Speaks Devs.bat`**).
3. Na primeira abertura, o launcher **Speaks Devs** detecta automaticamente:
   - **GPU e VRAM** (DXGI — AMD / NVIDIA / Intel)
   - **CPU** (núcleos físicos e threads lógicas)
   - **Memória RAM** disponível e espaço livre em disco
   - **Monitor nativo** (resolução exata e taxa de atualização em Hz)
   ...e aplica automaticamente o perfil ideal + `settings.xml` PC!
4. Se o executável do jogo não for detectado automaticamente, clique em **Procurar...** e selecione `game_scarlett_master.exe`.
5. Clique em **INICIAR GTA 6**.

---

## Principais Otimizações Verificadas no Mundo Aberto

Testado continuamente por **6 minutos (362.1 s)** no mundo aberto (Ryzen 7 5700X 8C/16T + Radeon RX 6600 LE 8 GB + 16 GB RAM) com **`0` erros**, **`0` quedas de VRAM (`NoRoomEvents=0`)**, **`0` avisos de `write-sites`** e picos de até `12.126 draws/frame`:

| Otimização | Efeito Medido no Mundo Aberto |
|---|---|
| **Bypass de Guardas (`STORE_BESIDE=1` + `GUARD_REST=15000`)** | Reduziu travas de guarda de `158.8 ms` → `9.2–24.3 ms` (**6.5×–17× mais rápido**) |
| **24 Patches Binários Limpos (`victory-write-sites.txt`)** | Elimina escritas redundantes na carga, cortando *page faults* em **~4–5×** com `0` avisos |
| **Fila DMA Dedicada (`RELAY=2`, `RELAY_COPY=1`, `FETCH_CHECK=1`, `CARD_STEPS=1`)** | Reduziu esperas de leitura GPU→CPU de `31.4 ms` → `5.3–6.0 ms` (**5.2×–5.9× mais rápido**) |
| **Agrupamento Seguro (`JOIN_PARTS=5`, `JOIN_LISTS=24`, `FILL_TITLE=1`)** | Elevou a eficiência da GPU (`11.9–14.7 ms` médios na RX 6600 LE, ocupação útil `55–69%`) |
| **Proteção Anti-TDR/OOM (`PRESSURE_FREE_MB=256/512`, `ROOM_PERCENT=90`, `INPLACE=0`)** | Zero quedas `0x887A0007` em 362.1 s contínuos, mantendo `RAM` livre (`min 124 MB`, média `1.696 MB`) e `NoRoomEvents=0` |
| **Correção de Objetos Sumindo (`INDIRECT_REST=0`)** | Impede que um registro indireto estourado zere a geometria restante da lista |
| **Visual PC Nítido + GI Dinâmica (`AMBIENT=0.90`, `MOST=1.15`)** | Fim das paredes pretas em áreas sombreadas + 720p (`0.6667`) + CAS `0.45` + AF `16×` + `VRS Off` + `decorationResolutionShift=1` |
| **Filtro Expandido RT (`rt_safe_extra_hashes.txt`)** | Pula `1.090` shaders pesados de Ray Tracing com segurança e `0` erros |

> **Nota técnica de desempenho:** Em CPUs 8C/16T (como o Ryzen 7 5700X), o limite no mundo aberto denso (`7.900–12.100 draws/frame`) está na tradução de comandos na CPU (enquanto a GPU RX 6600 LE leva apenas `11.9–14.7 ms`), entregando **`~6.3–11.5 FPS reais` (`~13–23 FPS` com FrameGen 2×)** conforme a densidade do cenário.

---

## Controles e Dicas

- **Teclado & Mouse GTA PC:** ativo por padrão no launcher (`19` atalhos sem conflito, *polling* de `1 ms`).
- **`F3`:** ativa/desativa o HUD de FPS e VRAM na tela a qualquer momento (`VICTORY_PANEL=0` por padrão para economizar CPU/GPU).
- **`F8`:** pausa/retoma a tradução de teclado para controles Xbox.
- **Backup de Saves:** clique em **Backup** no rodapé do launcher antes de testar saves novos.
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
