# Plateforme Viewer

![Unity](https://img.shields.io/badge/Unity-black?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)

> Documenter le séjour de **La Plateforme_** aux Docks de Sud d'une façon futuriste : se balader dans les locaux en 3D, comme si le temps s'était figé.

## Sommaire :

- [À propos](#à-propos)
- [Fonctionnalités](#fonctionnalités)
- [Stack technique](#stack-technique)
- [Architecture](#architecture)
- [Installation](#installation)
- [Démo](#démo)
- [Difficultés rencontrées](#difficultés-rencontrées)
- [L'équipe](#léquipe)

## Courte description de notre projet :

Le séjour de l'école La Plateforme_ aux Docks de Sud a été une période marquante dans l'histoire de l'école. **Plateforme Viewer** propose de la documenter autrement : plutôt qu'un album photo, le projet permet de **se promener dans les espaces en 3D**, comme si l'instant était figé dans le temps.

## Fonctionnalités :

Plateforme Viewer permet de :

- 🏢 **Traverser les espaces des Docks de Sud en 3D**
- 📅 **Observer la vie étudiante** à travers les agendas des salles, en consultant tous les événements et cours planifiés dans la journée

## Stack technique :

| Technologie | Utilisation |
| ----------- | ----------- |
| **Unity** | Moteur 3D et application principale |
| **API** | Source des données (agendas des salles) |
| `UnityWebRequest` | Récupération des données via l'API |
| `JsonUtility` | Désérialisation des réponses JSON |
| Objets `[Serializable]` + `ScriptableObject` | Structuration des données dans Unity |

Le moteur Unity dispose de ses propres outils pour exploiter des données issues d'API, notamment `UnityWebRequest` et `JsonUtility`.

## Architecture :

### Flux de données :

```mermaid
flowchart LR
    A[API] -->|UnityWebRequest| B[Réponse JSON]
    B -->|JsonUtility| C[Objets Serializable]
    C --> D[ScriptableObjects]
    D --> E[Scène 3D<br/>agendas des salles]
```

1. Les données sont **récupérées** avec `UnityWebRequest`.
2. Elles sont ensuite **structurées** dans des objets sérialisables et des `ScriptableObject` Unity.

### Modularité :

Le projet est **modulaire** : chaque partie peut être remplacée avec un minimum de modifications, ce qui permet de réutiliser Plateforme Viewer pour un **autre bâtiment** ou un **autre jeu de données**.

## Installation :

1. Cloner le dépôt
git clone https://github.com/eltigani-abdallah/plateforme-viewer.git
2. Ouvrir le projet avec **Unity Hub** (version d'Unity Editor : 6000.3).
3. Configurer l'URL de l'API des données.
4. Ouvrir la scène principale et lancer le mode **Play**.

## Difficultés rencontrées :


- **Échelles incohérentes** : Utilisation d'une modele à taille humain pour mesurer les echelles correctes.

## Composition de notre groupe :

| Membre | Rôle |
| ------ | ---- |
| **Aminata-Constance SANÉ** | Données + intégration |
| **Eltigani ABDALLAH** | 3D + intégration |
| **Laurent CASSAR** | Readme |

Le suivi du projet est assuré via **GitHub Projects**.
<<<<<<< HEAD

## Contact :

Projet réalisé à **La Plateforme**

- 📧 contact@laplateforme.io
- 📍 155 Rue Peyssonnel, 13002 Marseille
- 📞 04 84 89 43 69
=======
>>>>>>> 3470e8366791a3de508ac0a479b3cdd0cbec5103
