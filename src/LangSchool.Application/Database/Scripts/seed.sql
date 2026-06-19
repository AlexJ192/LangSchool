-- Početni podaci za tabelu users
INSERT INTO users (name, surname, gender, birthday, phone_number, email, password, role,is_deleted) VALUES
('Marko', 'Marković', 0, '2000-05-15', '+381-60-1234567', 'marko@example.com', 'marko123', 0,false),
('Ana', 'Anić', 1, '1998-08-22', '+381-60-1234568', 'ana@example.com', 'ana123', 1,false),
('Petar', 'Petrović', 0, '2001-03-10', '+381-60-1234569', 'petar@example.com', 'petar123', 0,false),
('Jovana', 'Jovanović', 1, '1999-11-30', '+381-60-1234570', 'jovana@example.com', 'jovana123', 1,false),
('Stefan', 'Stefanović', 0, '2002-01-25', '+381-60-1234571', 'stefan@example.com', 'stefan123', 0,false),
('Milica', 'Milić', 1, '2000-07-08', '+381-60-1234572', 'milica@example.com', 'milica123', 0,false),
('Nikola', 'Nikolić', 0, '1997-12-18', '+381-60-1234573', 'nikola@example.com', 'nikola123', 1,false),
('Ivana', 'Ivanović', 1, '2001-09-05', '+381-60-1234574', 'ivana@example.com', 'ivana123', 0,false),
('Student', 'Test', 0, '2000-01-01', '+381-60-1234576', 'student@example.com', 'student123', 0,false),
('Teacher', 'Test', 1, '1995-01-01', '+381-60-1234577', 'teacher@example.com', 'teacher123', 1,false),
('Director', 'Test', 0, '1990-01-01', '+381-60-1234578', 'director@example.com', 'director123', 2,false),
('Lazar', 'Lazić', 0, '2002-02-12', '+381-60-1234579', 'lazar@example.com', 'lazar123', 0, false),
('Sara', 'Sarić', 1, '2003-07-19', '+381-60-1234580', 'sara@example.com', 'sara123', 0, false),
('Filip', 'Filipović', 0, '2001-12-04', '+381-60-1234581', 'filip@example.com', 'filip123', 0, false),
('Teodora', 'Teodorović', 1, '2002-09-28', '+381-60-1234582', 'teodora@example.com', 'teodora123', 0, false);

-- Seed data for students table (role = 0)
INSERT INTO students (id, education_level, penalty_points, is_blocked) VALUES
    (1, 2, 2, FALSE),
    (3, 0, 0, FALSE),
    (5, 4, 1, FALSE),
    (6, 3, 1, FALSE),
    (8, 2, 0, FALSE),
    (9, 1, 0, FALSE),
    (12, 2, 0, FALSE),
    (13, 3, 0, FALSE),
    (14, 1, 0, FALSE),
    (15, 4, 0, FALSE);

-- Seed data for teachers table (role = 1)
INSERT INTO teachers (id, language, language_level, date_added) VALUES
(2, 'Engleski, Italijanski, Kineski', 'A2, A2, A1', '2026-03-03'),
(4, 'Nemački, Engleski', 'B1, C1', '2026-02-02'),
(7, 'Španski, Nemački', 'A1, A1', '2026-01-01'),
(10, 'Francuski, Ruski', 'B2, B1', '2025-12-12');

-- Seed data for exam_sessions table
INSERT INTO exam_sessions (teacher_id, language, language_level, exam_datetime, max_students, status) VALUES
(2, 'Engleski', 'A2', '2026-05-10 10:00:00', 25, 2),
(4, 'Nemački', 'B1', '2026-05-17 12:00:00', 20, 2),
(7, 'Španski', 'A1', '2026-05-24 09:30:00', 18, 0),
(2, 'Engleski', 'A2', '2026-06-10 10:00:00', 25, 0),
(4, 'Nemački', 'B1', '2026-06-17 12:00:00', 20, 0),
(7, 'Španski', 'A1', '2026-06-24 09:30:00', 18, 0),
(10, 'Francuski', 'B2', '2026-06-07 11:00:00', 16, 0),
(2, 'Italijanski', 'A2', '2026-06-14 14:00:00', 15, 0),
(4, 'Engleski', 'C1', '2026-04-01 13:00:00', 12, 3),
(7, 'Nemački', 'A1', '2026-03-15 08:30:00', 20, 3),
(10, 'Ruski', 'B1', '2026-04-20 10:30:00', 14, 2),
(2, 'Kineski', 'A1', '2026-05-03 15:00:00', 10, 4),
(4, 'Engleski', 'B2', '2026-05-18 16:00:00', 22, 3),
(7, 'Španski', 'A1', '2026-06-21 10:00:00', 24, 0),
(10, 'Francuski', 'B2', '2026-06-20 10:00:00', 20, 0),
(10, 'Francuski', 'B2', '2026-06-21 10:00:00', 1, 0),
(2, 'Kineski', 'A1', '2026-07-03 15:00:00', 10, 0);

