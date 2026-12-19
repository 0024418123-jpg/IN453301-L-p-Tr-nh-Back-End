-- Cau 1: Liet ke dang ky da xac nhan
SELECT m.full_name, c.title AS course_name
FROM registrations r
JOIN members m ON r.member_id = m.id
JOIN courses c ON r.course_id = c.id
WHERE r.status = 'confirmed'
ORDER BY m.full_name;

-- Cau 2: Dem so luong dang ky cua tung khoa hoc
SELECT c.title, COUNT(r.id) AS so_dang_ky
FROM courses c
LEFT JOIN registrations r ON r.course_id = c.id
GROUP BY c.id, c.title
ORDER BY c.id;

-- Cau 3: Tim thanh vien chua dang ky khoa hoc nao
SELECT m.id, m.full_name, m.email
FROM members m
WHERE NOT EXISTS (
    SELECT 1
    FROM registrations r
    WHERE r.member_id = m.id
);