# Gestion d'une salle de sport

![C#](https://img.shields.io/badge/C%23-.NET%2010-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-4479A1?style=flat-square&logo=mysql&logoColor=white)
![Licence MIT](https://img.shields.io/badge/licence-MIT-lightgrey?style=flat-square)

Application console en C# pour gérer les membres, les coachs, les cours et les réservations d'une salle de sport, avec une base MySQL.

Projet du module Conception de bases de données, 2e année à l'ESILV (décembre 2025).

## Ce qu'on peut faire

| Profil | Actions |
|---|---|
| Visiteur | S'inscrire, voir le planning et les statistiques |
| Membre validé | Réserver un cours s'il reste de la place, annuler une réservation |
| Administrateur secondaire | Traiter les demandes d'inscription |
| Administrateur principal | Traiter les inscriptions, ajouter ou supprimer un cours, ajouter un coach |

Le menu Statistiques rassemble sept requêtes SQL, dont la participation par cours, les coachs les plus suivis et les cours sans réservation.

## Base de données

```mermaid
erDiagram
    COACH ||--o{ COURS : anime
    MEMBRE ||--o{ RESERVATION : effectue
    COURS ||--o{ RESERVATION : concerne
    MEMBRE {
        int id_membre PK
        string email UK
        string statut_inscription
    }
    COURS {
        int id_cours PK
        string horaire
        int capacite_max
        int id_coach FK
    }
    RESERVATION {
        int id_reservation PK
        date date_reservation
        int id_membre FK
        int id_cours FK
    }
    COACH {
        int id_coach PK
        string specialite
    }
```

Une table `Administrateur` séparée contient les comptes de gestion et leur rôle.

## Lancer le projet

Il faut le SDK .NET 10 et un serveur MySQL en local.

1. Exécute dans l'ordre les scripts du dossier `SQL` : `01_creation_bdd.sql`, `02_creation_tables.sql`, `03_creation_utilisateurs.sql` et `04_peuplement.sql`.
2. Lance l'application :

```bash
git clone https://github.com/ELuzmog/ESILV-A2-CBD-Systeme-de-gestion-pour-une-salle-de-sport.git
cd ESILV-A2-CBD-Systeme-de-gestion-pour-une-salle-de-sport
dotnet run
```

Les données de test contiennent deux administrateurs principaux, `jpham` et `ahouard`, avec le mot de passe `pass`. Pour repartir de zéro, relance `00_reset_donnees.sql`. Le fichier `05_recap_requetes.sql` regroupe les requêtes du projet.

Les mots de passe sont stockés en clair et les identifiants MySQL sont écrits dans `Database.cs`. Cette simplification convient à un projet de cours lancé en local, à ne pas reprendre en production.

## Auteurs

Joseph Pham, Alexandre Houard et Eliot Ohayon. Le diagramme UML et le document explicatif sont à la racine du dépôt. Code sous licence [MIT](LICENSE.txt).
