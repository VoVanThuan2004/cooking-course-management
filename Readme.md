# Cooking Course API

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="ASP.NET Core" src="https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img alt="Entity Framework Core" src="https://img.shields.io/badge/EF%20Core-9.0-68217A?style=for-the-badge" />
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-2022-CC2927?style=for-the-badge" />
  <img alt="JWT" src="https://img.shields.io/badge/Auth-JWT%20%2B%20Refresh%20Token-000000?style=for-the-badge" />
  <img alt="Swagger" src="https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=for-the-badge&logo=swagger&logoColor=black" />
</p>

<p align="center">
  Web API quản lý hệ thống khóa học nấu ăn — xây dựng trên nền tảng <b>ASP.NET Core (.NET 9)</b>,
  đi kèm giao diện quản trị tĩnh được phục vụ trực tiếp từ thư mục <code>wwwroot</code>.
</p>

---

<a id="gioi-thieu"></a>

## 1. Giới thiệu

**Cooking Course API** là hệ thống backend phục vụ một nền tảng học nấu ăn trực tuyến. Hệ thống cung cấp đầy đủ các nghiệp vụ từ quản lý khóa học, video bài giảng, công thức nấu ăn, lộ trình học, ghi danh, theo dõi tiến độ học viên cho đến cộng đồng (blog, bình luận, báo cáo nội dung), tin tức và thống kê.

Bên cạnh phần API, dự án còn phục vụ một giao diện tĩnh (Bootstrap 5) thông qua middleware `UseStaticFiles`, giúp chạy thử toàn bộ hệ thống ngay trong cùng một ứng dụng.

**Điểm nổi bật**

- Kiến trúc phân lớp rõ ràng: **Controller → Service → Repository → EF Core**.
- Xác thực hiện đại: **JWT access token** kết hợp **refresh token** lưu trong cookie `HttpOnly`.
- Phân quyền theo vai trò (`Admin` / `User`).
- Tích hợp **Cloudinary** để lưu trữ ảnh và **SMTP** để gửi email.
- Tài liệu API trực quan bằng **Swagger / OpenAPI**.

---

<a id="tinh-nang"></a>

## 2. Tính năng chính

**Xác thực & người dùng**

- Đăng ký, đăng nhập, đăng xuất.
- Cấp lại access token thông qua refresh token.
- Quên mật khẩu, đặt lại mật khẩu qua email, đổi mật khẩu.
- Xem/cập nhật hồ sơ cá nhân, đổi ảnh đại diện (Cloudinary).
- Quản lý người dùng dành cho `Admin`: danh sách, đổi vai trò, khóa/mở khóa tài khoản.

**Khóa học & học tập**

- Quản lý khóa học (CRUD), video bài giảng và công thức đi kèm.
- Ghi danh khóa học và kiểm tra trạng thái ghi danh.
- Lộ trình học (Learning Path) gồm nhiều khóa học.
- Theo dõi tiến độ từng bài học, từng khóa học và toàn lộ trình.

**Cộng đồng**

- Blog: tạo, sửa, xóa, phân trang, like và đếm lượt like.
- Bình luận: bình luận theo blog, like, báo cáo bình luận.
- Báo cáo blog vi phạm.

**Tiện ích**

- Yêu thích công thức nấu ăn.
- Tin tức (news) có phân trang.
- Thống kê: số lượt đăng ký theo tháng, phân bố loại khóa học, doanh thu khóa học.
- Upload ảnh (Cloudinary) và gửi email khôi phục mật khẩu (MailKit).

---

<a id="cong-nghe"></a>

## 3. Công nghệ sử dụng

| Thành phần       | Công nghệ                                    |
| ---------------- | -------------------------------------------- |
| Runtime          | .NET 9 (`net9.0`)                            |
| Web framework    | ASP.NET Core Web API                         |
| ORM              | Entity Framework Core 9                      |
| Cơ sở dữ liệu    | SQL Server 2022                              |
| Xác thực         | JWT Bearer + Refresh Token (HttpOnly Cookie) |
| Lưu trữ ảnh      | Cloudinary                                   |
| Email            | MailKit / MimeKit                            |
| Quản lý cấu hình | DotNetEnv (`.env`) + `appsettings.json`      |
| Tài liệu API     | Swagger / Swashbuckle (OpenAPI)              |
| Giao diện        | Sneat Theme (Bootstrap 5) + JavaScript thuần |
| Container        | Docker Compose (SQL Server)                  |

---

<a id="kien-truc"></a>

## 4. Kiến trúc

Dự án áp dụng mô hình phân lớp, tách biệt rõ trách nhiệm giữa các tầng:

