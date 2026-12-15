# Plateforme Viewer – HUD (Unity 6)

Basé sur ta maquette `docks.blend` : 22 salles repérées
(`VERT_1..10`, `BLEU_11..15`, `ROUGE_16..22`), plus `SCENE`, `MEZZANINE_SALLE`, `SOL`, `MURS_PILIERS`, `PLAFOND`.

## Installation
1. Package Manager : installer **Input System** (+ activer "Both" ou "Input System" dans Player Settings)
   et **Newtonsoft Json** (`com.unity.nuget.newtonsoft-json`, via "Add package by name").
2. Copier le dossier `PlateformeViewer/` dans `Assets/`
   (déplacer `Hud.uxml` et `Hud.uss` ensemble, dans le même dossier).
3. Glisser `docks.blend` dans la scène.
4. Sélectionner l'objet racine du modèle puis menu **Plateforme Viewer > Configurer le bâtiment depuis la sélection** :
   - ajoute `MeshCollider` + `RoomView` à chaque salle,
   - crée `StatusStyle.asset` et `DocksConfig.asset` (liste des salles).
5. Dans la scène, créer un GameObject **Systems** avec :
   - `RoomDataService` (champ Config = `DocksConfig`)
   - `RoomSelector` (Camera, HUD UIDocument, DataService)
   - sur la Main Camera : `OrbitCamera` (Target = centre du bâtiment)
6. Créer un GameObject **HUD** : *GameObject > UI Toolkit > UI Document*
   - Panel Settings : Scale With Screen Size, 1920x1080
   - Source Asset : `Hud.uxml`
   - ajouter `HudController` (Data Service = Systems)
7. Dans `DocksConfig` : remplacer les `code` par les vrais codes de salles de l'API,
   renseigner `apis` (au moins 2 groupes), décocher `useMock` quand les API répondent.

## Fonctionnement
- API ou mock → `RoomDataService` → événements → `HudController` (UI) et `RoomView` (couleur 3D).
- Mise à jour auto (`autoRefreshSeconds`, 0 = désactivée) **et** bouton Rafraîchir.
- Erreur API → bascule sur le mock si `fallbackToMockOnError`, message rouge dans le HUD.
- Données incohérentes (null, statut inconnu, dates invalides) → `RoomData.Sanitize` : jamais de crash.

## Contrôles
Clic gauche : sélectionner une salle • Clic droit + souris : tourner • Molette : zoom • Clic milieu : déplacer.
La liste à gauche permet aussi de sélectionner une salle.

## Modularité (pour la notation)
- ScriptableObjects : `BuildingConfig`, `StatusStyle`
- `IRoomDataSource` : API / Mock / autre format
- Nouveau bâtiment = nouveau `BuildingConfig` + nouveau modèle, aucun script à modifier.

## Remarque matériaux
`RoomView` utilise un `MaterialPropertyBlock` (`_BaseColor` pour URP, `_Color` pour Built-in).
Si le style blueprint utilise un shader custom, expose une propriété couleur nommée `_BaseColor`.
