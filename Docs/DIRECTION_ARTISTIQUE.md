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

- **Proportions héroïques** (demandées par Quentin à partir de références) : environ 7 têtes de haut, petite tête, épaules larges, taille fine, bras musclés, jambes longues, gros gants et grosses bottes. Le soldat a des genoux et des coudes : il tient son arme à deux mains et s'accroupit un genou à terre.
- Tenue propre au jeu : casque rond avec lunettes relevées (elles brillent sur la tenue Néon), gilet tactique sans manches, brassard orange, poches cargo, petit sac radio dans le dos. Vrai visage avec yeux, sourcils et demi-sourire.
- **Contrainte de jeu** : les zones touchables des règles (`Geo.Silhouette`) suivent le modèle : tête de 12,5 cm de rayon (centre à 1,50 m debout, 1,025 m accroupi), buste de 44 cm de large debout et 48 cm accroupi. Ce qu'on voit par un trou est donc ce qu'on peut toucher. Si on change le corps (`Art/Models.cs`, `Art/SoldierRig.cs`), il faut changer ces chiffres en même temps.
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
- `Assets/Scripts/View/Art/SoldierRig.cs` : la pose du soldat, os par os (debout, marche, accroupi).
- `AvatarView.cs` applique cette pose et les animations de victoire, `Arena.cs` place les murs, objets et décors.

## Licences

| Élément | Origine | Licence |
|---|---|---|
| Modèles 3D (soldats, armes, objets, murs, décors) | créés pour 1V1 WALL, générés par le code de ce dépôt | propriété du projet |
| Sons | créés pour 1V1 WALL, synthétisés par le code de ce dépôt | propriété du projet |
| Textures des murs | `WallPainter.cs`, code de ce dépôt | propriété du projet |

Aucun fichier tiers n'est utilisé pour l'instant. Si on ajoute un jour des assets libres (par exemple des sons enregistrés CC0 de Kenney), il faut noter ici pour chacun : le nom du pack, l'adresse d'où il vient, l'auteur et la licence.
