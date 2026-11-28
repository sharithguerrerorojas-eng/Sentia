# 🌳 SENTIA - Serious Game

## Descripción

**SENTIA** es un Serious Game 2D desarrollado en Unity 6 que narra la historia de **Nova**, una pequeña criatura que explora un mundo onírico donde las emociones toman forma física. A través de la exploración, diálogos con "sombras" emocionales y minijuegos simbólicos, el jugador aprende a identificar y regular tres emociones: **nostalgia, frustración y rechazo**.

**Eslogan:** *"No tienes que vencer lo que sientes. Primero tienes que entenderlo."*

## 🎯 Objetivos del Serious Game

- Enseñar al jugador sobre alfabetización y regulación emocional.
- Representar simbólicamente cómo las emociones no procesadas "atrapan" a las personas.
- Fomentar la reflexión sobre cómo comprender las emociones nos libera y nos hace más fuertes.
- Demostrar que el progreso emocional no es lineal (sistema de insignias persistente).

## 🎮 Controles

| Tecla | Acción |
|-------|--------|
| **WASD / Flechas** | Mover a Nova |
| **Espacio** | Saltar |
| **E** | Interactuar con objetos, puertas y personajes |
| **Esc** | Abrir menú de pausa |

## 📂 Estructura del Proyecto
TallerUnity2D/
├── Assets/
│ ├── Animations/
│ ├── Audio/
│ │ ├── Musica/
│ │ └── SFX/
│ ├── Materials/
│ ├── Prefabs/
│ ├── Resources/
│ ├── Scenes/
│ │ ├── Capitulo 1/
│ │ ├── Capitulo 2/
│ │ └── Capitulo 3/
│ ├── Scripts/
│ │ ├── Capitulo 1/
│ │ ├── Capitulo 2/
│ │ ├── Capitulo 3/
│ │ ├── Menu/
│ │ └── Musica/
│ ├── Settings/
│ ├── Sprites/
│ │ └── sentia/
│ └── TextMesh Pro/
├── Packages/
├── ProjectSettings/
└── UserSettings/


## 🧩 Scripts Principales

| Script | Función |
|--------|---------|
| **`Jugador.cs`** | Controla el movimiento, salto y físicas de Nova. |
| **`CamaraController.cs`** | Cámara 2D con zona muerta, suavizado Lerp y límites de escenario. |
| **`MostrarInsignia.cs`** | Panel de insignia al terminar capítulo + decisión de escena destino. |
| **`LibroInsignias.cs`** | Sistema singleton persistente de desbloqueo y guardado de insignias. |
| **`UI_LibroInsignias.cs`** | Libro de Insignias en el menú principal (muestra desbloqueadas vs "???"). |
| **`MenuPausa.cs`** | Menú de pausa persistente entre todas las escenas (DontDestroyOnLoad). |
| **`ControladorEscena.cs`** | Flash blanco y cambio de fondo oscuro→brillante al salir de la choza. |
| **`AudioManager.cs`** | Cambio de música por escena. |
| **`ControladorSFX.cs`** | Efectos de sonido (ruptura de jaula, transiciones). |

## 🛠️ Tecnologías Utilizadas

- **Motor:** Unity 6.6 (6000.6.3f1)
- **Lenguaje:** C# (MonoBehaviour)
- **UI:** TextMeshPro (TMP)
- **Físicas:** Rigidbody2D, Collider2D, Tilemap
- **IA Generativa:** Manus AI (imágenes), ChatGPT y Qwen (programación)
- **Control de versiones:** GitHub
- **Gestión de tareas:** Trello

## 📋 Requisitos del Sistema

- **OS:** Windows 10/11 (64-bit)
- **RAM:** 4 GB mínimo
- **Almacenamiento:** 500 MB
- **Gráficos:** Compatible con Unity 6 (DirectX 12)

## 👥 Equipo de Desarrollo

| Integrante | Rol |
|------------|-----|
| **Keisi Sharith Guerrero Rojas** | Programación, lógica de sistemas y minijuegos |
| **Lina María Beltrán Suárez** | Narrativa, diseño de interfaz (UI), arte y generación de assets |

**Institución:** Unidades Tecnológicas de Santander (UTS)  
**Asignatura:** Desarrollo de Contenidos Digitales y Multimediales  
**Docente:** Ing. Luz Karime Castellanos Joya  
**Semestre:** 5 de 2026  
**Grupo:** B192 

## 📄 Documentos Adicionales

- **Informe Final:** [Enlace al PDF en la carpeta 01_Informe]
- **Video Demostrativo (1-2 min):** [Enlace al video]
- **Video Tráiler (1 min):** [Enlace al video]
- **Presentación Final:** [Enlace a Genially/PowerPoint]

## 📜 Licencia

Proyecto académico desarrollado para el **Previo 3** del curso de Desarrollo de Contenidos Digitales y Multimediales de las UTS. Todos los assets visuales fueron generados con Manus AI. Música y SFX de fuentes gratuitas con licencia Creative Commons.

---

**© 2026 SENTIA Team · UTS**
