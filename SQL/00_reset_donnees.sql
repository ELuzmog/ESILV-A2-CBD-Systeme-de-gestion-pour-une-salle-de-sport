USE SalleDeSport;

-- =========================
-- SUPPRESSION DES DONNEES
-- =========================
-- Ordre important à cause des clés étrangères

DELETE FROM Reservation;
DELETE FROM Cours;
DELETE FROM Coach;
DELETE FROM Membre;
DELETE FROM Administrateur;

-- DELETE ne remet pas les compteurs à zéro : sans ces lignes, les cours insérés plus bas pointeraient vers des coachs qui n'existent plus
ALTER TABLE Reservation AUTO_INCREMENT = 1;
ALTER TABLE Cours AUTO_INCREMENT = 1;
ALTER TABLE Coach AUTO_INCREMENT = 1;
ALTER TABLE Membre AUTO_INCREMENT = 1;
ALTER TABLE Administrateur AUTO_INCREMENT = 1;

-- =========================
-- ADMINISTRATEURS
-- =========================

INSERT INTO Administrateur VALUES
(NULL, 'PHAM', 'Joseph', 'jpham', 'pass', 'principal'),
(NULL, 'HOUARD', 'Alexandre', 'ahouard', 'pass', 'principal'),
(NULL, 'OHAYON', 'Eliot', 'eohayon', 'pass', 'secondaire');

-- =========================
-- COACHS
-- =========================

INSERT INTO Coach VALUES
(NULL, 'Durand', 'Paul', 'Musculation', '0600000000'),
(NULL, 'Martin', 'Claire', 'Cardio Training', '0600000001'),
(NULL, 'Bernard', 'Lucas', 'Yoga / Bien-être', '0600000002');

-- =========================
-- COURS
-- =========================

-- Coach 1 : Paul Durand
INSERT INTO Cours VALUES
(NULL, 'Cross Training', 'Cours intensif full body', 'Lundi 18h', 10, 1),
(NULL, 'Musculation Débutant', 'Renforcement musculaire', 'Mercredi 17h', 8, 1);

-- Coach 2 : Claire Martin
INSERT INTO Cours VALUES
(NULL, 'Cardio Boxing', 'Cardio + coordination', 'Mardi 19h', 12, 2),
(NULL, 'HIIT', 'Entrainement fractionné haute intensité', 'Jeudi 18h', 10, 2);

-- Coach 3 : Lucas Bernard
INSERT INTO Cours VALUES
(NULL, 'Yoga Relax', 'Détente et respiration', 'Vendredi 12h', 15, 3),
(NULL, 'Stretching', 'Souplesse et mobilité', 'Samedi 10h', 15, 3);

-- =========================
-- MEMBRES
-- =========================

-- Membres validés (peuvent se connecter et réserver)
INSERT INTO Membre VALUES
(NULL, 'PHAM', 'Joseph', 'joseph.pham@mail.com', '0611111111', 'Paris', CURDATE(), 'valide', 'pass'),
(NULL, 'HOUARD', 'Alexandre', 'alexandre.houardm@mail.com', '0611111112', 'Paris', CURDATE(), 'valide', 'pass'),
(NULL, 'DUPONT', 'Alice', 'alice.dupont@mail.com', '0611111113', 'Nanterre', CURDATE(), 'valide', 'pass'),
(NULL, 'MARTIN', 'Thomas', 'thomas.martin@mail.com', '0611111114', 'Courbevoie', CURDATE(), 'valide', 'pass'),
(NULL, 'LEGRAND', 'Sophie', 'sophie.legrand@mail.com', '0611111115', 'Puteaux', CURDATE(), 'valide', 'pass');

-- Membres en attente (ne peuvent pas se connecter)
INSERT INTO Membre VALUES
(NULL, 'OHAYON', 'Eliot', 'eliot.ohayon@mail.com', '0622222222', 'La Défense', CURDATE(), 'en_attente', 'pass'),
(NULL, 'MOREAU', 'Lucas', 'lucas.moreau@mail.com', '0622222223', 'Paris', CURDATE(), 'en_attente', 'pass');
