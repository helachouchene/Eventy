USE [aspnet-Eventy-4a0d88f7-fb22-419c-8750-197f5c3f51e2]
GO

-- 1. Supprimez l'index sur EvenementId
IF EXISTS (SELECT name FROM sys.indexes WHERE name = 'IX_Reservations_EvenementId')
DROP INDEX [IX_Reservations_EvenementId] ON [dbo].[Reservations];

-- 2. Supprimez la contrainte de clé étrangère
IF EXISTS (SELECT * FROM sys.foreign_keys WHERE name = 'FK_Reservations_Evenements_EvenementId')
ALTER TABLE [dbo].[Reservations] DROP CONSTRAINT [FK_Reservations_Evenements_EvenementId];

-- 3. Mettez à jour toutes les valeurs NULL à 0
UPDATE [dbo].[Reservations] SET [EvenementId] = 0 WHERE [EvenementId] IS NULL;

-- 4. Modifiez la colonne pour la rendre non-nullable
ALTER TABLE [dbo].[Reservations] ALTER COLUMN [EvenementId] INT NOT NULL;

-- 5. Ajoutez une contrainte de valeur par défaut
ALTER TABLE [dbo].[Reservations] ADD CONSTRAINT [DF_Reservations_EvenementId] DEFAULT 0 FOR [EvenementId];

-- 6. Recréez l'index
CREATE NONCLUSTERED INDEX [IX_Reservations_EvenementId] ON [dbo].[Reservations]([EvenementId] ASC);

-- 7. Recréez la contrainte de clé étrangère
ALTER TABLE [dbo].[Reservations] ADD CONSTRAINT [FK_Reservations_Evenements_EvenementId] 
FOREIGN KEY ([EvenementId]) REFERENCES [dbo].[Evenements] ([Id]);

