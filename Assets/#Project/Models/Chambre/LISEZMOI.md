# Chambre du scientifique : 16 objets pour Unity

## Installation
1. Glisse le dossier `Chambre` dans `Assets/#Project/Models/` (il doit donner `Models/Chambre/Lit/Lit.obj`, etc.).
2. Mets `ChambrePrefabBuilder.cs` dans `Assets/#Project/Editor/`.
3. Menu **Tools > Jeu > Chambre > Générer les prefabs de la chambre**.
4. Les prefabs apparaissent dans `Assets/#Project/Prefabs/Chambre/` (préfixe `Chambre_`).
Si la Console affiche « Modèle introuvable », le chemin du dossier est faux.

## Orientation
Origine au sol, au centre de l'objet. La face avant regarde vers +Z (flèche bleue).
Les objets muraux (rideaux, cadres, miroir, porte-robe) ont le dos contre le mur, leur hauteur est déjà dans le prefab :
déplace-les seulement en X et Z, puis tourne-les en Y pour que +Z regarde vers la pièce.

## Objets
| Prefab | Contenu | Remarque |
|---|---|---|
| Chambre_Lit | lit en fer forgé, matelas, drap, plaid, oreiller | tête côté -Z (contre le mur), 1,0 x 2,05 m |
| Chambre_TableDeNuit | tiroir entrouvert (lettre, clef), verre, flacons | plateau à 0,64 m |
| Chambre_LampeChevet | lampe + lumière chaude | à poser sur le plateau (Y = 0,64) |
| Chambre_Armoire | porte entrouverte, blouse, robe de chambre, veston | 1,36 x 0,55 x 2,1 m |
| Chambre_Rideaux | tringle + 2 rideaux, embrasses, bas déchiré | mural |
| Chambre_CadrePortrait | portrait vieilli du scientifique (tête et épaules) | mural, centre à 1,6 m |
| Chambre_CadreDiplome | diplôme dont le nom est raturé | mural, centre à 1,6 m |
| Chambre_Miroir | miroir fêlé | mural, centre à 1,5 m |
| Chambre_Tapis | tapis usé avec franges | 1,8 x 1,2 m |
| Chambre_PorteRobe | 3 crochets + robe de chambre | mural |
| Chambre_Blouse | blouse sur cintre | origine = haut du crochet |
| Chambre_Pantoufles | paire, une renversée | |
| Chambre_Reveil | réveil arrêté à 3 h | à poser sur la table de nuit |
| Chambre_Livres | pile + un livre appuyé | |
| Chambre_Valise | valise en cuir | sur l'armoire (Y = 2,09) ou au sol |
| Chambre_Corbeille | corbeille + papiers froissés | |

## Exemple de disposition
Voir `Chambre_apercu.png` : lit tête au mur, table de nuit + lampe à droite, cadres au-dessus du lit, miroir, armoire avec valise,
tapis au pied du lit, rideaux et porte-robe sur le mur de gauche.

## Pour changer le portrait ou le diplôme
Remplace `Portrait.png` ou `Diploma.png` (dossiers `CadrePortrait` et `CadreDiplome`) par une autre image du même format.
