# Blog API - Setup Instructions

## 📋 Prerequisites
- .NET 10 SDK
- SQL Server (local or instance)
- Visual Studio 2026 or VS Code

## 🚀 Getting Started

### 1. Update Connection String
Edit `appsettings.json` and update the connection string if needed:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BlogDb;Trusted_Connection=true;"
}
```

### 2. Update JWT Secret
**IMPORTANT:** Change the JWT secret in `appsettings.json` to a secure random string:
```json
"JwtSettings": {
  "Secret": "your-very-long-and-secure-secret-key-min-32-chars",
  "Issuer": "BlogApi",
  "Audience": "BlogApiUsers",
  "ExpirationMinutes": 60
}
```

### 3. Install NuGet Packages
```powershell
dotnet restore
```

### 4. Create Database and Migrations
```powershell
# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

### 5. Run the Application
```powershell
dotnet run
```

The API will be available at: `https://localhost:7000`
Swagger UI: `https://localhost:7000/swagger`

## 📚 API Endpoints

### Authentication
- `POST /api/auth/register` - Register new user
- `POST /api/auth/login` - Login and get JWT token

### User
- `GET /api/user/profile` - Get current user profile (requires auth)

### Posts
- `GET /api/posts` - Get all posts with pagination/search/sort
- `GET /api/posts/{id}` - Get post by ID
- `POST /api/posts` - Create new post (requires auth)
- `PUT /api/posts/{id}` - Update post (owner only)
- `DELETE /api/posts/{id}` - Delete post (owner only)

### Comments
- `GET /api/posts/{postId}/comments` - Get all comments for a post
- `POST /api/posts/{postId}/comments` - Add comment (requires auth)
- `DELETE /api/posts/{postId}/comments/{commentId}` - Delete comment (owner only)

## 🔐 Authentication
1. Register: `POST /api/auth/register`
   ```json
   {
     "username": "john_doe",
     "email": "john@example.com",
     "password": "SecurePass123"
   }
   ```

2. Login: `POST /api/auth/login`
   ```json
   {
     "username": "john_doe",
     "password": "SecurePass123"
   }
   ```

3. Use the returned JWT token in the Authorization header:
   ```
   Authorization: Bearer {token}
   ```

## 📊 Project Structure
```
WebApplication1/
├── Controllers/        # API endpoints
├── Services/          # Business logic
├── Repositories/      # Data access
├── Models/            # Entity models
├── DTOs/              # Data transfer objects
├── Data/              # DbContext
├── Middleware/        # Custom middleware
├── Helpers/           # Utilities (JWT, Pagination, etc.)
└── Program.cs         # Configuration
```

## 🏗️ Architecture
- **Layered Architecture**: Controller → Service → Repository → Database
- **SOLID Principles**: Dependency injection, Single responsibility
- **Async/Await**: All operations are async
- **DTO Mapping**: Entities never exposed in responses
- **Security**: BCrypt password hashing, JWT authentication
- **Error Handling**: Global exception middleware

## 🧪 Testing
You can test the API using:
- Swagger UI (built-in)
- Postman
- curl
- VS Code REST Client

Example with curl:
```bash
# Register
curl -X POST https://localhost:7000/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{"username":"test","email":"test@test.com","password":"Password123"}'

# Login
curl -X POST https://localhost:7000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"test","password":"Password123"}'

# Create post (replace TOKEN with actual JWT)
curl -X POST https://localhost:7000/api/posts \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer TOKEN" \
  -d '{"title":"My First Post","content":"This is amazing!"}'
```

## 🐳 Docker (Optional - MySQL)
If you want to use Docker with MySQL instead of SQL Server:

1. Update `appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=blog_db;User=root;Password=root123;"
}
```

2. Add to `WebApplication1.csproj`:
```xml
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="10.0.0" />
```

3. Update `Program.cs` DbContext registration to use MySQL

4. Run MySQL container:
```bash
docker run --name mysql-blog -e MYSQL_ROOT_PASSWORD=root123 -p 3306:3306 -d mysql:latest
```

## ✅ Features Implemented
- ✅ User Registration & Login
- ✅ JWT Authentication
- ✅ Blog Post CRUD
- ✅ Comments on Posts
- ✅ Pagination with customizable page size
- ✅ Search by post title
- ✅ Sorting (latest/oldest)
- ✅ Owner-only operations (update/delete)
- ✅ Global exception handling
- ✅ Swagger documentation
- ✅ Async operations throughout
- ✅ DTO mapping
- ✅ BCrypt password hashing

## 📝 Notes
- All timestamps are in UTC
- Passwords are hashed using BCrypt
- JWT tokens expire after 60 minutes (configurable)
- Database cascades on delete for referential integrity
- Usernames and emails are unique
