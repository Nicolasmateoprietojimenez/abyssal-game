# Abyssal
### Multiplayer Underwater Pirate Survival Game

---

## Concepto

**Abyssal** es un juego multijugador cooperativo de supervivencia y exploración submarina. Los jugadores son piratas de las profundidades que responden señales de auxilio de submarinos y naves hundidas para saquear sus recursos antes de que sea demasiado tarde.

Cada misión es una carrera contra el tiempo: el oxígeno se agota, las criaturas acechan en la oscuridad, y algo más habita en las profundidades... algo que puede tomar tu forma.

---

## Mecánicas Principales

### Exploración y Saqueo
- Naves submarinas generadas **proceduralmente** en cada misión
- Objetos dispersos con **peso y precio aleatorio** según su tipo
- Sistema de **inventario por peso** con carrusel visual animado
- Objetos grandes que requieren **dos manos** y bloquean el inventario

### Temporizador de Misión
- Cada abordaje tiene un **límite de tiempo** por oxígeno
- Al agotarse, las escotillas se cierran e inicia el protocolo de evacuación
- Los jugadores que no escapen quedan atrapados

### Economía
- Al finalizar cada misión, los jugadores visitan una **tienda abandonada**
- Venden el botín saqueado por créditos
- Compran equipamiento útil: linternas, tanques de oxígeno, herramientas

### El Virus Cambiaformas
- Cada nave contiene un **virus alienígena**
- Inicialmente inofensivo, se vuelve más agresivo con el tiempo
- Puede **copiar la apariencia y voz** de cualquier jugador
- Los jugadores infectados mueren y son controlados por el virus como zombies
- El virus gana si logra infectar a todos los jugadores

### Progresión de Dificultad
- Cada nivel aumenta la agresividad del virus
- Criaturas ya infectadas patrullan las naves
- Naves más grandes y complejas con más áreas oscuras

---

## Stack Técnico

| Tecnología | Uso |
|---|---|
| **Unity 6 (6000.x)** | Motor principal |
| **Unity Netcode for GameObjects** | Multijugador |
| **Unity Transport** | Protocolo de red |
| **Unity Input System** | Controles |
| **Cinemachine** | Sistema de cámara |
| **ProBuilder** | Modelado de naves |
| **AI Navigation (NavMesh)** | Pathfinding de criaturas |
| **ParrelSync** | Testing multijugador en editor |
| **Meshy AI** | Generación de modelos 3D |
| **Mixamo** | Animaciones de personajes |

---

## Estructura del Proyecto

```
Assets/
└── _Project/
    ├── Scripts/
    │   ├── Player/          # Movimiento, inventario, interacción, animaciones
    │   ├── Ship/            # Generación procedural de naves
    │   ├── Items/           # Sistema de objetos y pickup
    │   ├── Virus/           # IA del virus cambiaformas
    │   ├── Network/         # NetworkManager y sincronización
    │   └── UI/              # Inventario, HUD, tienda
    ├── Prefabs/
    │   ├── Player/          # Prefab del jugador con modelo y red
    │   ├── Ship/            # Módulos de naves
    │   └── Items/           # Objetos recogibles
    ├── Animations/
    │   └── Clips/           # FBX de animaciones (Mixamo)
    ├── Scenes/              # Escenas del juego
    ├── Materials/           # Materiales y shaders
    ├── Audio/               # Efectos de sonido y música
    └── UI/                  # Sprites e iconos de interfaz
```

---

## Cómo ejecutar el proyecto

### Requisitos
- Unity 6 (6000.x LTS)
- Unity Hub
- Git

### Instalación
```bash
git clone https://github.com/tu-usuario/abyssal-raiders.git
cd abyssal-raiders
```

Abre Unity Hub → **Add project from disk** → selecciona la carpeta clonada.

### Probar multijugador en editor
1. Instala **ParrelSync** desde Package Manager
2. **ParrelSync → Clones Manager → Create new clone**
3. En la ventana original: **Play → F1** (Host)
4. En la ventana clonada: **Play → F2** (Client)

---

## Roadmap

- [x] Sistema de movimiento en primera persona
- [x] Multijugador base (Host/Client)
- [x] Sistema de inventario con carrusel
- [x] Sistema de pickup de objetos
- [x] Modelo del jugador con texturas
- [ ] Animaciones (idle, caminar, correr, sostener objeto)
- [ ] Sistema de objeto en la mano
- [ ] Generación procedural de naves
- [ ] Temporizador de misión
- [ ] Tienda abandonada
- [ ] IA del virus cambiaformas
- [ ] Sistema de infección y modo zombie
- [ ] Criaturas infectadas
- [ ] Progresión de dificultad por nivel
- [ ] Menú principal y lobbies

---

## 👥 Equipo

| Rol | Nombre |
|---|---|
| Game Designer & Developer | Tu nombre aquí |

---

## Licencia

Este proyecto es privado y no tiene licencia de distribución pública.