using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    "Host=localhost;Port=5432;Database=EduHub;Username=postgres;Password=duy223206M@";

var app = builder.Build();

// 1. GET: Xem danh sách đăng ký của khóa học
app.MapGet("/api/v1/courses/{courseId:int}/registrations",
    async (int courseId) =>
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        const string sql = """
        SELECT r.id, r.member_id, r.course_id, r.status,
               m.full_name, c.title
        FROM registrations r
        JOIN members m ON m.id = r.member_id
        JOIN courses c ON c.id = r.course_id
        WHERE r.course_id = @courseId
        ORDER BY r.id;
        """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("courseId", courseId);

        var result = new List<object>();

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new
            {
                id = reader.GetInt32(0),
                memberId = reader.GetInt32(1),
                courseId = reader.GetInt32(2),
                status = reader.GetString(3),
                memberName = reader.GetString(4),
                courseName = reader.GetString(5)
            });
        }

        return Results.Ok(result);
    });

// 2. POST: Tạo đăng ký mới
app.MapPost("/api/v1/courses/{courseId:int}/registrations",
    async Task<IResult> (int courseId, CreateRegistrationRequest request) =>
    {
        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        const string sql = """
        INSERT INTO registrations (member_id, course_id)
        VALUES (@memberId, @courseId)
        RETURNING id, member_id, course_id, status;
        """;

        try
        {
            await using var cmd = new NpgsqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("memberId", request.MemberId);
            cmd.Parameters.AddWithValue("courseId", courseId);

            await using var reader = await cmd.ExecuteReaderAsync();
            await reader.ReadAsync();

            var result = new
            {
                id = reader.GetInt32(0),
                memberId = reader.GetInt32(1),
                courseId = reader.GetInt32(2),
                status = reader.GetString(3)
            };

            return Results.Created(
                $"/api/v1/registrations/{result.id}", result);
        }
        catch (PostgresException ex) when (ex.SqlState == "23505")
        {
            return Results.Problem(
                title: "Conflict",
                statusCode: 409,
                detail: "Thành viên đã đăng ký khóa học này.");
        }
        catch (PostgresException ex) when (ex.SqlState == "23503")
        {
            return Results.Problem(
                title: "Not Found",
                statusCode: 404,
                detail: "Không tìm thấy thành viên hoặc khóa học.");
        }
    });

// 3. PATCH: Xác nhận hoặc hủy đăng ký
app.MapPatch("/api/v1/registrations/{id:int}",
    async Task<IResult> (int id, UpdateStatusRequest request) =>
    {
        if (request.Status != "confirmed" &&
            request.Status != "cancelled")
        {
            return Results.BadRequest(new
            {
                message = "Trạng thái chỉ được là confirmed hoặc cancelled."
            });
        }

        await using var conn = new NpgsqlConnection(connectionString);
        await conn.OpenAsync();

        const string sql = """
        UPDATE registrations
        SET status = @status
        WHERE id = @id
        RETURNING id, member_id, course_id, status;
        """;

        await using var cmd = new NpgsqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("status", request.Status);
        cmd.Parameters.AddWithValue("id", id);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return Results.NotFound(new
            {
                message = "Không tìm thấy đăng ký."
            });
        }

        var result = new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            courseId = reader.GetInt32(2),
            status = reader.GetString(3)
        };

        return Results.Ok(result);
    });

app.Run("http://localhost:5000");

record CreateRegistrationRequest(int MemberId);
record UpdateStatusRequest(string Status);