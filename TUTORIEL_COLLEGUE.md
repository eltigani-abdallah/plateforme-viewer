# Tutoriel — ouvrir et tester Plateforme Viewer

## Objectif

J'ai préparé un projet Unity qui permet de sélectionner une salle dans la maquette et d'afficher ses informations. Unity essaie d'abord de les récupérer auprès de l'API. Si l'API ne répond pas, le programme utilise un JSON fictif de secours.

## 1. Récupérer et ouvrir le projet

1. Je récupère la dernière version de la branche `feature/api-data` sur GitHub, ou le dossier du projet qui m'a été transmis.
2. Dans Unity Hub, j'ouvre le dossier **`PlateformeViewer`**. C'est le dossier qui contient `Assets`, `Packages` et `ProjectSettings`.
3. J'attends que Unity termine l'importation et la compilation des scripts.
4. J'ouvre la scène **`Assets/Scenes/MainScene.unity`**.

Avant de partager le projet sur GitHub, je vérifie que les derniers changements sont bien dans la branche : `RoomApiProvider.cs`, la modification de `RoomController.cs`, le fichier `.meta` de RoomApiProvider et la scène enregistrée avec le composant `Room Api Provider`. Sinon, mon collègue doit recevoir une copie à jour du dossier `PlateformeViewer`.

Si Unity affiche des erreurs rouges dans la Console, je les corrige avant de tester. Une erreur de compilation peut empêcher les scripts ou les menus de fonctionner.

## 2. Où se trouvent les fichiers ?

Dans la fenêtre **Project** de Unity, les dossiers se trouvent sous `Assets`. Dans le Finder, leur chemin commence par `PlateformeViewer/Assets`.

| Dossier | Fichiers | Rôle |
| --- | --- | --- |
| `Assets/Assets/Scripts/Modularity/` | `RoomData.cs` | Modèle des informations fixes d'une salle : code, nom, type, capacité, position et dimensions. |
| `Assets/Assets/Scripts/Modularity/` | `RoomController.cs` | Détecte le clic sur une salle, demande ses informations à l'API et utilise le JSON si l'API échoue. |
| `Assets/Assets/Scripts/Modularity/` | `RoomApiProvider.cs` | Envoie la requête HTTP à l'API et adapte sa réponse au format utilisé dans Unity. |
| `Assets/Assets/Scripts/Modularity/` | `RoomLiveData.cs` | Structure C# des informations dynamiques : occupation, événement actuel et prochain événement. |
| `Assets/Assets/Scripts/Modularity/` | `RoomLiveDataProvider.cs` | Charge le JSON fictif de secours et retrouve une salle par son code. |
| `Assets/Assets/Scripts/UI/` | `RoomInfoUI.cs` | Affiche les informations de la salle sélectionnée dans le panneau. |
| `Assets/Editor/` | `RoomDataJsonImporter.cs` | Ajoute le menu Unity qui transforme `rooms.json` en fiches `RoomData`. |
| `Assets/Editor/` | `RoomDataSceneLinker.cs` | Ajoute les composants nécessaires et associe les fiches aux objets de la scène par leur code. |
| `Assets/Data/` | `rooms.json` | Données fixes des salles utilisées pour créer les fiches `RoomData`. |
| `Assets/Data/` | `room-live-data.json` | Données fictives d'occupation et d'événements utilisées comme secours si l'API échoue. |
| `Assets/ScriptableObjects/ImportedRooms/` | cinq fichiers `.asset` | Fiches Unity créées à partir de `rooms.json`. |
| `Assets/Scenes/` | `MainScene.unity` | Scène contenant la maquette, les salles et l'interface. |

Le dossier s'appelle bien `Assets/Assets/Scripts` dans ce projet : le premier `Assets` est le dossier Unity, le second est un sous-dossier créé dans le projet.

## 3. Vérifier la scène Unity

Dans la **Hierarchy**, j'ouvre `MainScene` et je vérifie les éléments suivants :

- `Canvas` contient `Panel`, puis `RoomInfoText`.
- Sur `Canvas`, `Room Info UI` référence `Panel` et `RoomInfoText`.
- Sur `Canvas`, `Room Live Data Provider` référence `room-live-data.json`.
- Sur `Canvas`, `Room Api Provider` utilise l'adresse `http://localhost:8080/api/v1`.
- Chaque objet de salle a un `Room Controller` avec la bonne fiche `RoomData`.
- Le nom de chaque objet de salle correspond au `roomCode` de sa fiche, par exemple `CONTENEUR_BLEU`.

Si des fiches ou associations manquent, je peux utiliser les menus Unity :

