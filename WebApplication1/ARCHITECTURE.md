# Blog API - Architecture & Design Documentation

## 🏗️ System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                      HTTP/HTTPS Requests                        │
│                        (from Clients)                           │
└────────────────────────────┬────────────────────────────────────┘
                             ↓
┌─────────────────────────────────────────────────────────────────┐
│                    ASP.NET Core Web API                         │
│                    (Program.cs Configuration)                   │
│ ┌───────────────────────────────────────────────────────────┐  │
│ │  Authentication & Authorization Middleware               │  │
│ │  - JWT Bearer Token Validation                           │  │
│ │  - Claims-based Authorization                           │  │
│ └────────────────────┬────────────────────────────────────┘  │
│                      ↓                                        │
│ ┌───────────────────────────────────────────────────────────┐  │
│ │               API Controllers Layer                        │  │
│ │  ┌─────────────┬──────────────┬──────────────────────┐   │  │
│ │  │   Auth      │    User      │     Posts     │Comments│   │  │
│ │  │  Controller │  Controller  │  Controller   │ Ctrl  │   │  │
│ │  └─────────────┴──────────────┴──────────────────────┘   │  │
│ └────────────────────┬────────────────────────────────────┘  │
│                      ↓                                        │
│ ┌───────────────────────────────────────────────────────────┐  │
│ │               Services Layer (Business Logic)             │  │
│ │  ┌─────────────┬──────────────┬──────────────────────┐   │  │
│ │  │   Auth      │    User      │     Posts   │Comments│   │  │
│ │  │  Service    │  Service     │  Service    │Service │   │  │
│ │  └─────────────┴──────────────┴──────────────────────┘   │  │
│ │  - Business Logic                                         │  │
│ │  - Validation                                             │  │
│ │  - Authorization Checks                                   │  │
│ │  - DTO Mapping                                            │  │
│ └────────────────────┬────────────────────────────────────┘  │
│                      ↓                                        │
│ ┌───────────────────────────────────────────────────────────┐  │
│ │             Repository Layer (Data Access)               │  │
│ │  ┌─────────────┬──────────────┬──────────────────────┐   │  │
│ │  │    User     │    Posts     │    Comments          │   │  │
│ │  │ Repository  │  Repository  │   Repository         │   │  │
│ │  └─────────────┴──────────────┴──────────────────────┘   │  │
│ │  - Database Queries                                       │  │
│ │  - Entity Operations                                      │  │
│ │  - Pagination Logic                                       │  │
│ └────────────────────┬────────────────────────────────────┘  │
│                      ↓                                        │
│ ┌───────────────────────────────────────────────────────────┐  │
│ │         Entity Framework Core (ORM)                       │  │
│ │           DbContext: BlogDbContext                        │  │
│ │  - Entity Mapping                                         │  │
│ │  - Relationship Configuration                             │  │
│ │  - Database Migrations                                    │  │
│ └────────────────────┬────────────────────────────────────┘  │
└─────────────────────┼─────────────────────────────────────────┘
                      ↓
        ┌─────────────────────────────────┐
        │      SQL Server Database        │
        │  ┌───────────────────────────┐  │
        │  │  Users     Posts Comments │  │
        │  │  (Tables with Indexes)    │  │
        │  └───────────────────────────┘  │
        └─────────────────────────────────┘
```

---

## 📋 Layer Details

### 1. Controller Layer
**Responsibility:** Handle HTTP requests and responses
- Route HTTP requests to appropriate actions
- Parse query parameters and request bodies
- Validate user authentication
- Return appropriate HTTP status codes
- Map responses to DTOs

**Files:**
- `AuthController.cs` - Register, Login
- `UserController.cs` - User profile
- `PostsController.cs` - Post CRUD
- `CommentsController.cs` - Comment operations

---

### 2. Service Layer
**Responsibility:** Business logic and orchestration
- Implement business rules
- Call repositories for data access
- Perform authorization checks
- Map entities to DTOs
- Handle validation
- Coordinate operations

**Files:**
- `AuthService.cs` - Authentication logic
- `UserService.cs` - User management
- `PostService.cs` - Post business logic
- `CommentService.cs` - Comment operations

**Key Methods:**
```
AuthService:
  - RegisterAsync(request) → AuthResponse
  - LoginAsync(request) → AuthResponse

PostService:
  - GetByIdAsync(id) → PostDto
  - CreateAsync(userId, request) → PostDto
  - UpdateAsync(id, userId, request) → PostDto
  - DeleteAsync(id, userId) → bool
  - GetAllAsync(page, pageSize, search, sort) → PaginatedResponse

CommentService:
  - AddCommentAsync(postId, userId, request) → CommentDto
  - DeleteCommentAsync(id, userId) → bool
  - GetPostCommentsAsync(postId) → ICollection<CommentDto>