```mermaid
flowchart LR
    A["Client / Frontend"] -->|HTTP + JWT| B["Controllers"]
    B --> C["Services"]
    C --> D["Repositories"]
    D --> E[("SQL Server")]
    C --> F["Cloudinary"]
    C --> G["SMTP Email"]
```

- **Controllers**: tiếp nhận request, kiểm tra đầu vào, trả về response.
- **Services**: xử lý nghiệp vụ, điều phối giữa các repository và dịch vụ ngoài.
- **Repositories**: truy cập dữ liệu qua `AppDbContext`.
- **Models / DTOs**: thực thể CSDL và các đối tượng truyền dữ liệu.
- **Wrappers / Responses**: khuôn response chuẩn (`ApiResponse`, `PagedResult`).
- **Helpers / Configuration / Exceptions**: tiện ích, cấu hình và xử lý lỗi tập trung.

---

<a id="cau-truc"></a>

## 5. Cấu trúc thư mục

```text
cooking-couse-project/
├── Controllers/            # Các API endpoint (Auth, Courses, Blogs, ...)
├── Services/               # Tầng nghiệp vụ
│   └── Interfaces/         # Hợp đồng (interface) của service
├── Repositories/           # Tầng truy cập dữ liệu
│   └── *.cs                # Repository + interface tương ứng
├── Models/
│   ├── Entities/           # Thực thể ánh xạ bảng CSDL
│   └── Responses/          # Model trả về cho client
├── DTOs/                   # Đối tượng truyền dữ liệu (input)
├── Data/
│   └── AppDbContext.cs     # DbContext + cấu hình quan hệ
├── Migrations/             # Lịch sử migration của EF Core
├── Helpers/                # JWT, hashing, hằng số, helper
├── Configuration/          # Lớp cấu hình (CookieProperties, ...)
├── Wrappers/               # PagedResult và các wrapper
├── Exceptions/             # Exception tùy chỉnh + GlobalExceptionHandler
├── wwwroot/                # Giao diện tĩnh (Sneat theme)
├── Program.cs              # Cấu hình DI, middleware, khởi động ứng dụng
├── appsettings.json        # Cấu hình môi trường
├── docker-compose.yml      # SQL Server cho môi trường phát triển
├── database.dbml           # Sơ đồ CSDL (dbdiagram.io)
└── CookingCourseAPI.csproj # Định nghĩa project và package
```

---

<a id="yeu-cau"></a>

## 6. Yêu cầu hệ thống

- **.NET SDK 9.0** trở lên.
- **SQL Server 2022** (cài cục bộ hoặc chạy qua Docker Compose).
- Tài khoản **Cloudinary** (để upload ảnh).
- Một **SMTP server** (ví dụ Gmail với App Password) để gửi email khôi phục mật khẩu.

> Giao diện là HTML/CSS/JS thuần nên **không cần** Node.js hay bước build frontend.

---

<a id="cai-dat"></a>

## 7. Cài đặt & cấu hình

### 7.1. Lấy mã nguồn

```bash
git clone <repository-url>
cd cooking-couse-project
dotnet restore
```

### 7.2. Tạo file `.env`

Tạo file `.env` tại thư mục gốc (file này đã được `.gitignore`, không commit lên Git):

```dotenv
# JWT
Jwt__Key=your-super-secret-key-at-least-32-characters-long
Jwt__Issuer=CookingCourseAPI

# Database
ConnectionStrings__DefaultConnection=Server=localhost,1433;Database=CookingCourse;User Id=sa;Password=YourStrong!Passw0rd;TrustServerCertificate=True;

# Cloudinary
CloudinarySettings__CloudName=your-cloud-name
CloudinarySettings__ApiKey=your-api-key
CloudinarySettings__ApiSecret=your-api-secret

# Email (SMTP)
EmailSettings__SmtpServer=smtp.gmail.com
EmailSettings__SmtpPort=587
EmailSettings__SmtpUser=your-email@gmail.com
EmailSettings__SmtpPassword=your-app-password
EmailSettings__SenderEmail=your-email@gmail.com
EmailSettings__SenderName=Cooking Course

# Docker / SQL Server
AllowedHosts=*
MSSQL_SA_PASSWORD=YourStrong!Passw0rd
MSSQL_PID=Developer
```

> Dấu `__` (hai gạch dưới) tương ứng với ký tự `:` trong cấu hình .NET, ví dụ `Jwt__Key` ↔ `Jwt:Key`.

### 7.3. Bảng cấu hình

