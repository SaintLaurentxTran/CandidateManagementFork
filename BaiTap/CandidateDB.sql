-- Tạo database
CREATE DATABASE CandidateDB;
GO

USE CandidateDB;
GO

-- Bảng Ứng viên
CREATE TABLE Candidate (
    CVNo INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100),
    EmailAddress NVARCHAR(100),
    WorkExperienceYear INT,
    ExpectedSalary DECIMAL(18,2)
);
GO

-- Bảng Kỹ năng
CREATE TABLE Skill (
    SkillNo INT IDENTITY(1,1) PRIMARY KEY,
    SkillName NVARCHAR(100)
);
GO

-- Bảng Ứng viên - Kỹ năng
CREATE TABLE CandidateSkill (
    CVNo INT,
    SkillNo INT,
    PRIMARY KEY (CVNo, SkillNo),
    FOREIGN KEY (CVNo) REFERENCES Candidate(CVNo) ON DELETE CASCADE,
    FOREIGN KEY (SkillNo) REFERENCES Skill(SkillNo) ON DELETE CASCADE
);
GO

-- Bảng Công việc
CREATE TABLE Job (
    JobId INT IDENTITY(1,1) PRIMARY KEY,
    JobTitle NVARCHAR(100),
    JobDescription NVARCHAR(200),
    RequiredSkillId INT,
    RequiredExperience INT,
    RequiredMaxSalary DECIMAL(18,2),
    FOREIGN KEY (RequiredSkillId) REFERENCES Skill(SkillNo)
);
GO

-- Thêm dữ liệu mẫu
INSERT INTO Skill (SkillName)
VALUES (N'C#'), (N'Java'), (N'Python'), (N'SQL'), (N'JavaScript');
GO

INSERT INTO Candidate (FullName, EmailAddress, WorkExperienceYear, ExpectedSalary)
VALUES 
(N'Nguyễn Văn A', 'a@gmail.com', 3, 1500),
(N'Trần Thị B', 'b@gmail.com', 5, 2000),
(N'Lê Văn C', 'c@gmail.com', 1, 1000);
GO

INSERT INTO CandidateSkill (CVNo, SkillNo)
VALUES
(1, 1), (1, 4),
(2, 2), (2, 3),
(3, 5);
GO
