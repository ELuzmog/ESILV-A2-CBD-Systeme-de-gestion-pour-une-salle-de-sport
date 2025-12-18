-- Objectif : créer des utilisateurs MySQL, qui serviront à se connecter depuis l'application C#

-- On supprime d'abord les comptes si ils existent déjà, pour pouvoir relancer le script sans erreur
DROP USER IF EXISTS 'admin_principal'@'localhost';
DROP USER IF EXISTS 'admin_secondaire'@'localhost';

-- Admin principal MySQL : mot de passe utilisé dans Database.cs
CREATE USER 'admin_principal'@'localhost' IDENTIFIED BY 'admin123';

-- Droits complets sur la base (création, suppression, etc.)
GRANT ALL PRIVILEGES ON SalleDeSport.* TO 'admin_principal'@'localhost';

-- Admin secondaire MySQL : droits limités (SELECT, INSERT, UPDATE)
CREATE USER 'admin_secondaire'@'localhost' IDENTIFIED BY 'admin456';
GRANT SELECT, INSERT, UPDATE ON SalleDeSport.* TO 'admin_secondaire'@'localhost';

-- Applique les modifications de droits
FLUSH PRIVILEGES;