1. **Plateforme > Importer les salles depuis JSON** pour créer ou mettre à jour les fiches depuis `rooms.json`.
2. **Plateforme > Associer les salles de la scène aux fiches RoomData** pour relier ces fiches aux objets.
3. J'enregistre la scène avec **⌘ Cmd + S** sur Mac ou **Ctrl + S** sur Windows.

Je relance l'import seulement si `rooms.json` a changé ou si les fiches sont absentes. Le fichier `room-live-data.json` est le secours dynamique ; il ne crée pas les fiches `RoomData`.

## 4. Démarrer l'API

L'API doit tourner sur le même ordinateur que Unity pour que l'adresse `localhost` fonctionne.

1. Je démarre Docker Desktop et j'attends qu'il soit prêt.
2. Je récupère et décompresse le dépôt [`campus-room-status-API`](https://github.com/sergey-chukhno/campus-room-status-API/).
3. Dans le Terminal, je me place dans le dossier du dépôt, celui où se trouve le fichier `compose.yaml`.
4. Je lance :

   ```bash
   docker compose up --build
   ```

5. Je laisse le Terminal ouvert pendant le test.
6. Dans un navigateur, je vérifie que Swagger s'ouvre : `http://localhost:8080/docs`.
7. Dans Swagger, j'exécute `GET /api/v1/health`, puis `GET /api/v1/rooms` pour vérifier que l'API répond et voir les codes des salles qu'elle fournit.

Si l'API tourne sur un autre ordinateur, `localhost` ne désigne pas cet ordinateur. Il faut remplacer l'adresse dans `Room Api Provider` par l'adresse réseau de l'ordinateur qui héberge l'API, et autoriser la connexion réseau.

## 5. Tester dans Unity

1. Je vérifie que l'API tourne toujours et que Unity n'affiche pas d'erreur de compilation rouge.
2. J'appuie sur **Play**.
3. Dans **Game**, je clique sur un objet de salle.
4. Je regarde le panneau d'informations et la Console.

Le message **`RoomApiProvider : données reçues pour ...`** confirme que cette salle a été lue depuis l'API. Si la requête échoue, Unity essaie les données du JSON fictif.

## 6. Que faire si l'API ne fonctionne pas ?

| Ce que je constate | Ce que je vérifie ou fais |
| --- | --- |
| Message `Impossible de se connecter`, erreur réseau ou HTTP `0` | Je vérifie que Docker Desktop est démarré, que `docker compose up --build` tourne encore dans le Terminal et que l'adresse est correcte. Si Unity et l'API sont sur deux ordinateurs, je remplace `localhost` par l'adresse réseau de l'ordinateur qui héberge l'API. |
| Réponse HTTP `404` | L'API répond, mais ne connaît pas le code de la salle demandé. Dans Swagger, j'exécute `GET /api/v1/rooms` et je vérifie si le code Unity apparaît dans la liste. Le JSON fictif peut alors prendre le relais ; cela ne prouve pas que les données affichées viennent de l'API. |
| La salle s'affiche, mais ses informations sont celles du JSON fictif | Je lis le message d'avertissement de `RoomApiProvider` dans la Console. Je vérifie l'adresse de l'API et le code de la salle dans Swagger. |
| L'API répond dans Swagger, mais rien ne change dans Unity | Je vérifie que `Room Api Provider` est sur `Canvas`, que `RoomController` est sur l'objet cliqué et que sa fiche `RoomData` a le même code que l'API. Je vérifie aussi les erreurs rouges de la Console. |
| Le menu `Plateforme` n'apparaît pas | Je vérifie les erreurs rouges de compilation. Les scripts de menu doivent être dans `Assets/Editor/`. |
| Unity dit qu'aucune fiche ou aucun objet ne correspond | Je lance l'import JSON puis l'association des salles. Je vérifie que chaque `roomCode` de `rooms.json` correspond au nom de l'objet dans la scène. |

### Point à vérifier pour les salles des Docks

L'API de démonstration peut fournir des codes différents de `SALLE_DES_SUCRES`, `CONTENEUR_BLEU`, `CONTENEUR_ROUGE`, `CONTENEUR_VERT` et `CONTENEUR_JAUNE`. Si ces codes n'existent pas dans l'API, elle renverra `404` pour ces salles. Il faudra alors demander à l'équipe API d'ajouter les salles des Docks ou de confirmer les codes à utiliser.

## Résumé du test

**Clic sur une salle → RoomController → RoomApiProvider → réponse de l'API → RoomInfoUI.**

Si l'appel API échoue, `RoomLiveDataProvider` fournit les valeurs fictives de `room-live-data.json` pour permettre de continuer à tester l'interface.
