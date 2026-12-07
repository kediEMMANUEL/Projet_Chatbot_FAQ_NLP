USE SmartFAQDB;
GO

INSERT INTO Faq
(
    Question,
    Reponse,
    MotsCles,
    Categorie
)
VALUES

(
N'Quelles sont vos heures d''ouverture ?',
N'Nous sommes ouverts du lundi au vendredi de 9h à 17h.',
N'horaire ouvert fermé',
N'Général'
),

(
N'Comment puis-je réinitialiser mon mot de passe ?',
N'Cliquez sur "Mot de passe oublié" à la page de connexion.',
N'compte connexion acces',
N'Compte'
),

(
N'Quels modes de paiement acceptez-vous ?',
N'Nous acceptons Visa, Mastercard et les virements bancaires.',
N'paiement carte facture',
N'Paiement'
);
GO