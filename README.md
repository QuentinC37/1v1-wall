# 1V1 WALL

Jeu mobile de duel au tour par tour, en 3D, sur Unity. Deux joueurs se font face, chacun derrière son mur. À chaque tour, l'un se cache, puis l'autre tire à travers le mur. Chaque tir laisse un trou, et par les trous on voit dans les deux sens.

Cette version est le portage du prototype HTML5 v4 (toutes les règles, le bot, le catalogue d'armes, d'équipement et de cosmétiques).

## Ouvrir le projet

1. Installe **Unity Hub** puis **Unity 6** (la dernière version LTS), avec les modules **Android Build Support** et, sur Mac, **iOS Build Support**.
2. Récupère ce dépôt (GitHub Desktop : *File > Clone repository*, ou le bouton *Code > Download ZIP*).
3. Dans Unity Hub : *Projects > Add > Add project from disk*, choisis le dossier `1v1-wall`. Si Hub demande une version, prends ta version de Unity 6.
4. À la première ouverture, le projet se configure tout seul (une à deux minutes) :
   - il installe l'**Universal Render Pipeline** (URP) et l'active ;
   - il règle l'app en **portrait**, nom « 1V1 WALL », identifiant `com.wall1v1.game` ;
   - il crée la scène `Assets/Scenes/Main.unity` et les matériaux.
   Si quelque chose a raté, menu **1V1 WALL > Refaire la configuration**.
5. Appuie sur **Play**. Dans l'éditeur, la vue *Game* doit être réglée en portrait (par exemple 1080×1920).

Contrôles dans l'éditeur : flèches ou Q/D pour bouger, bas/haut pour s'accroupir/se lever, clic glissé sur le mur d'en face pour viser, Espace pour PRÊT ou TIRER.

## Tester sur un téléphone Android

1. Sur le téléphone : active le *mode développeur* et le *débogage USB*, puis branche-le.
2. Dans Unity : *File > Build Profiles* (ou *Build Settings*), choisis **Android**, *Switch Platform*, puis **Build And Run**.

## Organisation du code

- `Assets/Scripts/Core/` : les règles, sans rien d'affichage.
  - `GameData.cs` : armes, munitions, murs, équipement, cosmétiques, boutique, ligues, missions. **Tous les chiffres d'équilibrage sont ici.**
  - `Duel.cs` : le déroulé d'un duel (phases « cache-toi » puis « tire »), les dégâts, les trous, les objets, le bot.
  - `Profile.cs` : la sauvegarde du joueur sur l'appareil (dollars, diamants, trophées, achats).
- `Assets/Scripts/View/` : l'affichage.
  - `Arena.cs` : l'arène 3D, les murs troués, les soldats, les effets, la caméra.
  - `GameUI.cs` : tous les écrans (accueil, équipement, boutique, vestiaire, duel, fin).
  - `Art/Models.cs` : tous les modèles 3D (soldats, armes, objets, murs, décors), construits par `Art/MeshKit.cs`.
  - `WallPainter.cs`, `AvatarView.cs`, `Sfx.cs` : textures des murs, animation des soldats, sons.
- `Assets/Scripts/Editor/ProjectSetup.cs` : la configuration automatique.

Tout est construit par le code au lancement : pas de prefab ni de scène à monter à la main.

## Direction artistique

Style « Béton pop » : cartoon, arrondi, très coloré, avec un orange signature. Tout est décrit (et illustré) dans [Docs/DIRECTION_ARTISTIQUE.md](Docs/DIRECTION_ARTISTIQUE.md), avec les licences.
