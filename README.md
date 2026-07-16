# Counter Strike Mobile (Unity + Photon PUN2)

Proyecto inicial para "Counter Strike Mobile" — un FPS multijugador móvil inspirado en CS 1.6 / CS:GO. Esta rama contiene la estructura inicial del proyecto y los scripts base para conectar con Photon PUN2, controlar al jugador en móvil y manejar rondas, compras y la bomba.

Contenido incluido en esta rama (init/unity-photon):
- Estructura de carpetas recomendada (Assets/Scripts/...)
- Scripts C# para: network, lobby, player, input táctil, armas, economía, rondas, bomba, HUD y spawns.
- ProjectStructure.md con instrucciones para montar escenas y prefabs en Unity.
- .gitignore optimizado para Unity.

Requisitos previos
- Unity 2022 LTS o superior (recomiendo 2022.3 LTS)
- Photon PUN 2 (descargar desde Asset Store o Package Manager)
- URP (opcional, recomendado para móvil)

Pasos rápidos para arrancar
1. Clona este repositorio y abre el proyecto en Unity.
2. Instala Photon PUN 2 en el proyecto (Window -> Asset Store / Package Manager).
3. Configura tu Photon AppId en Assets/Photon/PhotonServerSettings (o crea dicho archivo desde la ventana de Photon).
4. Importa las escenas indicadas (MainMenu, Lobby, Dust2) o créalas y añade los objetos descritos en ProjectStructure.md.
5. Crea prefabs: Player (agregar PhotonView, PlayerSetup, TouchFPSController, WeaponManager, PlayerStats, CharacterController).
6. Asigna scripts y referencias desde el editor: Joysticks, HUD, SpawnManager, RoundManager.

Notas sobre seguridad y producción
- Actualmente el prototipo usa RPCs y lógica distribuida. Para evitar trampas se recomienda una arquitectura más autoritativa (p. ej. validar impactos en MasterClient o usar un servidor dedicado).
- No incluyas tu Photon AppId en repositorios públicos; utiliza variables de entorno o coloca el AppId manualmente en PhotonServerSettings local.

Siguientes pasos sugeridos (puedo automatizarlos si lo deseas):
- Añadir prefabs de jugador/arma/bomba y escenas .unity.
- Integración de PhotonAnimatorView y ejemplos de AnimatorController.
- Paquetes visuales URP/PostProcessing y presets para móvil.

Si quieres que cree las escenas .unity y prefabs a partir de plantillas, dímelo y puedo generarlas también (necesito permisos de push al repo para crear assets binarios).
