# Instruções para Rodar o Projeto Localmente

## Visão Geral

Este é o **Udacity Self-Driving Car Simulator** — um simulador Unity para treinar modelos de direção autônoma via behavior cloning. Ele opera em dois modos:

- **Training Mode:** humano dirige e gera dados de treinamento
- **Autonomous Mode:** modelo Python controla o carro via WebSocket

> **Atenção:** A branch `master` deste repositório está deprecada. Use a branch `Unity_2020_3` (recomendada) ou `Unity_2019_4` conforme sua versão do Unity.

---

## Pré-requisitos

### 1. Unity Hub + Unity Editor

- Baixe e instale o **Unity Hub**
- Pelo Unity Hub, instale o **Unity 2020.3.0f1** 
  - Durante a instalação, selecione o módulo **Windows Build Support** para poder gerar builds

### 2. Git com LFS

O repositório usa Git LFS (Large File Storage) para armazenar texturas e modelos 3D pesados. Sem ele, esses arquivos serão baixados como ponteiros corrompidos.

```bash
# Instalar o Git LFS (caso não tenha)
git lfs install
```

- Windows: baixe em [git-lfs.github.com](https://git-lfs.github.com)
- Verify: `git lfs version`

### 3. Python 3.x (apenas para modo autônomo)

Necessário somente se você for rodar um modelo Python de direção autônoma.

```bash
python --version   # deve ser 3.6 ou superior
python -m venv .venv
.venv\Scripts\activate
pip install python-socketio eventlet flask pillow numpy
```

---

## Instalação e Configuração

### Passo 1 — Clonar o repositório

```bash
git lfs install
git clone -b Unity_2020_3 https://github.com/udacity/self-driving-car-sim.git
cd self-driving-car-sim
```

> **Alternativa sem Git LFS:** Se a cota do LFS estiver esgotada, baixe o ZIP diretamente:
> `https://github.com/udacity/self-driving-car-sim/archive/refs/heads/Unity_2020_3.zip`
> Extraia e abra a pasta normalmente no Unity.

Se você já clonou este repositório (branch `master`), troque para a branch correta:

```bash
git fetch origin
git checkout Unity_2020_3
git lfs pull
```

### Passo 2 — Abrir no Unity

1. Abra o **Unity Hub**
2. Clique em **Open** (ou **Add project from disk**)
3. Navegue até a pasta `self-driving-car-sim` e selecione-a
4. O Unity importará todos os assets automaticamente — aguarde (pode levar alguns minutos na primeira vez)
5. Se aparecer um aviso de upgrade de versão do projeto, clique em **Continue**

> Warnings no console durante a importação são normais. Erros de compilação (`CS0246: SocketIO not found`) indicam que o Git LFS não baixou os arquivos corretamente — refaça o `git lfs pull`.

### Passo 3 — Carregar uma cena

1. No painel **Project** (parte inferior do editor), navegue até:
   `Assets/1_SelfDrivingCar/Scenes`
2. Dê duplo clique em uma das cenas disponíveis:

| Cena | Descrição |
|------|-----------|
| `LakeTrackTraining.unity` | Pista do lago — modo de treinamento manual |
| `LakeTrackAutonomous.unity` | Pista do lago — modo autônomo (Python) |
| `JungleTrackTraining.unity` | Pista da floresta — modo de treinamento |
| `JungleTrackAutonomous.unity` | Pista da floresta — modo autônomo |

3. Para visualizar a cena no **Scene View**: segure o botão direito do mouse para rotacionar e use o scroll para zoom.

---

## Rodando no Editor (Play Mode)

### Modo Training (direção manual)

1. Abra a cena `LakeTrackTraining.unity`
2. Clique no botão **Play** (▶) no topo do editor
3. Controles do carro:

| Tecla | Ação |
|-------|------|
| `↑` / `W` | Acelerar |
| `↓` / `S` | Freiar / Ré |
| `←` / `A` | Virar à esquerda |
| `→` / `D` | Virar à direita |

4. Para sair do Play Mode, clique em **Play** novamente ou pressione `Esc`.

### Modo Autonomous (modelo Python)

1. Abra a cena `LakeTrackAutonomous.unity`
2. Clique em **Play** no editor — o simulador ficará aguardando conexão WebSocket na porta `4567`
3. Em outro terminal, execute o script Python de controle:

```bash
python drive.py modelo.h5
```

O simulador se conectará automaticamente e o modelo assumirá o controle do carro.

---

## Gerando Build Standalone (Windows)

Para rodar o simulador sem o Unity Editor instalado:

1. No Unity, acesse **File → Build Settings**
2. Selecione a plataforma **Windows, Mac, Linux**
3. Em **Architecture**, selecione **x86_64**
4. Clique em **Add Open Scenes** para incluir a cena atual
5. Clique em **Build**
6. Escolha uma pasta de destino e aguarde a compilação
7. Execute o `.exe` gerado

> Dica: adicione todas as cenas necessárias antes de buildar para ter o menu principal funcional.

---

## Estrutura de Arquivos Relevante

```
self-driving-car-sim/
├── Assets/
│   ├── 1_SelfDrivingCar/
│   │   ├── Scenes/          # Cenas Unity (.unity)
│   │   └── Scripts/         # Scripts C# principais
│   │       ├── CommandServer.cs   # Servidor WebSocket
│   │       ├── CameraHelper.cs    # Captura de imagens
│   │       └── UISystem.cs        # Interface do usuário
│   └── Standard Assets/
│       └── Vehicles/Car/Scripts/  # Física e controle do carro
│           ├── CarController.cs
│           ├── CarRemoteControl.cs  # Controle via WebSocket
│           └── CarUserControl.cs   # Controle pelo teclado
├── ProjectSettings/
│   └── ProjectVersion.txt   # Versão Unity requerida
└── README.md
```

---

## Protocolo WebSocket (para integração Python)

O simulador se comunica com o cliente Python via **SocketIO** na porta `4567`.

### Dados enviados pelo simulador (telemetria)

```json
{
    "steering_angle": "0.0",
    "throttle": "0.5",
    "speed": "28.4",
    "image": "<base64 da câmera frontal>"
}
```

### Comandos enviados pelo Python para o simulador

```python
sio.emit('steer', data={
    'steering_angle': str(steering_angle),  # -1.0 a 1.0
    'throttle': str(throttle)               # 0.0 a 1.0
})
```

---

## Problemas Conhecidos e Soluções

### Erro: `CS0246: SocketIO not found` ao abrir o projeto

**Causa:** Git LFS não baixou os arquivos corretamente.

**Solução:**
```bash
git lfs pull
```
Se persistir, baixe o ZIP do repositório diretamente.

### Log file crescendo sem controle (Windows/Linux)

**Causa:** Simulador não conectado ao WebSocket (modo autônomo sem cliente Python).

**Solução:** Crie um arquivo de log vazio e remova a permissão de escrita:

- Windows: localize `%USERPROFILE%\AppData\LocalLow\` e restrinja permissões do `.log`
- Linux: `chmod 444 <arquivo_de_log>`

### Simulador com comportamento incorreto em sistemas com locale não-inglês (Linux)

**Solução:**
```bash
sudo locale-gen "en_US.UTF-8"
sudo dpkg-reconfigure locales  # selecione en_US.UTF-8
# reinicie o sistema
```

Ou via interface: **Language Support → Regional Formats → English (United States)** e reinicie.

### Unity pede upgrade da versão do projeto

Clique em **Continue** para aceitar. Faça backup da pasta `ProjectSettings/` antes se quiser preservar a configuração original.

---

## Builds Pré-compilados (sem Unity)

Se preferir não instalar o Unity, use os builds oficiais prontos:

| Plataforma | Link |
|------------|------|
| Windows | [term1-simulator-windows.zip](https://s3-us-west-1.amazonaws.com/udacity-selfdrivingcar/Term1-Sim/term1-simulator-windows.zip) |
| Mac | [term1-simulator-mac.zip](https://s3-us-west-1.amazonaws.com/udacity-selfdrivingcar/Term1-Sim/term1-simulator-mac.zip) |
| Linux | [term1-simulator-linux.zip](https://s3-us-west-1.amazonaws.com/udacity-selfdrivingcar/Term1-Sim/term1-simulator-linux.zip) |

Baixe, extraia e execute o arquivo executável correspondente ao seu sistema.
