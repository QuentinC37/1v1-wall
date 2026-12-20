# Direction artistique de 1V1 WALL : « Béton pop »

![Arène Chantier](apercus/arene.png)

## L'idée

Un duel de soldats-jouets sur un chantier coloré. Le rendu est **cartoon, arrondi et très saturé**, lisible d'un coup d'œil sur un petit écran en portrait. L'esprit est celui des grands jeux cartoon grand public (formes généreuses, couleurs franches, persos expressifs), **sans rien reprendre de Fortnite ni de Snipers Duel** : pas de personnages, de logos, d'armes, de décors ou de palette copiés. Tout ce qui est dans le jeu est dessiné pour 1V1 WALL.

Ce qui rend le style reconnaissable :

- **L'orange signature** (`#ff8a1f`) : il est présent sur chaque arme, chaque gadget, la boucle de ceinture des soldats, les cônes et les barrières. C'est la « marque » visuelle du jeu.
- **Des formes de jouet** : bords chanfreinés, volumes gonflés, grosses mains, grosses bottes, tête un peu grande.
- **Deux à quatre couleurs par objet**, jamais de texture réaliste.
- **Les rayures de chantier** jaune et noir sur les poteaux des murs : on comprend tout de suite où est le mur.

## Les soldats

![Soldats](apercus/soldats.png)

- Proportions cartoon : environ 5 têtes de haut, casque rond, lunettes relevées sur le casque (elles brillent sur la tenue Néon), vrai visage avec yeux, sourcils et bouche. Le bot a les sourcils froncés.
- Gilet, poches, ceinture, épaulettes, sac à dos avec tapis roulé et petite antenne (on le voit de dos pendant toute la partie).
- **Contrainte de jeu** : la tête et le corps gardent exactement la taille des zones touchables des règles (`Geo.Silhouette` : tête de 16 cm de rayon, corps de 36 cm de large). Ce qu'on voit par un trou est donc exactement ce qu'on peut toucher. Ne pas grossir la tête ou le buste sans changer les règles.
- Les couleurs viennent des tenues du vestiaire (`GameData.Suits`), donc toutes les tenues existantes marchent sans rien changer.

## Les armes et les objets

![Armes et objets](apercus/armes-objets.png)

Chaque arme a une silhouette et une couleur à elle (utilisée tant que le joueur n'a pas équipé de skin d'arme) :

| Arme | Forme | Couleur |
|---|---|---|
| Faucon | fusil long avec lunette et frein de bouche | bleu canard `#25a7c9` |
| Grêle | fusil à pompe à deux canons | rouge `#e2493f` |
| Bélier | tube lance-roquettes sur l'épaule, ogive rouge | vert `#6fa23b` |
| Pistolet | compact | violet `#8b5cf6` |
| Arbalète | arbalète à carreau sonar lumineux | or `#e6a925` |

Le soldat tient l'arme qu'il utilise : la mienne change quand je choisis une arme, celle du bot quand il tire.

Objets à ramasser : liasse de billets, caisse de munitions, capsule de demi-vie rose et blanche, trousse de soin, baril explosif rouge à bande jaune.

## Les arènes

- **Chantier** (coucher de soleil) : grue à tour jaune, immeubles en construction avec filet orange, buses en béton, palettes de sacs, cônes, barrières de chantier.
- **Docks** (nuit) : conteneurs nervurés de couleurs vives empilés, portique de levage.
- **Néon** (nuit en ville) : tours violettes, fenêtres et enseignes lumineuses rose, cyan et jaune.
- **Glacier** : montagnes taillées à facettes avec neige au sommet, sapins, blocs de glace.

Les murs gardent leurs textures trouées (`WallPainter`) et reçoivent des poteaux, un chaperon et un socle de la couleur de leur matière.

## Les sons

Style « cartoon punchy » : attaques sèches, basses rondes, petite réverbération, jamais agressifs (écrêtage doux).

- Un son de tir par arme (`shot_falcon`, `shot_hail`, `shot_ram`, `shot_pistol`, `shot_bow`), un impact dans le mur, une explosion, un « thwack » quand on touche, une pièce, un soin en arpège, un ping de sonar, un tic de compte à rebours.
- Tous sont fabriqués par le code au lancement (`Sfx.cs`). Pour remplacer un son par un enregistrement, il suffit de déposer un fichier au même nom dans `Assets/Resources/Audio/` (par exemple `Assets/Resources/Audio/shot_falcon.wav`).

## Comment c'est fait

- `Assets/Scripts/View/Art/MeshKit.cs` : un petit constructeur de modèles low-poly (boîtes chanfreinées, cylindres, cônes, sphères lissées), une couleur par sous-maillage.
- `Assets/Scripts/View/Art/Models.cs` : tous les modèles du jeu (soldat, armes, objets, cadres de murs, décors). **C'est ici qu'on retouche les formes et les couleurs.**
- `Assets/Scripts/View/Art/ModelSpawn.cs` : transforme un modèle en objet Unity (les modèles répétés sont partagés).
- `AvatarView.cs` anime le soldat par le code (marche, accroupi, animations de victoire), `Arena.cs` place les murs, objets et décors.

## Licences

| Élément | Origine | Licence |
|---|---|---|
| Modèles 3D (soldats, armes, objets, murs, décors) | créés pour 1V1 WALL, générés par le code de ce dépôt | propriété du projet |
| Sons | créés pour 1V1 WALL, synthétisés par le code de ce dépôt | propriété du projet |
| Textures des murs | `WallPainter.cs`, code de ce dépôt | propriété du projet |

Aucun fichier tiers n'est utilisé pour l'instant. Si on ajoute un jour des assets libres (par exemple des sons enregistrés CC0 de Kenney), il faut noter ici pour chacun : le nom du pack, l'adresse d'où il vient, l'auteur et la licence.