```

---

### 3. Repository Layer
**Responsibility:** Data access abstraction
- Execute database queries
- Handle LINQ operations
- Apply filters and sorting
- Manage entity state
- Return domain objects

**Files:**
- `UserRepository.cs` - User data access
- `PostRepository.cs` - Post data access
- `CommentRepository.cs` - Comment data access

**Key Methods:**
```
UserRepository:
  - GetByIdAsync(id) → User
  - GetByUsernameAsync(username) → User
  - GetByEmailAsync(email) → User
  - CreateAsync(user) → User
  - UsernameExistsAsync(username) → bool
  - EmailExistsAsync(email) → bool

PostRepository:
  - GetByIdAsync(id) → Post
  - CreateAsync(post) → Post
  - UpdateAsync(post) → Post
  - DeleteAsync(id) → bool
  - GetAllAsync(page, size, search, sort) → PaginatedResponse<Post>
  - GetByUserIdAsync(userId) → ICollection<Post>
```

---

### 4. Model Layer
**Responsibility:** Domain entities
- Represent database tables
- Define relationships
- Store business data

**Files:**
- `User.cs` - User entity
- `Post.cs` - Post entity
- `Comment.cs` - Comment entity

**Relationships:**
```
User:
  - Id (PK)
  - Username (UNIQUE)
  - Email (UNIQUE)
  - PasswordHash
  - CreatedAt
  - Posts (Navigation → Post 1:N)
  - Comments (Navigation → Comment 1:N)

Post:
  - Id (PK)
  - Title
  - Content
  - CreatedAt
  - UpdatedAt
  - UserId (FK)
  - User (Navigation → User N:1)
  - Comments (Navigation → Comment 1:N)

Comment:
  - Id (PK)
  - Content
  - CreatedAt
  - UpdatedAt
  - PostId (FK)
  - Post (Navigation → Post N:1)
  - UserId (FK)
  - User (Navigation → User N:1)
```

---

### 5. DTO Layer
**Responsibility:** Data transfer between layers
- Never expose entities directly
- Control what data is returned
- Validate incoming data
- Transform objects for API responses

**Files:**
- `Auth/AuthDtos.cs` - Register, Login, Response
- `User/UserDtos.cs` - User profile
- `Post/PostDtos.cs` - Post operations
- `Comment/CommentDtos.cs` - Comment operations

**Pattern:**
```csharp
// Request DTOs
RegisterRequest → AuthService → User Entity
CreatePostRequest → PostService → Post Entity

// Response DTOs  
Post Entity → PostDto → HTTP Response
Comment Entity → CommentDto → HTTP Response
```

---

### 6. Data Access Layer (DbContext)
**Responsibility:** ORM configuration

**File:** `Data/BlogDbContext.cs`

**Features:**
- Entity mapping configuration
- Relationship configuration
- Cascade delete rules
- Unique constraints
- Fluent API configuration

---

### 7. Helper & Utility Layer
**Responsibility:** Cross-cutting concerns

**Files:**
- `JwtHelper.cs` - JWT token generation
- `ClaimsHelper.cs` - Extract claims from token
- `PaginationHelper.cs` - Pagination logic

---

## 🔄 Request Flow Diagram

```
┌──────────────────────────────────────────────────────────┐
│  Client Request (HTTP POST /api/posts)                   │
│  {title: "My Post", content: "Content"}                 │
│  Authorization: Bearer {JWT_TOKEN}                       │
└──────────────────┬───────────────────────────────────────┘
                   ↓
        ┌──────────────────────────┐
        │  Middleware Layer        │
        │  - JWT Validation        │
        │  - Token Parsing         │
        │  - Claims Extraction     │
        └──────────────┬───────────┘
                       ↓
        ┌──────────────────────────────────┐
        │  PostsController.Create()        │
        │  - Parse request body            │
        │  - Extract user ID from claims   │
        │  - Call PostService.CreateAsync()│
        └──────────────┬───────────────────┘
                       ↓
        ┌─────────────────────────────────────────┐
        │  PostService.CreateAsync()              │
        │  - Validate input                       │
        │  - Check authorization                  │
        │  - Create Post entity                   │
        │  - Call PostRepository.CreateAsync()    │
        │  - Map Post → PostDto                   │
        │  - Return PostDto                       │
        └──────────────┬────────────────────────────┘
                       ↓
        ┌──────────────────────────────────┐
        │  PostRepository.CreateAsync()    │
        │  - Add entity to DbSet           │
        │  - SaveChangesAsync()            │
        │  - Return entity                 │
        └──────────────┬───────────────────┘
                       ↓
        ┌──────────────────────────────────┐
        │  Entity Framework Core           │
        │  - Generate INSERT SQL           │
        │  - Execute command               │
        │  - Return identity               │
        └──────────────┬───────────────────┘
                       ↓
        ┌──────────────────────────────────┐
        │  SQL Server Database             │
        │  INSERT INTO Posts ...           │
        │  VALUES (...)                    │
        └──────────────┬───────────────────┘
                       ↓
        ┌──────────────────────────────────────┐
        │  Response (HTTP 201 Created)         │
        │  {                                   │
        │    id: 5,                            │
        │    title: "My Post",                 │
        │    content: "Content",               │
        │    createdAt: "2024-01-20T...",      │
        │    userId: 1,                        │
        │    username: "john_doe"              │
        │  }                                   │
        └──────────────────────────────────────┘
