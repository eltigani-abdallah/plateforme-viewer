# Plateforme Viewer

![Unity](https://img.shields.io/badge/Unity-black?logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)

> Documenter le séjour de **La Plateforme_** aux Docks de Sud d'une façon futuriste : se balader dans les locaux en 3D, comme si le temps s'était figé.

## Sommaire

- [À propos](#à-propos)
- [Fonctionnalités](#fonctionnalités)
- [Stack technique](#stack-technique)
- [Architecture](#architecture)
- [Installation](#installation)
- [Démo](#démo)
- [Difficultés rencontrées](#difficultés-rencontrées)
- [L'équipe](#léquipe)
- [Contact](#contact)

## À propos

Le séjour de l'école La Plateforme_ aux Docks de Sud a été une période marquante dans l'histoire de l'école. **Plateforme Viewer** propose de la documenter autrement : plutôt qu'un album photo, le projet permet de **se promener dans les espaces en 3D**, comme si l'instant était figé dans le temps.

## Fonctionnalités

Plateforme Viewer permet de :

- 🏢 **Traverser les espaces des Docks de Sud en 3D**
- 📅 **Observer la vie étudiante** à travers les agendas des salles, en consultant tous les événements et cours planifiés dans la journée

## Stack technique

| Technologie | Utilisation |
| ----------- | ----------- |
| **Unity** | Moteur 3D et application principale |
| **API** | Source des données (agendas des salles) |
| `UnityWebRequest` | Récupération des données via l'API |
| `JsonUtility` | Désérialisation des réponses JSON |
| Objets `[Serializable]` + `ScriptableObject` | Structuration des données dans Unity |

Le moteur Unity dispose de ses propres outils pour exploiter des données issues d'API, notamment `UnityWebRequest` et `JsonUtility`.

## Architecture

### Flux de données

```mermaid
flowchart LR
    A[API] -->|UnityWebRequest| B[Réponse JSON]
    B -->|JsonUtility| C[Objets Serializable]
    C --> D[ScriptableObjects]
    D --> E[Scène 3D<br/>agendas des salles]
```

1. Les données sont **récupérées** avec `UnityWebRequest`.
2. Elles sont ensuite **structurées** dans des objets sérialisables et des `ScriptableObject` Unity.

### Modularité

Le projet est **modulaire** : chaque partie peut être remplacée avec un minimum de modifications, ce qui permet de réutiliser Plateforme Viewer pour un **autre bâtiment** ou un **autre jeu de données**.

## Installation

> ⚠️ Section à adapter : la présentation ne détaille pas ces étapes.

```bash
# 1. Cloner le dépôt
git clone <URL_DU_DEPOT>
cd <NOM_DU_DEPOT>
```

1. Ouvrir le projet avec **Unity Hub** (version d'Unity : _à préciser_).
2. Configurer l'URL de l'API des données (_à préciser_).
3. Ouvrir la scène principale et lancer le mode **Play**.

## Démo

<!-- Ajouter ici un GIF, une capture d'écran ou un lien vers une vidéo -->

_Démo à venir._

## Difficultés rencontrées

- **Échelles incohérentes** : _détails et solution retenue à compléter_.

## L'équipe

| Membre | Rôle |
| ------ | ---- |
| **Aminata-Constance SANÉ** | Données + intégration |
| **Eltigani ABDALLAH** | 3D + intégration |
| **Laurent CASSAR** | _À compléter_ |

Le suivi du projet est assuré via **GitHub Projects**.

## Contact

Projet réalisé à **La Plateforme_**

- 📧 contact@laplateforme.io
- 📍 8 rue d'Hozier, 13002 Marseille
- 📞 04 84 89 43 69