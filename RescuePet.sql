USE master;
GO

IF EXISTS (SELECT * FROM sys.databases WHERE Name = 'RescuePet')
    DROP DATABASE RescuePet;
GO

CREATE DATABASE RescuePet;
GO

USE RescuePet;
GO

-- Drop tables if they exist
IF OBJECT_ID('dbo.Adoption', 'U') IS NOT NULL
    DROP TABLE Adoption;

IF OBJECT_ID('dbo.Pet', 'U') IS NOT NULL
    DROP TABLE Pet;

IF OBJECT_ID('dbo.[User]', 'U') IS NOT NULL
    DROP TABLE [User];

IF OBJECT_ID('dbo.Donation', 'U') IS NOT NULL
    DROP TABLE Donation;
GO

-- Create User table
CREATE TABLE [User] 
(
   UserID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
   UserName VARCHAR(255) NOT NULL,
   LastName VARCHAR(255) NOT NULL,
   PhoneNumber VARCHAR(255) NOT NULL
);
GO

-- Create Pet table
CREATE TABLE Pet
(
   PetID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
   PetName VARCHAR(255) NOT NULL,
   Gender VARCHAR(50) NOT NULL,
   [Location] VARCHAR(255) NOT NULL,
   Breed VARCHAR(255) NOT NULL,
   [Weight] Float NOT NULL,
   PetStory VARCHAR(1000) NOT NULL,
   PetType VARCHAR(100) NOT NULL,
   ImageUrl NVARCHAR(500) NOT NULL,
   Age VARCHAR(20) NOT NULL,
   [Status] VARCHAR(100) NOT NULL DEFAULT 'Available',
   UserID INT NOT NULL REFERENCES [User](UserID)
);
GO

-- Create Adoption table
CREATE TABLE Adoption
(
   AdoptionID INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
   PetID INT NOT NULL REFERENCES Pet(PetID),
   UserID INT NOT NULL REFERENCES [User](UserID),
   AdoptionDate DATE NOT NULL
);
GO

CREATE TABLE Donation
(
  DonationID INT Identity (1,1) Primary Key Not NUll,
  UserID Int not null REFERENCES [User](UserID),
  UserName varchar(50) Not null,
  UserSurname varchar(50) NOT NULL,
  Amount DECIMAL(15,2) NOT NULL,  
  DonationDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Insert sample Users
INSERT INTO [User] (UserName, LastName, PhoneNumber) 
VALUES 
('Jack','Mabunda','0896754321'),
('Jack','Mphahlele','0823456789'),
('Samantha','Dlamini','0821234567'),
('Thabo','Nkosi','0812345678'),
('Lerato','Mokoena','0833456789');
GO

-- Insert sample Pets (include UserID properly)
INSERT INTO Pet (PetName, Gender, [Location], Breed, [Weight], PetStory, PetType, ImageUrl, Age, [Status], UserID)
VALUES 
('Bobby','Male','Gauteng','Bull Dog',9.12,'Born in Joburg and got lost.','Dog',
 'data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/...','7','Available',1),
('Luna','Female','Cape Town','Siamese',4.50,'Found wandering in the streets.','Cat',
 'data:image/jpeg;base64,...','6','Available',2),
('Max','Male','Durban','Golden Retriever',12.80,'Owner moved and abandoned him.','Dog',
 'data:image/jpeg;base64,...','8','Available',3),
('Milo','Male','Pretoria','Persian',5.30,'Rescued from neglect.','Cat',
 'data:image/jpeg;base64,...','4','Available',4),
('Ryan','Male','Gauteng','Bull Dog',11.12,'Found lost in the park. Owner forgot it there.','Dog',
 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcST7qfXOS_3av6Y73yZvdq0hmemkdjUsoYwcw&s','8','Available',5);

-- More sample pets
INSERT INTO Pet (PetName, Gender, [Location], Breed, [Weight], PetStory, PetType, ImageUrl, Age, [Status], UserID)
VALUES
('Bob','Male','Limpopo','Bull Dog',9.12,'Born in Polokwane and got lost.','Dog',
 'data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/...','6','Available',1),
('Lerato','Female','Cape Town','Persian',6.50,'Found wandering in the streets.','Cat',
 'data:image/jpeg;base64,...','6','Available',2),
('Brad','Male','North West','Golden Retriever',10.80,'Owner moved and abandoned him.','Dog',
 'data:image/jpeg;base64,...','8','Available',3);
GO

-- Insert sample Adoption
INSERT INTO Adoption (PetID, UserID, AdoptionDate) 
VALUES (1, 1, '2025-09-09'),
       (2, 2, '2025-09-10'),
       (3, 3, '2025-09-11'),
       (4, 4, '2025-09-12');
GO

--Insert sample Donation--
INSERT INTO Donation(UserID,UserName,UserSurname,Amount,DonationDate)
VALUES
(1,'Jack','Mabunda',6000,'2025-09-09');
GO



-- Check inserted data
SELECT * FROM Pet;
SELECT * FROM [User];
SELECT * FROM Adoption;
SELECT * FROM Donation;