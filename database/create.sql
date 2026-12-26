CREATE TABLE Users
(
	UserID INT IDENTITY (1,1) PRIMARY KEY,
	UserEmail NVARCHAR(50),
	UserName NVARCHAR(50),
	UserPassword NVARCHAR(50)
);

CREATE TABLE Movies
(
	MovieID INT IDENTITY (1,1) PRIMARY KEY,
	MovieName NVARCHAR(50),
	MovieCategory NVARCHAR(50),
	MovieProducer NVARCHAR(50),
	MovieYear INT,
	UserID INT,
	FOREIGN KEY (UserID) REFERENCES Users(UserID)
);

-- test account
INSERT INTO Users (UserEmail, UserName, UserPassword) VALUES
('youssefelalfiy1@gmail.com', 'Youssef Elalfy', '123456');
