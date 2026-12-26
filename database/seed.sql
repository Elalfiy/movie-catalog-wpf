-- sample data
IF NOT EXISTS (SELECT 1 FROM Movies)
INSERT INTO Movies (MovieName, MovieCategory, MovieProducer, MovieYear, UserID) VALUES
('Inception', 'Action', 'Christopher Nolan', 2010, 1),
('The Dark Knight', 'Action', 'Christopher Nolan', 2008, 1),
('The Grand Budapest Hotel', 'Comedy', 'Wes Anderson', 2014, 1),
('Paddington 2', 'Comedy', 'Paul King', 2017, 1),
('A Quiet Place', 'Horror', 'John Krasinski', 2018, 1),
('Get Out', 'Horror', 'Jordan Peele', 2017, 1),
('The Shawshank Redemption', 'Drama', 'Frank Darabont', 1994, 1),
('Forrest Gump', 'Drama', 'Robert Zemeckis', 1994, 1);