-- Seed data for courses table
INSERT INTO courses (teacher_id,language,language_level,duration_in_weeks,class_days,start_date,is_online,max_students,status,director_created) VALUES
(2,'Engleski','A2',6,1|4,'2026-04-16',false,25,0, false),
(4,'Nemački','B1',8,2|8|16,'2026-05-02',false,15,0, false),
(7,'Španski','A1',4,2|32,'2026-03-05',false,30,2, false),
(10,'Francuski','B2',6,1|8,'2026-03-20',false,20,2, false),
(2,'Italijanski','A2',4,4|16,'2026-06-01',true,null,0, false),
(4,'Engleski','C1',8,2|32,'2026-07-01',true,null,0, false),
(7,'Nemački','A1',6,1|4,'2026-07-10',false,18,0, false),
(10,'Ruski','B1',4,8|16,'2026-07-15',true,null,0, false),
(null,'Kineski','A1',8,2|16,'2026-08-01',false,12,0, true),
(null,'Engleski','A2',8,2|16,'2026-10-01',false,12,0, true),
(2,'Kineski','A1',8,2|16,'2026-01-01',false,12,2, false);

-- Seed data for course_enrollments table
-- status: 0-Pending, 1-Accepted, 2-Completed, 3-Rejected, 4-Withdrawn, 5-Deleted
INSERT INTO course_enrollments (student_id, course_id, status, request_date, rejection_reason, is_deleted, grade) VALUES
(3, 1, 1, '2026-03-01 10:00:00', NULL, FALSE, NULL),
(3, 2, 1, '2026-03-01 10:00:00', NULL, FALSE, NULL),
(3, 3, 4, '2026-03-15 11:00:00', NULL, FALSE, 7),
(3, 4, 4, '2026-03-15 11:00:00', NULL, FALSE, 6),
(3, 6, 4, '2026-03-08 14:00:00', NULL, TRUE, 7),
(1, 3, 4, '2026-03-15 11:00:00', NULL, FALSE, 8),
(1, 4, 4, '2026-03-15 11:00:00', NULL, FALSE, 9),
(1, 10, 4, '2026-03-15 11:00:00', NULL, FALSE, 10);

-- Seed data for exam_enrollments table
INSERT INTO exam_enrollments (
    student_id,
    exam_id,
    status,
    reading_exam_points,
    writing_exam_points,
    listening_exam_points,
    oral_exam_points
) VALUES
(1, 2, 0, NULL, NULL, NULL, NULL),
(3, 2, 0, NULL, NULL, NULL, NULL),
(5, 2, 0, NULL, NULL, NULL, NULL),
(6, 2, 0, NULL, NULL, NULL, NULL),
(8, 2, 0, NULL, NULL, NULL, NULL),
(9, 2, 0, NULL, NULL, NULL, NULL),
(1, 4, 0, NULL, NULL, NULL, NULL),
(3, 5, 0, NULL, NULL, NULL, NULL),
(5, 10, 0, NULL, NULL, NULL, NULL),
(6, 10, 2, NULL, NULL, NULL, NULL),
(8, 10, 1, NULL, NULL, NULL, NULL),
(9, 10, 4, 18, 22, 14, 17),
(12, 4, 0, NULL, NULL, NULL, NULL),
(13, 4, 0, NULL, NULL, NULL, NULL),
(14, 4, 0, NULL, NULL, NULL, NULL),
(15, 4, 0, NULL, NULL, NULL, NULL),
(12, 8, 0, NULL, NULL, NULL, NULL),
(13, 8, 0, NULL, NULL, NULL, NULL),
(14, 8, 0, NULL, NULL, NULL, NULL),
(15, 8, 0, NULL, NULL, NULL, NULL),
(3, 8, 0, NULL, NULL, NULL, NULL),
(1, 3, 3, 38, 40, 28, 33),
(1, 9, 4, 12, 16, 10, 11),
(1, 12, 2, NULL, NULL, NULL, NULL),
(3, 3, 3, 45, 44, 30, 38),
(3, 10, 4, 16, 18, 12, 14),
(3, 4, 4, 19, 20, 15, 13);


INSERT INTO config(classroom_count, monthly_penalty_last_run) VALUES (2, '2026-04-01');

INSERT INTO course_enrollments(student_id, course_id, status) VALUES
(1, 1, 0),
(1, 8, 0),
(1, 6, 0),
(3, 5, 0),
(3, 1, 0),
(3, 6, 0),
(5, 9, 0),
(5, 2, 0),
(6, 2, 0),
(6, 4, 0),
(6, 3, 0),
(8, 9, 0),
(8, 4, 0),
(9, 1, 0),
(9, 2, 0),
(9, 6, 0);

UPDATE course_enrollments
SET status = 1
WHERE course_id IN (1, 2);


INSERT INTO penalty_points (course_id, student_id) VALUES
(3, 1),
(4, 1),
(2, 5),
(2, 6);