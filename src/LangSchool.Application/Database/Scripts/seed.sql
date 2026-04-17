-- Početni podaci za tabelu users
INSERT INTO users (name, surname, gender, birthday, phone_number, email, password, role) VALUES
('Marko', 'Marković', 0, '2000-05-15', '+381-60-1234567', 'marko@example.com', 'marko123', 0),
('Ana', 'Anić', 1, '1998-08-22', '+381-60-1234568', 'ana@example.com', 'ana123', 1),
('Petar', 'Petrović', 0, '2001-03-10', '+381-60-1234569', 'petar@example.com', 'petar123', 0),
('Jovana', 'Jovanović', 1, '1999-11-30', '+381-60-1234570', 'jovana@example.com', 'jovana123', 1),
('Stefan', 'Stefanović', 0, '2002-01-25', '+381-60-1234571', 'stefan@example.com', 'stefan123', 0),
('Milica', 'Milić', 1, '2000-07-08', '+381-60-1234572', 'milica@example.com', 'milica123', 0),
('Nikola', 'Nikolić', 0, '1997-12-18', '+381-60-1234573', 'nikola@example.com', 'nikola123', 1),
('Ivana', 'Ivanović', 1, '2001-09-05', '+381-60-1234574', 'ivana@example.com', 'ivana123', 0),
('Student', 'Test', 0, '2000-01-01', '+381-60-1234576', 'student@example.com', 'student123', 0),
('Teacher', 'Test', 1, '1995-01-01', '+381-60-1234577', 'teacher@example.com', 'teacher123', 1),
('Director', 'Test', 0, '1990-01-01', '+381-60-1234578', 'director@example.com', 'director123', 2);

-- Seed data for students table (role = 0)
INSERT INTO students (id, education_level, penalty_points, is_blocked) VALUES
    (1, 'Fakultet', 2, FALSE),
    (3, 'Osnovna skola', 0, FALSE),
    (5, 'Master', 1, FALSE),
    (6, 'Fakultet', 1, FALSE),
    (8, 'Master', 0, FALSE),
    (9, 'Fakultet', 0, FALSE);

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
-- Seed data for teachers table (role = 1)
INSERT INTO teachers (id, language, language_level, date_added) VALUES (2, 'German', 'B2', '2026-03-03'), (4, 'Italian', 'C1', '2026-02-02'), (7, 'French', 'A2', '2026-01-01'), (10, 'French', 'A2', '2025-12-12');

-- Seed data for exam_sessions table
INSERT INTO exam_sessions (teacher_id, language, language_level, exam_datetime, max_students, status) VALUES
(2, 'Engleski', 'A2', '2026-05-10 10:00:00', 25, 0),
(4, 'Nemački', 'B1', '2026-05-17 12:00:00', 20, 0),
(7, 'Španski', 'A1', '2026-05-24 09:30:00', 18, 0),
(10, 'Francuski', 'B2', '2026-06-07 11:00:00', 16, 0),
(2, 'Italijanski', 'A2', '2026-06-14 14:00:00', 15, 0),
(4, 'Engleski', 'C1', '2026-04-01 13:00:00', 12, 2),
(7, 'Nemački', 'A1', '2026-03-15 08:30:00', 20, 2),
(10, 'Ruski', 'B1', '2026-04-20 10:30:00', 14, 1),
(2, 'Kineski', 'A1', '2026-05-03 15:00:00', 10, 3);

-- Seed data for courses table
INSERT INTO courses (teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status) VALUES
(2,'Engleski','A2',6,1|4,'2026-04-16',false,25,0),
(4,'Nemački','B1',8,2|8|16,'2026-05-02',false,15,0),
(7,'Španski','A1',4,2|32,'2026-04-05',false,30,1),
(10,'Francuski','B2',6,1|8,'2026-05-20',false,20,0),
(2,'Italijanski','A2',4,4|16,'2026-06-01',true,null,0),
(4,'Engleski','C1',8,2|32,'2026-07-01',true,null,0),
(7,'Nemački','A1',6,1|4,'2026-07-10',false,18,0),
(10,'Ruski','B1',4,8|16,'2026-07-15',true,null,0),
(2,'Kineski','A1',8,2|16,'2026-08-01',false,12,0);

INSERT INTO config(classroom_count) VALUES (2);
