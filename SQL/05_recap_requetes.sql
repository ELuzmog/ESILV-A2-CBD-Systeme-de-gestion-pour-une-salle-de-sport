/* Objectif : rassembler au même endroit toutes les requêtes SQL utilisées dans l'application C# (auth, inscription, réservations, statistiques) */

/* 1. AUTHENTIFICATION */

/* Connexion administrateur : on récupère le rôle (principal/secondaire) */
SELECT role
FROM Administrateur
WHERE login = ? AND mot_de_passe = ?;

/* Connexion membre : autorisée uniquement si statut_inscription = 'valide' */
SELECT id_membre
FROM Membre
WHERE email = ? AND mot_de_passe = ? AND statut_inscription = 'valide';

/* 2. INSCRIPTION ET GESTION DES MEMBRES */

/* Inscription : on crée un membre en statut "en_attente" */
INSERT INTO Membre (nom, prenom, email, telephone, adresse, date_inscription, statut_inscription, mot_de_passe)
VALUES (?, ?, ?, ?, ?, CURDATE(), 'en_attente', ?);

/* Validation admin : passe tous les membres en_attente à valide */
UPDATE Membre
SET statut_inscription = 'valide'
WHERE statut_inscription = 'en_attente';


/* 3. GESTION DES COURS */

/* Ajout d'un cours (admin principal) */
INSERT INTO Cours
VALUES (NULL, ?, ?, ?, ?, ?);

/* Affichage liste des cours pour réservation */
SELECT id_cours, nom, horaire
FROM Cours;


/* 4. RESERVATIONS */

/* Réservation : insertion dans la table d'association Reservation */
INSERT INTO Reservation
VALUES (NULL, CURDATE(), ?, ?);

/* Annulation : suppression d'une réservation appartenant au membre */
DELETE FROM Reservation
WHERE id_reservation = ? AND id_membre = ?;


/* 5. INTERFACE EVALUATION / STATISTIQUES */

/* COUNT : nombre total de membres */
SELECT COUNT(*)
FROM Membre;

/* GROUP BY : répartition validé / en_attente */
SELECT statut_inscription, COUNT(*)
FROM Membre
GROUP BY statut_inscription;

/* LEFT JOIN + COUNT : participation par cours (inclut cours à 0 réservation) */
SELECT C.id_cours, C.nom, COUNT(R.id_reservation) AS nb_reservations
FROM Cours C
LEFT JOIN Reservation R ON C.id_cours = R.id_cours
GROUP BY C.id_cours, C.nom
ORDER BY nb_reservations DESC;

/* JOIN + LEFT JOIN + COUNT : coachs les plus suivis */
SELECT CO.id_coach, CO.nom, CO.prenom, COUNT(R.id_reservation) AS nb_reservations
FROM Coach CO
JOIN Cours C ON CO.id_coach = C.id_coach
LEFT JOIN Reservation R ON C.id_cours = R.id_cours
GROUP BY CO.id_coach, CO.nom, CO.prenom
ORDER BY nb_reservations DESC;

/* LEFT JOIN : cours sans réservation */
SELECT C.id_cours, C.nom
FROM Cours C
LEFT JOIN Reservation R ON C.id_cours = R.id_cours
WHERE R.id_reservation IS NULL;

/* Sous-requête : membres ayant réservé */
SELECT id_membre, nom, prenom
FROM Membre
WHERE id_membre IN (
    SELECT id_membre
    FROM Reservation
);

/* Requête ensembliste : UNION (sans doublons) */
SELECT nom FROM Membre
UNION
SELECT nom FROM Coach;