```

---

## 🔐 Authentication Flow

```
┌─────────────────────────────────────────────────────────┐
│  1. User Registration Request                           │
│     POST /api/auth/register                            │
│     {username, email, password}                        │
└────────────────┬────────────────────────────────────────┘
                 ↓
        ┌─────────────────────────────────┐
        │  AuthService.RegisterAsync()    │
        │  - Validate input               │
        │  - Check duplicate username     │
        │  - Hash password with BCrypt    │
        │  - Create User entity           │
        │  - Save to database             │
        └────────────┬────────────────────┘
                     ↓
        ┌───────────────────────────────────────┐
        │  Generate JWT Token                   │
        │  - Create claims (userId, username)   │
        │  - Sign with secret key               │
        │  - Set expiration                     │
        └────────────┬────────────────────────┘
                     ↓
        ┌────────────────────────────────────────────┐
        │  Response (HTTP 200 OK)                    │
        │  {                                         │
        │    userId: 1,                              │
        │    username: "user",                       │
        │    token: "eyJhbGciOiJIUzI1NiI..."        │
        │  }                                         │
        └────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│  2. User Login Request                                  │
│     POST /api/auth/login                              │
│     {username, password}                              │
└────────────────┬────────────────────────────────────────┘
                 ↓
        ┌────────────────────────────────┐
        │  AuthService.LoginAsync()      │
        │  - Find user by username       │
        │  - Verify password with BCrypt │
        │  - If valid, generate JWT      │
        │  - Return token                │
        └────────────┬────────────────────┘
                     ↓
        ┌────────────────────────────────────────────┐
        │  Response (HTTP 200 OK)                    │
        │  {                                         │
        │    userId: 1,                              │
        │    username: "user",                       │
        │    token: "eyJhbGciOiJIUzI1NiI..."        │
        │  }                                         │
        └────────────────────────────────────────────┘

┌─────────────────────────────────────────────────────────┐
│  3. Authenticated Request with Token                    │
│     GET /api/user/profile                             │
│     Authorization: Bearer {token}                      │
└────────────────┬────────────────────────────────────────┘
                 ↓
        ┌────────────────────────────────┐
        │  JWT Validation Middleware     │
        │  - Extract token from header   │
        │  - Verify signature            │
        │  - Check expiration            │
        │  - Extract claims              │
        └────────────┬────────────────────┘
                     ↓
        ┌───────────────────────────────────┐
        │  Request continues with claims    │
        │  ClaimsHelper.GetUserId(User)     │
        │  Gets userId from claims         │
        └────────────┬──────────────────────┘
                     ↓
        ┌────────────────────────────────────────────┐
        │  Response with authenticated data          │
        └────────────────────────────────────────────┘
```

---

## 📊 Database Relationship Diagram

```
┌──────────────────┐
│      Users       │
├──────────────────┤
│ Id (PK)          │
│ Username (UQ)    │
│ Email (UQ)       │
│ PasswordHash     │
│ CreatedAt        │
└────────┬─────────┘
         │ 1:N
         ├─────────────────┐
         │                 │
         ↓ 1:N             ↓ 1:N
┌─────────────────┐  ┌──────────────────┐
│     Posts       │  │    Comments      │
├─────────────────┤  ├──────────────────┤
│ Id (PK)         │  │ Id (PK)          │
│ Title           │  │ Content          │
│ Content         │  │ CreatedAt        │
│ CreatedAt       │  │ UpdatedAt        │
│ UpdatedAt       │  │ PostId (FK)      │
│ UserId (FK) ────┼──→ UserId (FK)      │
└────────┬────────┘  └──────────────────┘
         │
         │ 1:N
         ↓
    (Comments on Post)
```

---

## 🔄 Data Flow Examples

### Create Post Flow
```
Request with JWT Token
    ↓
PostsController.Create()
    ↓
PostService.CreateAsync()
    ├─ Validate input
    ├─ Check user exists
    ├─ Create Post entity
    └─ Call PostRepository.CreateAsync()
        ↓
    PostRepository.CreateAsync()
        ├─ Add to DbSet
        ├─ SaveChangesAsync()
        └─ Return Post
    ↓
