# Kiểm thử REST API - EduHub

Địa chỉ API: http://localhost:5000

## 1. Xem danh sách đăng ký của khóa học

```bash
curl.exe -i http://localhost:5000/api/v1/courses/2/registrations
```

Mã trạng thái dự kiến: 200 OK.

## 2. Tạo đăng ký mới

```bash
curl.exe -i -X POST http://localhost:5000/api/v1/courses/2/registrations -H "Content-Type: application/json" -d "{\"memberId\": 4}"
```

Mã trạng thái dự kiến: 201 Created.

## 3. Xác nhận đăng ký

```bash
curl.exe -i -X PATCH http://localhost:5000/api/v1/registrations/7 -H "Content-Type: application/json" -d "{\"status\": \"confirmed\"}"
```

Mã trạng thái dự kiến: 200 OK.

## 4. Hủy đăng ký

```bash
curl.exe -i -X PATCH http://localhost:5000/api/v1/registrations/7 -H "Content-Type: application/json" -d "{\"status\": \"cancelled\"}"
```

Mã trạng thái dự kiến: 200 OK.