CREATE DATABASE StudentLab05
GO
USE StudentLab05
GO

CREATE TABLE Faculty (
    FacultyID int PRIMARY KEY,
    FacultyName nvarchar(200)
);

CREATE TABLE Major (
    FacultyID int,
    MajorID int PRIMARY KEY,
    Name nvarchar(200),
    FOREIGN KEY (FacultyID) REFERENCES Faculty(FacultyID)
);

CREATE TABLE Student (
    StudentID nvarchar(10) PRIMARY KEY,
    FullName nvarchar(200),
    AverageScore float,
    FacultyID int,
    MajorID int NULL, 
    Avatar nvarchar(255),
    FOREIGN KEY (FacultyID) REFERENCES Faculty(FacultyID),
    FOREIGN KEY (MajorID) REFERENCES Major(MajorID)
);

INSERT INTO Faculty (FacultyID, FacultyName) VALUES 
(1, N'Công nghệ thông tin'),
(2, N'Ngôn ngữ Anh'),
(3, N'Quản trị kinh doanh');
GO

INSERT INTO Major (FacultyID, MajorID, Name) VALUES (1, 1, N'Công nghệ phần mềm');
INSERT INTO Major (FacultyID, MajorID, Name) VALUES (1, 2, N'Hệ thống thông tin');
INSERT INTO Major (FacultyID, MajorID, Name) VALUES (1, 3, N'An toàn thông tin');
INSERT INTO Major (FacultyID, MajorID, Name) VALUES (2, 4, N'Tiếng Anh Thương mại');
INSERT INTO Major (FacultyID, MajorID, Name) VALUES (2, 5, N'Tiếng Anh Biên phiên dịch');
INSERT INTO Major (FacultyID, MajorID, Name) VALUES (3, 6, N'Quản trị du lịch');
GO

INSERT INTO Student (StudentID, FullName, AverageScore, FacultyID, MajorID, Avatar) VALUES 
(N'1234560001', N'Nguyễn Văn An', 9.5, 1, 1, N'1234560001.jpg'),
(N'1234560002', N'Trần Thị Bích', 8.0, 1, 2, N'1234560002.jpg'),
(N'1234560003', N'Lê Văn Cường', 7.2, 1, 1, NULL),
(N'1234560004', N'Phạm Minh Dũng', 6.5, 1, 3, N'1234560004.png'),
(N'1234560005', N'Hoàng Thị Em', 9.0, 1, 2, NULL),
(N'1234560006', N'Vũ Văn Phong', 5.5, 1, NULL, NULL),
(N'1234560007', N'Ngô Thị Gấm', 4.0, 1, NULL, NULL), 
(N'1234560008', N'Đặng Văn Hùng', 8.5, 1, 3, N'1234560008.jpg');

INSERT INTO Student (StudentID, FullName, AverageScore, FacultyID, MajorID, Avatar) VALUES 
(N'1234560009', N'Lý Thị Lan', 8.2, 2, 4, N'1234560009.jpg'),
(N'1234560010', N'Bùi Văn Khánh', 7.0, 2, 5, NULL),
(N'1234560011', N'Đỗ Thị Mai', 6.8, 2, 4, NULL),
(N'1234560012', N'Hồ Văn Nam', 5.0, 2, NULL, NULL), 
(N'1234560013', N'Dương Thị Oanh', 9.2, 2, 5, N'1234560013.png');

INSERT INTO Student (StudentID, FullName, AverageScore, FacultyID, MajorID, Avatar) VALUES 
(N'1234560014', N'Trương Văn Phú', 7.8, 3, 6, NULL),
(N'1234560015', N'Lương Thị Quyên', 8.8, 3, 6, N'1234560015.jpg'),
(N'1234560016', N'Đinh Văn Rồng', 6.0, 3, NULL, NULL), 
(N'1234560017', N'Cao Thị Sương', 9.5, 3, 6, NULL);

INSERT INTO Student (StudentID, FullName, AverageScore, FacultyID, MajorID, Avatar) VALUES 
(N'1234560018', N'Phan Văn Tài', 3.5, 1, NULL, NULL),

(N'1234560019', N'Vương Thị Uyên', 10.0, 2, 4, N'1234560019.jpg'),
(N'1234560020', N'Mai Văn Vũ', 7.5, 3, NULL, NULL);