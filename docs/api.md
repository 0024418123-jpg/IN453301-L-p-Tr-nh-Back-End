# Thiết kế REST API - EduHub

## 1. Bảng thiết kế API

| Chức năng | Method | URI | Mã thành công | Mã lỗi |
|---|---|---|---|---|
| Xem danh sách đăng ký của một khóa học | GET | /api/v1/courses/{courseId}/registrations | 200 OK | 404 Not Found |
| Tạo đăng ký | POST | /api/v1/courses/{courseId}/registrations | 201 Created | 400 Bad Request, 404 Not Found, 409 Conflict |
| Xác nhận đăng ký | PATCH | /api/v1/registrations/{id} | 200 OK | 400 Bad Request, 404 Not Found, 409 Conflict |
| Hủy đăng ký | PATCH | /api/v1/registrations/{id} | 200 OK | 400 Bad Request, 404 Not Found, 409 Conflict |

## 2. JSON mẫu cho chức năng tạo đăng ký

### 2.1. Request

POST /api/v1/courses/2/registrations

```json
{
  "memberId": 3
}
```

### 2.2. Response thành công

HTTP 201 Created

```json
{
  "id": 7,
  "memberId": 3,
  "courseId": 2,
  "status": "pending"
}
```

### 2.3. Response lỗi khi trùng đăng ký

HTTP 409 Conflict

Content-Type: application/problem+json

```json
{
  "type": "about:blank",
  "title": "Conflict",
  "status": 409,
  "detail": "Thành viên đã đăng ký khóa học này."
}
```

## 3. Cập nhật trạng thái đăng ký

### Xác nhận đăng ký

PATCH /api/v1/registrations/7

```json
{
  "status": "confirmed"
}
```

### Hủy đăng ký

PATCH /api/v1/registrations/7

```json
{
  "status": "cancelled"
}
```