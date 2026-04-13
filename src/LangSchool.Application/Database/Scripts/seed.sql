-- Seed data for users table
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
INSERT INTO students (id) VALUES (1), (3), (5), (6), (8), (9);

-- Seed data for teachers table (role = 1)
INSERT INTO teachers (id) VALUES (2), (4), (7), (10);

-- Seed data for exam_sessions table
INSERT INTO exam_sessions (teacher_id, language, language_level, exam_datetime, max_students, status) VALUES
(2, 'English', 'A2', '2026-05-10 10:00:00', 25, 0),
(4, 'German', 'B1', '2026-05-17 12:00:00', 20, 0),
(7, 'Spanish', 'A1', '2026-05-24 09:30:00', 18, 0),
(10, 'French', 'B2', '2026-06-07 11:00:00', 16, 0),
(2, 'Italian', 'A2', '2026-06-14 14:00:00', 15, 0),
(4, 'English', 'C1', '2026-04-01 13:00:00', 12, 2),
(7, 'German', 'A1', '2026-03-15 08:30:00', 20, 2),
(10, 'Russian', 'B1', '2026-04-20 10:30:00', 14, 1),
(2, 'Chinese', 'A1', '2026-05-03 15:00:00', 10, 3);
