CREATE TABLE Users
(
);

CREATE TABLE Movies
(
	MovieID INT IDENTITY (1,1) PRIMARY KEY,
	MovieName NVARCHAR(50),
	MovieCategory NVARCHAR(50),
	MovieProducer NVARCHAR(50),
	MovieYear INT,
	FOREIGN KEY (UserID) REFERENCES Users(UserID)
);
