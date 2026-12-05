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

### Walid Zlaiji — IA du gardien et du scientifique

- Patrouilles sur NavMesh
- Lampe torche 3D, détection et poursuite

### Aya Janaâ — Level Design & environnements

- Refuge, laboratoire, chambre du scientifique et mobilier/décors
- Portes interactives, restrictions de portes et éclairage
- Cinématique du dilemme de sortie

### Ranya Houmaid — Interfaces & direction UI

- Design visuel du menu principal
- Création initiale du menu pause et du fondu d'introduction

### Moaze Mobarak — Gameplay joueur, audio & finition

- Contrôleur du chien
- Journal des dialogues et informations
- Variantes visuelles de chiens prisonniers et props 3D
- Sound design et système d'ambiance aléatoire
- Splash Screen, écran d'avertissement et écran de crédits
- Ajout de la musique du menu principal

### Travaux collaboratifs

- **Aya & Moaze** — Assemblage de la scène principale, mécanique et déverrouillage des cages par clé, HUD, caméra 3e personne.
- **Ranya & Moaze** — Finalisation du menu principal (liaison au jeu), du menu Pause (ajout des contrôles in-game et gestion du curseur) et de la cinématique d'introduction.
- **Walid & Moaze** — Boucle de capture et écran Game Over, intégration du garde et du NavMesh dans la scène principale.
- **Aya & Ranya** — Adaptation responsive du menu principal.
- **Aya & Walid** — Intégration initiale du NavMesh dans la scène prototype.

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
