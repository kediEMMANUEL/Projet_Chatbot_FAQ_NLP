
-- Base de données SmartFAQDB


IF DB_ID('SmartFAQDB') IS NULL
BEGIN
    CREATE DATABASE SmartFAQDB;
END
GO

USE SmartFAQDB;
GO


-- Table FAQ


CREATE TABLE Faq
(
    IdFaq INT IDENTITY(1,1) PRIMARY KEY,

    Question NVARCHAR(300) NOT NULL,

    Reponse NVARCHAR(2000) NOT NULL,

    MotsCles NVARCHAR(300) NULL,

    Categorie NVARCHAR(60) NULL,

    Actif BIT NOT NULL
        CONSTRAINT DF_Faq_Actif DEFAULT(1)
);
GO


-- Table ConversationLogs


CREATE TABLE ConversationLogs
(
    IdLog INT IDENTITY(1,1) PRIMARY KEY,

    SessionId UNIQUEIDENTIFIER NOT NULL,

    DateHeure DATETIME2 NOT NULL
        CONSTRAINT DF_Conversation_Date
        DEFAULT SYSDATETIME(),

    QuestionUtilisateur NVARCHAR(500) NOT NULL,

    IdFaq INT NULL,

    Score DECIMAL(4,3) NULL,

    Source NVARCHAR(10) NOT NULL,

    Reponse NVARCHAR(2000) NOT NULL,

    CONSTRAINT FK_Conversation_Faq
        FOREIGN KEY(IdFaq)
        REFERENCES Faq(IdFaq),

    CONSTRAINT CK_Source
        CHECK(Source IN ('FAQ','NLP','Aucune'))
);
GO


-- Table Admins


CREATE TABLE Admins
(
    IdAdmin INT IDENTITY(1,1) PRIMARY KEY,

    NomUtilisateur NVARCHAR(50)
        NOT NULL UNIQUE,

    MotDePasseHash VARBINARY(32)
        NOT NULL,

    Sel VARBINARY(16)
        NOT NULL
);
GO