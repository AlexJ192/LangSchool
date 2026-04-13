INSERT INTO users (username, password, name, surname, birthday, gender, phone_number) VALUES
    ('marko', 'marko123', 'Marko', 'Marković', '2000-05-15', 'Muski', '06012345678'),
    ('ana', 'ana123', 'Ana', 'Anić', '1998-08-22', 'Zenski', '06012345679'),
    ('petar', 'petar123', 'Petar', 'Petrović', '2001-03-10', 'Muski', '06012345670'),
    ('jovana', 'jovana123', 'Jovana', 'Jovanović', '1999-11-30', 'Muski', '06012345671'),
    ('stefan', 'stefan123', 'Stefan', 'Stefanović', '2002-01-25', 'Muski', '06012345672'),
    ('milica', 'milica123', 'Milica', 'Milić', '2000-07-08', 'Zenski', '06012345673'),
    ('nikola', 'nikola123', 'Nikola', 'Nikolić', '1997-12-18', 'Muski', '06012345674'),
    ('ivana', 'ivana123', 'Ivana', 'Ivanović', '2001-09-05', 'Muski', '06012345675');

INSERT INTO posts (title, content, created_at, user_id) VALUES
    ( 'Moj prvi post', 'Ovo je moj prvi post na platformi!', '2024-01-15 10:30:00', 1),
    ( 'Zanimljiv dan', 'Danas sam imao vrlo zanimljiv dan na fakultetu.', '2024-01-17 09:15:00', 1),
    ( 'Programiranje', 'Učim C# i Avalonia, jako je interesantno!', '2024-01-20 14:30:00', 1),
    ( 'Dobrodošli', 'Drago mi je što sam ovde.', '2024-01-16 14:20:00', 2),
    ( 'Vikend planovi', 'Šta planirate za vikend?', '2024-01-19 16:00:00', 2),
    ( 'Nova knjiga', 'Počela sam da čitam novu knjigu o programiranju.', '2024-01-22 11:00:00', 2),
    ( 'Nova tema', 'Želim da podelim nešto interesantno o bazama podataka.', '2024-01-18 11:45:00', 3),
    ( 'SQL je moćan', 'SQL je neverovatno moćan jezik za rad sa podacima.', '2024-01-21 10:00:00', 3),
    ( 'Postgres', 'Postgres je odličan sistem za upravljanje bazama.', '2024-01-23 15:30:00', 3),
    ( 'Učenje programiranja', 'Programiranje je fascinantno!', '2024-01-20 08:30:00', 4),
    ( 'Moj projekat', 'Radim na zanimljivom projektu.', '2024-01-22 13:15:00', 4),
    ( 'Pozdrav svima', 'Zdravo svima iz zajednice!', '2024-01-21 12:00:00', 5),
    ( 'Sport', 'Volim da trčim ujutru pre posla.', '2024-01-23 07:00:00', 5),
    ( 'Muzika', 'Slušam jazz muziku dok programiram.', '2024-01-24 18:30:00', 5),
    ( 'Moje iskustvo', 'Delim svoje iskustvo sa bazama podataka.', '2024-01-22 15:30:00', 6),
    ( 'Kafa', 'Najbolja kafa je ujutru!', '2024-01-24 08:00:00', 6),
    ( 'Fudbal', 'Volim da gledam fudbal vikendom.', '2024-01-21 16:00:00', 7),
    ( 'Putovanje', 'Planiram putovanje na more.', '2024-01-24 12:00:00', 7),
    ( 'Film', 'Pogledala sam odličan film sinoć.', '2024-01-22 20:00:00', 8),
    ( 'Trening', 'Redovno treniram u teretani.', '2024-01-25 06:30:00', 8);

INSERT INTO students (id, education_level, penalty_points, is_blocked) VALUES
    (5, 'Student', 2, FALSE),
    (6, 'Osnovna skola', 0, FALSE),
    (7, 'Master studije', 1, FALSE),
    (8, 'Student', 1, FALSE);