PostService maps Post → PostDto
    ↓
PostsController returns PostDto (HTTP 201)
    ↓
Client receives response
```

### Get Posts with Pagination
```
GET /api/posts?page=1&pageSize=10&search=tutorial
    ↓
PostsController.GetAll()
    ↓
PostService.GetAllAsync()
    ├─ Validate pagination params
    ├─ Call PostRepository.GetAllAsync()
    └─ Map Post[] → PostDto[]
        ↓
    PostRepository.GetAllAsync()
        ├─ Build query
        ├─ Apply search filter
        ├─ Apply sort
        ├─ Count total
        ├─ Apply pagination (Skip/Take)
        └─ Return PaginatedResponse<Post>
    ↓
PostService returns PaginatedResponse<PostDto>
    ↓
PostsController returns response (HTTP 200)
    ↓
Client receives paginated results
```

---

## 🛡️ Security Architecture

```
┌────────────────────────────────────────────┐
│           Client                           │
└──────────────────┬─────────────────────────┘
                   │
                   ├─ HTTPS/TLS ──→ Encrypted Connection
                   │
                   ↓
┌────────────────────────────────────────────┐
│      Middleware Security Layer             │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  JWT Bearer Authentication           │  │
│  │  - Validate token signature          │  │
│  │  - Check expiration                  │  │
│  │  - Extract user claims               │  │
│  └──────────────────────────────────────┘  │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Authorization Checks                │  │
│  │  - Verify [Authorize] attribute      │  │
│  │  - Extract userId from claims        │  │
│  └──────────────────────────────────────┘  │
└────────────────┬─────────────────────────┘
                 │
                 ↓
┌────────────────────────────────────────────┐
│      Service Layer Security                │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Owner Validation                    │  │
│  │  - Check userId matches resource     │  │
│  │  - Prevent unauthorized modification │  │
│  └──────────────────────────────────────┘  │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Input Validation                    │  │
│  │  - Check required fields             │  │
│  │  - Validate data types               │  │
│  │  - Prevent injection attacks         │  │
│  └──────────────────────────────────────┘  │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Business Rule Enforcement           │  │
│  │  - Password requirements             │  │
│  │  - Email validation                  │  │
│  │  - Content restrictions              │  │
│  └──────────────────────────────────────┘  │
└────────────────┬─────────────────────────┘
                 │
                 ↓
┌────────────────────────────────────────────┐
│      Data Access Layer Security            │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Password Hashing                    │  │
│  │  - BCrypt with salt                  │  │
│  │  - Never stored plaintext            │  │
│  │  - Verified on login                 │  │
│  └──────────────────────────────────────┘  │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Parameterized Queries               │  │
│  │  - EF Core handles SQL injection     │  │
│  │  - No string concatenation           │  │
│  └──────────────────────────────────────┘  │
│                                            │
│  ┌──────────────────────────────────────┐  │
│  │  Referential Integrity               │  │
│  │  - Foreign key constraints           │  │
│  │  - Cascade delete rules              │  │
│  │  - Unique constraints                │  │
│  └──────────────────────────────────────┘  │
└────────────────┬─────────────────────────┘
                 │
                 ↓
┌────────────────────────────────────────────┐
│      SQL Server Database                   │
│      - Encrypted connection string         │
│      - Secure authentication               │
│      - Data encryption at rest (optional)  │
└────────────────────────────────────────────┘
```

---

## ✨ Key Architectural Decisions

### 1. **Layered Architecture**
✅ Separation of concerns
✅ Testability
✅ Maintainability
✅ Scalability

### 2. **Repository Pattern**
✅ Data access abstraction
✅ Easy to mock for testing
✅ Database independence
✅ Single responsibility

### 3. **Service Layer**
✅ Business logic centralization
✅ Reusable business rules
✅ Authorization enforcement
✅ Transaction management

### 4. **DTO Pattern**
✅ API surface control
✅ Entity protection
✅ Response shaping
✅ Versioning support

### 5. **Dependency Injection**
✅ Loose coupling
✅ Testability
✅ Flexibility
✅ Configuration management

### 6. **Async/Await**
✅ Improved performance
✅ Better resource utilization
✅ Scalability
✅ Responsive API

---

## 🎯 Design Principles Applied

| Principle | Implementation |
|-----------|---|
| **SOLID** | Each class has single responsibility |
| **DRY** | Shared logic in helpers and services |
| **KISS** | Simple, clear code structure |
| **YAGNI** | Only implemented required features |
| **Clean Code** | Meaningful names, proper structure |
| **Security First** | JWT, BCrypt, validation everywhere |
| **Async First** | All operations are async |
| **Error Handling** | Global middleware exception handling |

