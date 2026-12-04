# Riskous - WARM games

Un projet de jeu en 3D, réalisé dans le cadre du cours **BINV3090 - Unity**

## Synopsis

Ce lieu devait être un refuge, pourtant tout vous crie de fuir. Explorez les couloirs sombres et lugubres et échappez à la vigilance des gardes. Echappez-vous avant qu'il ne soit trop tard, pour vous comme pour les autres.

## Contrôles

_(Consultables à tout moment en jeu via le menu Pause avec `Échap` ou `P`.)_

| Touche                | Action                        |
| :-------------------- | :---------------------------- |
| `Z Q S D` / `W A S D` | Se déplacer                   |
| `Shift`               | Courir                        |
| `Souris`              | Orienter la caméra            |
| `E`                   | Interagir                     |
| `Espace`              | Forcer un cadenas             |
| `F`                   | Aboyer                        |
| `J`                   | Journal                       |
| `Tab`                 | Afficher le rappel d'objectif |
| `Échap` / `P`         | Menu Pause                    |

## L'équipe WARM games

- **Walid Zlaiji** — IA du gardien et du scientifique : patrouilles sur NavMesh, détection à la lampe torche et poursuite.

- **Aya Janaâ** — Level Design & environnements : Refuge (`shelter_scene`), laboratoire, chambre du scientifique, mobilier/décors, portes interactives (`InteractiveDoor`) et cages.
- **Ranya Houmaid** — Interfaces & introduction : menu principal, menu pause initial et cinématique de fondu d'intro.
- **Moaze Mobarak** — Gameplay joueur, HUD & intégration finale : contrôleur du chien, mécanique de cages et de libération, HUD & Journal, Game Over, affichage des contrôles in-game dans le Menu Pause, variantes visuelles de chiens prisonniers, props 3D, sound design et système d'ambiance aléatoire, Splash Screen animé WARM games + avertissement, écran de crédits et assemblage de la scène de la version finale du jeu.

## Voix-off

- **Ali Mokdad**
- **Soumaya Yousrani**
- **Zahra Hajji**
- **Narjis Ben Messoud Akasri**

## Structure des scènes (Build Settings)

1. `Assets/#Project/Scenes/splash_scene.unity` — Splash screen animé WARM games + écran d'avertissement
2. `Assets/#Project/Scenes/menu_scene.unity` — Menu principal
3. `Assets/#Project/Scenes/main_game.unity` — Scène principale jouable
4. `Assets/#Project/Scenes/credits_scene.unity` — Générique de fin

## Technologies & Assets tiers

- **Moteur** : Unity 6 (URP) & UI Toolkit
- **Assets 3D** : RSG Dogs Pack, Lockable Cages, Building Interiors
- **Designs** : Gemini Neon
- **Audio** : Freesound, Pixabay, _Dark Piano - Sociopath_, _Who Let The Dogs Out_ (Baha Men)
- **Polices** : HorrorFont, Courier Prime
