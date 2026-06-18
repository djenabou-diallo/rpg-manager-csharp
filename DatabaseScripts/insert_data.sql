USE TP1_LSDA;
GO

INSERT INTO Lieu (NomLieu, Royaume, Dangerosite)
VALUES
('Minas Tirith', 'Gondor', 3),
('Fondcombe', 'Rivendell', 1),
('Mordor', 'Sauron', 10);

INSERT INTO Personnage (Nom, Race, Faction)
VALUES
('Aragorn', 'Humain', 'Gondor'),
('Gandalf', 'Maia', 'Istari'),
('Legolas', 'Elfe', 'Elfes');