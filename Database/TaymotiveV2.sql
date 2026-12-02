CREATE DATABASE IF NOT EXISTS taymotive_v2
CHARACTER SET utf8mb4
COLLATE utf8mb4_0900_ai_ci;

USE taymotive_v2;

-- 1. Usuarios
CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(150) NOT NULL,
    Age INT NOT NULL,
    Weight DOUBLE NOT NULL,
    Height DOUBLE NOT NULL,
    Username VARCHAR(100) NOT NULL UNIQUE,
    Password VARCHAR(512) NOT NULL DEFAULT '',
    Goal VARCHAR(255) NOT NULL DEFAULT '',
    Role ENUM('User', 'Admin', 'PaymentAdmin')
        NOT NULL DEFAULT 'User',
    ActivationCodeHash VARCHAR(512) NOT NULL DEFAULT '',
    ActivationCodeExpiration DATETIME NULL,
    IsActivated BOOLEAN NOT NULL DEFAULT FALSE,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE
);

-- 2. Entrenadores
CREATE TABLE Trainers (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(150) NOT NULL,
    Age INT NOT NULL,
    Weight DOUBLE NOT NULL,
    Height DOUBLE NOT NULL,
    Specialty VARCHAR(150) NOT NULL,
    IsPersonalTrainer BOOLEAN NOT NULL DEFAULT FALSE
);

-- 3. Rutinas
CREATE TABLE Routines (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    TrainerId INT NULL,
    Name VARCHAR(150) NOT NULL,
    Description TEXT,
    Duration INT NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    Sets INT NOT NULL DEFAULT 0,
    Repetitions INT NOT NULL DEFAULT 0,

    FOREIGN KEY (UserId)
        REFERENCES Users(Id),

    FOREIGN KEY (TrainerId)
        REFERENCES Trainers(Id)
        ON DELETE SET NULL,

    UNIQUE (UserId, Id)
);

-- 4. Mediciones
CREATE TABLE Measurements (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    MeasurementDate DATETIME NOT NULL,
    Weight DOUBLE NOT NULL,
    Height DOUBLE NOT NULL,
    BMI DOUBLE NOT NULL,

    FOREIGN KEY (UserId)
        REFERENCES Users(Id)
);

-- 5. Visitas
CREATE TABLE Visits (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    VisitDate DATETIME NOT NULL,
    ClassName VARCHAR(100) NOT NULL,

    FOREIGN KEY (UserId)
        REFERENCES Users(Id)
);

-- 6. Objetivos fitness
CREATE TABLE FitnessGoals (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    GoalType VARCHAR(100) NOT NULL,
    InitialValue DOUBLE NOT NULL,
    TargetValue DOUBLE NOT NULL,
    CurrentValue DOUBLE NOT NULL,
    StartDate DATETIME NOT NULL,
    EndDate DATETIME NOT NULL,
    IsCompleted BOOLEAN NOT NULL DEFAULT FALSE,

    FOREIGN KEY (UserId)
        REFERENCES Users(Id)
);

-- 7. Insignias
CREATE TABLE Badges (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    Name VARCHAR(150) NOT NULL,
    Description TEXT,
    BadgeType VARCHAR(50) NOT NULL,
    AwardedDate DATETIME NOT NULL,

    FOREIGN KEY (UserId)
        REFERENCES Users(Id)
);

-- 8. Progreso de rutinas
CREATE TABLE RoutineProgress (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    RoutineId INT NOT NULL,
    ExerciseName VARCHAR(150) NOT NULL,
    Weight DOUBLE NOT NULL,
    ProgressDate DATETIME NOT NULL,

    FOREIGN KEY (UserId, RoutineId)
        REFERENCES Routines(UserId, Id)
);

-- 9. Mensualidades y pagos
CREATE TABLE MonthlyPayments (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,
    BillingMonth DATE NOT NULL,
    DueDate DATE NOT NULL,
    PaymentDate DATETIME NULL,
    IsPaid BOOLEAN NOT NULL DEFAULT FALSE,

    FOREIGN KEY (UserId)
        REFERENCES Users(Id),

    UNIQUE (UserId, BillingMonth),

    CHECK (Amount > 0)
);

-- Verificar las tablas creadas
SHOW TABLES;