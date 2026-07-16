# Counter Strike Mobile - Estructura inicial

Carpetas recomendadas:
- Assets/
  - Art/
    - Characters/
    - Weapons/
    - Environment/Dust2/
    - UI/
  - Scenes/
    - MainMenu.unity
    - Lobby.unity
    - Dust2.unity
  - Prefabs/
    - Player.prefab (contiene CharacterController, PhotonView, PlayerSetup, TouchFPSController, WeaponManager, PlayerStats)
    - Weapons/ (prefabs de armas)
    - Bomb.prefab (PhotonView + Bomb script)
  - Scripts/
    - Network/
      - PhotonNetworkManager.cs
    - Lobby/
      - GameLobbyManager.cs
    - Player/
      - PlayerSetup.cs
      - TouchFPSController.cs
      - PlayerStats.cs
    - Input/
      - VirtualJoystick.cs
    - Weapons/
      - Weapon.cs
      - WeaponManager.cs
    - Economy/
      - BuySystem.cs
    - Game/
      - RoundManager.cs
      - Bomb.cs
      - SpawnManager.cs
    - UI/
      - HUDController.cs

Escenas iniciales (setup mínimo):
- MainMenu.unity:
  - Canvas con botones: Play (conecta y va a Lobby), Settings, Quit.
  - NetworkManager (GameObject) con PhotonNetworkManager.
- Lobby.unity:
  - Canvas: Input room, create/join, select team buttons, ready button.
  - NetworkManager (persistente).
  - GameLobbyManager component.
- Dust2.unity:
  - Terreno modular de Dust2 (walls, boxes, ramps). Importar modelos modulares.
  - Place spawn points: empty GameObjects agrupados en SpawnManager.teamTSpawns / teamCTSpawns.
  - Place buy zones: triggers with tag "BuyZone".
  - Place BombSites: triggers with tag "BombSite".
  - NavMesh baked for bots.
  - Add RoundManager, SpawnManager and PhotonNetworkManager.

Photon / Multijugador:
- Instalar Photon PUN 2.
- Configurar PhotonServerSettings con AppId y región.
- Crear Player prefab con PhotonView (observed components: PhotonTransformView y optionally PhotonAnimatorView).
- PhotonNetwork.AutomaticallySyncScene = true (ya en PhotonNetworkManager).

Optimización y visual:
- Usar baked lighting (lightmaps) para static geometry.
- LODGroup en personajes y props.
- Occlusion culling en Build Settings -> Occlusion Culling.
- PostProcessing Stack (URP/HDRP según pipeline) con leves ajustes: vignette subtle, low bloom, filmic tonemapping frío.
- Texturas: 1024x1024 para personajes, 2048/1024 para props según distancia.

Notas de integración / consejos rápidos
- Animaciones: configurar AnimatorController para 1P y 3P. Para red usar PhotonAnimatorView (sincronizar parámetros clave: isRunning, isCrouched, weaponState).
- Prefab Player debe tener: PhotonView (observed: PhotonTransformView), CharacterController, AudioSource(s), PlayerSetup, WeaponManager, PlayerStats.
- Para daños y muerte robusto, usar server-authoritative checks o validar en MasterClient si quieres prevenir cheat; el ejemplo usa RPCs simples (adecuado para prototipo).
- Compra: bloquear compra al inicio de cada ronda (round manager comunica fase "buy").
- Bomb: el prefab Bomb debe tener PhotonView y el script Bomb. Instanciar con PhotonNetwork.InstantiateSceneObject en plantado para que exista en escena y sea propiedad del MasterClient (o administrar ownership).

Recomendaciones visuales de arranque
- Pipeline: URP para móviles, con baked GI y una render pipeline asset que permita control de QualitySettings (shadows: off/soft/hard).
- PostProcessing: bajar intensidad de bloom y una curva de color fría (LUT o color grading).
- QA: probar en dispositivos reales y con Profiler (Xcode/Android) y Unity Profiler remoto.
