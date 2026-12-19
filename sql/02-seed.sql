INSERT INTO members (full_name, email) VALUES
('Nguyen Hoang Thuan', 'thuan@gmail.com'),
('Tran Van An', 'an@gmail.com'),
('Le Thi Mai', 'mai@gmail.com'),
('Pham Minh Khang', 'khang@gmail.com');

INSERT INTO courses (title, capacity) VALUES
('Lap trinh Back End', 40),
('Co so du lieu', 35),
('Lap trinh Front End', 30);

INSERT INTO registrations (member_id, course_id, status) VALUES
(1, 1, 'confirmed'),
(2, 1, 'pending'),
(3, 2, 'confirmed'),
(1, 2, 'cancelled'),
(2, 3, 'pending'),
(3, 3, 'confirmed');