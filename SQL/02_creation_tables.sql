-- Table MEMBRE :
-- Contient les informations d'inscription (nom, email, etc.) + statut_inscription pour gérer la validation par l'admin
CREATE TABLE Membre (
    id_membre INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(50) NOT NULL,
    prenom VARCHAR(50) NOT NULL,

    -- UNIQUE : empêche 2 membres avec le même email
    email VARCHAR(100) UNIQUE NOT NULL,

    telephone VARCHAR(20),
    adresse VARCHAR(100),
    date_inscription DATE,

    -- CHECK : contrainte supplémentaire demandée
    -- Ici, statut limité à en_attente ou valide
    statut_inscription VARCHAR(20)
        CHECK (statut_inscription IN ('en_attente','valide')),

    mot_de_passe VARCHAR(50) NOT NULL
);

-- Table ADMINISTRATEUR :
-- Stocke les comptes de connexion "métier" (interface C#)
-- Le champ role permet de distinguer principal / secondaire
CREATE TABLE Administrateur (
    id_admin INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(50),
    prenom VARCHAR(50),

    -- UNIQUE : login admin unique
    login VARCHAR(50) UNIQUE NOT NULL,

    mot_de_passe VARCHAR(50) NOT NULL,

    -- CHECK : contrainte supplémentaire (rôle limité)
    role VARCHAR(20)
        CHECK (role IN ('principal','secondaire'))
);

-- Table COACH :
-- Informations sur les coachs (spécialité, téléphone, etc.)
CREATE TABLE Coach (
    id_coach INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(50),
    prenom VARCHAR(50),
    specialite VARCHAR(50),
    telephone VARCHAR(20)
);

-- Table COURS :
-- Chaque cours est animé par 1 coach
-- Donc id_coach est une clé étrangère vers Coach
CREATE TABLE Cours (
    id_cours INT AUTO_INCREMENT PRIMARY KEY,
    nom VARCHAR(50),
    description VARCHAR(200),
    horaire VARCHAR(50),

    -- CHECK : capacité max strictement > 0
    capacite_max INT CHECK (capacite_max > 0),

    id_coach INT,
    FOREIGN KEY (id_coach) REFERENCES Coach(id_coach)
);

-- Table RESERVATION :
-- Table d'association entre Membre et Cours (relation N-N)
-- Chaque réservation appartient à 1 membre et 1 cours
CREATE TABLE Reservation (
    id_reservation INT AUTO_INCREMENT PRIMARY KEY,
    date_reservation DATE,
    id_membre INT,
    id_cours INT,

    -- UNIQUE : un membre ne peut réserver qu'une fois le même cours
    UNIQUE (id_membre, id_cours),

    FOREIGN KEY (id_membre) REFERENCES Membre(id_membre),
    FOREIGN KEY (id_cours) REFERENCES Cours(id_cours)
);