| Khóa                                  | Ý nghĩa                                                                           |
| ------------------------------------- | --------------------------------------------------------------------------------- |
| `Jwt:Key`                             | Khóa bí mật ký JWT (nên dài tối thiểu 32 ký tự).                                  |
| `Jwt:Issuer`                          | Nhà phát hành token.                                                              |
| `ConnectionStrings:DefaultConnection` | Chuỗi kết nối SQL Server.                                                         |
| `CloudinarySettings:*`                | Thông tin tài khoản Cloudinary.                                                   |
| `EmailSettings:*`                     | Thông tin SMTP để gửi email.                                                      |
| `Cors:AllowedOrigins`                 | Danh sách origin được phép gọi API (`appsettings.Development.json`).              |
| `RefreshTokenCookie:*`                | Thuộc tính cookie refresh token (name, HttpOnly, Secure, SameSite, Path, Domain). |

---

<a id="chay"></a>

## 8. Chạy dự án

### 8.1. Khởi động SQL Server (Docker)

```bash
docker compose up -d
```

Lệnh này khởi động SQL Server 2022 tại `localhost:1433` với mật khẩu lấy từ biến `MSSQL_SA_PASSWORD`.

### 8.2. Cập nhật cơ sở dữ liệu

```bash
# Cài đặt công cụ EF Core (chỉ cần một lần)
dotnet tool install --global dotnet-ef

# Áp dụng toàn bộ migration
dotnet ef database update
```

### 8.3. Chạy ứng dụng

```bash
dotnet run
```

### 8.4. Đường dẫn truy cập

| Thành phần         | URL                                                     |
| ------------------ | ------------------------------------------------------- |
| API base           | `http://localhost:5043/api`                             |
| Swagger UI         | `http://localhost:5043/swagger`                         |
| Giao diện quản trị | `http://localhost:5043/sneat-1.0.0/mainhtml/index.html` |

---

<a id="database"></a>

## 9. Cơ sở dữ liệu & Migrations

