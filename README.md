# 🏋️ Gestion Salle de Sport (Console App)

Application de gestion administrative et de réservation pour une salle de sport, développée en C# avec une base de données MySQL.

Ce projet a été réalisé dans le cadre d'un projet académique par **Joseph PHAM**, **Alexandre HOUARD** et **Eliot OHAYON**.

## 🚀 Fonctionnalités

L'application est divisée en deux parties principales :

* **Espace Membre :**
    * Inscription et connexion sécurisée.
    * Consultation du planning des cours.
    * Réservation de séances (avec vérification des places disponibles).
* **Espace Administrateur :**
    * Gestion des membres (validation des inscriptions).
    * Gestion des coachs et du planning.
    * Création de cours avec gestion des horaires.
    * Statistiques et Dashboard.

## 🛠️ Prérequis techniques

* **Framework :** .NET 10.0 (Core)
* **Base de données :** MySQL (MySQL Server)
* **IDE  :** Visual Studio 2026 / VS Code

## ⚙️ Installation et Démarrage (IMPORTANT)

Pour que l'application fonctionne correctement, il est impératif de respecter l'ordre d'installation de la base de données.

### 1. Base de Données
Assurez-vous que votre serveur MySQL est lancé. Exécutez les scripts SQL présents dans le dossier `/SQL` **strictement dans cet ordre** :

1.  `01_creation_bdd.sql` : Crée la base de données `SalleDeSport` et les tables.
2.  `02_insert_donnees.sql` (ou `00_reset...`) : Insère les données initiales (Comptes Admins, Coachs, Cours de test).

> **Note :** Le compte administrateur par défaut est **login:** `ahouard` / **mdp:** `pass` ou **login:** `jpham` / **mdp:** `pass`.

### 2. Configuration
Vérifiez le fichier `Database.cs` ou `App.config` pour vous assurer que les identifiants de connexion MySQL correspondent aux vôtres.

### 3. Lancement
Ouvrez le projet avec Visual Studio et lancez l'application (F5).

## ⚠️ Notes importantes

* Le projet est configuré pour copier automatiquement les scripts SQL nécessaires dans le dossier de sortie lors de la compilation.
---
© 2025 - Projet Salle de Sport