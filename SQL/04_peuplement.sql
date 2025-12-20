-- Objectif : insérer des données cohérentes pour tester l'application C#
-- On se place d'abord dans la base
USE SalleDeSport;


-- ADMINISTRATEURS
-- Ce sont les comptes "métier" utilisés par l'interface C# (AdminConnexion.cs) et NON les utilisateurs MySQL
INSERT INTO Administrateur VALUES
(NULL, 'PHAM', 'Joseph', 'jpham', 'pass', 'principal'),
(NULL, 'HOUARD', 'Alexandre', 'ahouard', 'pass', 'principal'),
(NULL, 'OHAYON', 'Eliot', 'eohayon', 'pass', 'secondaire');


-- COACHS
-- Trois coachs avec spécialités différentes
INSERT INTO Coach VALUES
(NULL, 'Durand', 'Paul', 'Musculation', '0600000000'),
(NULL, 'Martin', 'Claire', 'Cardio Training', '0600000001'),
(NULL, 'Bernard', 'Lucas', 'Yoga / Bien-être', '0600000002');


-- COURS
-- Chaque cours référence un coach par id_coach
-- Ici : 1 = Durand, 2 = Martin, 3 = Bernard (car insertion dans cet ordre)
INSERT INTO Cours VALUES
(NULL, 'Cross Training', 'Cours intensif full body', 'Lundi 18h', 10, 1),
(NULL, 'Musculation Débutant', 'Renforcement musculaire', 'Mercredi 17h', 8, 1);

INSERT INTO Cours VALUES
(NULL, 'Cardio Boxing', 'Cardio + coordination', 'Mardi 19h', 12, 2),
(NULL, 'HIIT', 'Entrainement fractionné haute intensité', 'Jeudi 18h', 10, 2);

INSERT INTO Cours VALUES
(NULL, 'Yoga Relax', 'Détente et respiration', 'Vendredi 12h', 15, 3),
(NULL, 'Stretching', 'Souplesse et mobilité', 'Samedi 10h', 15, 3);


-- MEMBRES
-- Membres "valide" : peuvent se connecter et réserver (MembreConnexion.cs impose 'valide')
INSERT INTO Membre VALUES
(NULL, 'PHAM', 'Joseph', 'joseph.pham@mail.com', '0611111111', 'Paris', CURDATE(), 'valide', 'pass'),
(NULL, 'HOUARD', 'Alexandre', 'alexandre.houardm@mail.com', '0611111112', 'Paris', CURDATE(), 'valide', 'pass'),
(NULL, 'DUPONT', 'Alice', 'alice.dupont@mail.com', '0611111113', 'Nanterre', CURDATE(), 'valide', 'pass'),
(NULL, 'MARTIN', 'Thomas', 'thomas.martin@mail.com', '0611111114', 'Courbevoie', CURDATE(), 'valide', 'pass'),
(NULL, 'LEGRAND', 'Sophie', 'sophie.legrand@mail.com', '0611111115', 'Puteaux', CURDATE(), 'valide', 'pass');

-- Membres "en_attente" : existent mais ne peuvent pas se connecter avant validation admin
INSERT INTO Membre VALUES
(NULL, 'OHAYON', 'Eliot', 'eliot.ohayon@mail.com', '0622222222', 'La Défense', CURDATE(), 'en_attente', 'pass'),
(NULL, 'MOREAU', 'Lucas', 'lucas.moreau@mail.com', '0622222223', 'Paris', CURDATE(), 'en_attente', 'pass');