Dự án dùng **Entity Framework Core** với SQL Server. Sơ đồ thực thể có thể xem qua file `database.dbml` (mở bằng [dbdiagram.io](https://dbdiagram.io)).

Các lệnh migration thường dùng:

```bash
# Tạo migration mới
dotnet ef migrations add <TenMigration>
# hoặc trong Package Manager Console
Add-Migration <TenMigration>

# Áp dụng migration vào database
dotnet ef database update
# hoặc
Update-Database

# Liệt kê / xóa migration
dotnet ef migrations list
dotnet ef migrations remove
```

---

<a id="api"></a>

## 10. Danh sách API

Quy ước:

- Tất cả endpoint đều có tiền tố `/api`.
- Cột **Xác thực**: `—` (công khai), `Bearer` (cần đăng nhập), `Admin` (yêu cầu vai trò Admin).

### 10.1. Auth — `/api/auth`

| Method | Endpoint                    | Mô tả                                            | Xác thực |
| ------ | --------------------------- | ------------------------------------------------ | -------- |
| POST   | `/api/auth/register`        | Đăng ký tài khoản                                | —        |
| POST   | `/api/auth/login`           | Đăng nhập, trả access token + set refresh cookie | —        |
| POST   | `/api/auth/forgot-password` | Gửi email khôi phục mật khẩu                     | —        |
| POST   | `/api/auth/reset-password`  | Đặt lại mật khẩu bằng token                      | —        |
| POST   | `/api/auth/change-password` | Đổi mật khẩu                                     | Bearer   |
| POST   | `/api/auth/refresh-token`   | Cấp lại access token từ refresh cookie           | Cookie   |
| POST   | `/api/auth/logout`          | Đăng xuất, xóa refresh token                     | —        |

### 10.2. Users — `/api/users`

| Method | Endpoint                       | Mô tả                                | Xác thực |
| ------ | ------------------------------ | ------------------------------------ | -------- |
| GET    | `/api/users/profile`           | Hồ sơ người dùng hiện tại            | Bearer   |
| PUT    | `/api/users/{userId}`          | Cập nhật hồ sơ (multipart/form-data) | —        |
| GET    | `/api/users/users`             | Danh sách người dùng                 | Admin    |
| PUT    | `/api/users/users/{id}/role`   | Cập nhật vai trò người dùng          | Admin    |
| PUT    | `/api/users/users/{id}/lock`   | Khóa / mở khóa tài khoản             | Admin    |
| GET    | `/api/users/Mycourse/{userId}` | Danh sách khóa học của người dùng    | —        |

### 10.3. Courses — `/api/courses`

| Method | Endpoint                              | Mô tả                                | Xác thực |
| ------ | ------------------------------------- | ------------------------------------ | -------- |
| GET    | `/api/courses`                        | Danh sách khóa học                   | —        |
| GET    | `/api/courses/{id}`                   | Chi tiết khóa học                    | —        |
| POST   | `/api/courses`                        | Tạo khóa học                         | —        |
| PUT    | `/api/courses/{id}`                   | Cập nhật khóa học                    | —        |
| PUT    | `/api/courses/update/{id}`            | Cập nhật khóa học (endpoint bổ sung) | —        |
| DELETE | `/api/courses/{id}`                   | Xóa khóa học                         | —        |
| POST   | `/api/courses/enroll`                 | Ghi danh khóa học                    | —        |
| GET    | `/api/courses/check-enrollment`       | Kiểm tra trạng thái ghi danh         | —        |
| GET    | `/api/courses/{id}/videos`            | Danh sách video của khóa học         | —        |
| GET    | `/api/courses/{videoId}/recipes`      | Công thức của video                  | —        |
| GET    | `/api/courses/{videoId}/with-recipes` | Video kèm công thức                  | —        |

### 10.4. Blogs — `/api/blogs`

| Method | Endpoint                          | Mô tả                        | Xác thực |
| ------ | --------------------------------- | ---------------------------- | -------- |
| GET    | `/api/blogs`                      | Danh sách blog có phân trang | —        |
| GET    | `/api/blogs/{blogId}`             | Chi tiết blog                | —        |
| POST   | `/api/blogs`                      | Tạo blog                     | Bearer   |
| PUT    | `/api/blogs/{blogId}`             | Cập nhật blog                | Bearer   |
| DELETE | `/api/blogs/{blogId}`             | Xóa blog                     | Bearer   |
| POST   | `/api/blogs/like/{blogId}`        | Like / bỏ like blog          | —        |
| GET    | `/api/blogs/{blogId}/likes/count` | Đếm lượt like của blog       | —        |

- `GET /api/blogs` nhận `page`, `pageSize`.
- `POST` và `PUT` dùng `multipart/form-data`, có thể gửi kèm `Image`; `Title`/`Content` bắt buộc khi tạo.
- `POST`/`PUT`/`DELETE` lấy `userId` từ JWT; chỉ tác giả hoặc Admin được sửa/xóa.
- `ImagePublicId` được lưu nội bộ để xóa ảnh Cloudinary, không trả về client.

### 10.5. Comments — `/api/comments`

| Method | Endpoint                      | Mô tả                    | Xác thực |
| ------ | ----------------------------- | ------------------------ | -------- |
| GET    | `/api/comments/blog/{blogId}` | Bình luận theo blog      | —        |
| POST   | `/api/comments`               | Tạo bình luận            | —        |
| POST   | `/api/comments/like`          | Like / bỏ like bình luận | —        |
| POST   | `/api/comments/report`        | Báo cáo bình luận        | —        |

### 10.6. Blog Report — `/api/blogreport`

| Method | Endpoint                   | Mô tả                      | Xác thực |
| ------ | -------------------------- | -------------------------- | -------- |
| POST   | `/api/blogreport`          | Báo cáo blog vi phạm       | Bearer   |
| GET    | `/api/blogreport/{blogId}` | Danh sách báo cáo của blog | Bearer   |

### 10.7. Favorites — `/api/favorites`

| Method | Endpoint                  | Mô tả                         | Xác thực |
| ------ | ------------------------- | ----------------------------- | -------- |
| POST   | `/api/favorites`          | Thêm công thức yêu thích      | —        |
| GET    | `/api/favorites/{userId}` | Danh sách công thức yêu thích | —        |
| DELETE | `/api/favorites`          | Bỏ yêu thích                  | —        |
| GET    | `/api/favorites/status`   | Kiểm tra trạng thái yêu thích | —        |

### 10.8. Learning Paths — `/api/learningpaths`

| Method | Endpoint                  | Mô tả                  | Xác thực |
| ------ | ------------------------- | ---------------------- | -------- |
| GET    | `/api/learningpaths`      | Danh sách lộ trình học | —        |
| GET    | `/api/learningpaths/{id}` | Chi tiết lộ trình học  | —        |
| POST   | `/api/learningpaths`      | Tạo lộ trình học       | —        |
| PUT    | `/api/learningpaths/{id}` | Cập nhật lộ trình học  | —        |
| DELETE | `/api/learningpaths/{id}` | Xóa lộ trình học       | —        |

### 10.9. Progress — `/api/progress`

| Method | Endpoint                                                                    | Mô tả                                | Xác thực |
| ------ | --------------------------------------------------------------------------- | ------------------------------------ | -------- |
| POST   | `/api/progress/courses/{courseId}/course-videos/{courseVideoId}/complete`   | Đánh dấu hoàn thành video khóa học   | Bearer   |
| GET    | `/api/progress/courses/{courseId}`                                          | Tiến độ khóa học của user hiện tại   | Bearer   |
| GET    | `/api/progress/learning-paths/{learningPathId}`                             | Tiến độ lộ trình học của user hiện tại | Bearer   |

`userId` được lấy từ JWT, không truyền trong URL hoặc body. Danh sách video đã hoàn thành nằm trong trường `completedCourseVideoIds` của response tiến độ khóa học.

### 10.10. News — `/api/news`

| Method | Endpoint                | Mô tả                          | Xác thực |
| ------ | ----------------------- | ------------------------------ | -------- |
| GET    | `/api/news?page=&size=` | Danh sách tin tức (phân trang) | —        |
| GET    | `/api/news/{id}`        | Chi tiết tin tức               | —        |
| POST   | `/api/news`             | Tạo tin tức                    | Bearer   |
| PUT    | `/api/news/{id}`        | Cập nhật tin tức               | —        |
| DELETE | `/api/news/{id}`        | Xóa tin tức                    | —        |

### 10.11. Statistics — `/api/statistics`

| Method | Endpoint                                  | Mô tả                      | Xác thực |
| ------ | ----------------------------------------- | -------------------------- | -------- |
| GET    | `/api/statistics/UserRegistrations?year=` | Số lượt đăng ký theo tháng | —        |
| GET    | `/api/statistics/CourseTypes`             | Phân bố loại khóa học      | —        |
| GET    | `/api/statistics/CourseRevenue`           | Doanh thu khóa học         | —        |

---

<a id="xac-thuc"></a>

## 11. Xác thực & phân quyền

Hệ thống dùng mô hình **JWT Access Token + Refresh Token**:

- **Access token** (JWT, ~15 phút) trả về trong body và được client gửi kèm header:
  ```http
  Authorization: Bearer <access_token>
  ```
- **Refresh token** (~7 ngày) được lưu dưới dạng **hash** trong bảng `RefreshToken` và gửi cho client qua **cookie `HttpOnly`**, dùng để cấp lại access token.
- Phân quyền theo vai trò thông qua claim `role` (`Admin`, `User`).

```mermaid
sequenceDiagram
    autonumber
    participant FE as Frontend
    participant API as API
    participant DB as SQL Server
    FE->>API: POST /api/auth/login
    API->>DB: Xác thực người dùng
    DB-->>API: Thông tin người dùng
    API-->>FE: accessToken (JSON) + refreshToken (HttpOnly cookie)
    FE->>API: GET /api/... (Authorization: Bearer accessToken)
    API-->>FE: Dữ liệu
    Note over FE,API: Access token hết hạn
    FE->>API: POST /api/auth/refresh-token (cookie)
    API->>DB: Kiểm tra refresh token hash
    API-->>FE: Access token mới
```

---

<a id="response"></a>

## 12. Định dạng Response

Hầu hết endpoint trả về cấu trúc chuẩn `ApiResponse<T>`:

```json
{
  "success": true,
  "message": "Lấy danh sách tin tức thành công",
  "data": {}
}
```

Danh sách có phân trang sử dụng `PagedResult<T>`:

```json
{
  "success": true,
  "message": "Lấy danh sách tin tức thành công",
  "data": {
    "totalCount": 25,
    "pageIndex": 1,
    "pageSize": 10,
    "data": []
  }
}
```

> Lưu ý: `Program.cs` bật `ReferenceHandler.Preserve` cho JSON, nên các đối tượng có tham chiếu vòng sẽ xuất hiện thêm metadata `$id` / `$values`.

---

<a id="frontend"></a>

## 13. Giao diện (Frontend)

Giao diện được đặt trong `wwwroot/sneat-1.0.0/mainhtml` và phục vụ trực tiếp qua middleware `UseStaticFiles`. Giao diện sử dụng template **Sneat (Bootstrap 5)** kết hợp JavaScript thuần, gọi API bằng `fetch`.

- Trang quản trị: `http://localhost:5043/sneat-1.0.0/mainhtml/index.html`
- Các trang tiêu biểu: đăng nhập, đăng ký, quản lý khóa học, lộ trình học, blog, bản tin, thanh toán, quản lý người dùng.

---

<p align="center">
  <i>Cooking Course API — ASP.NET Core (.NET 9)</i>
</p>
