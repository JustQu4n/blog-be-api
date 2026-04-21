# Blog API - Complete Documentation

## 📡 API Endpoints Reference

### Authentication Endpoints

#### Register
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePass123"
}

Response 200 OK:
{
  "userId": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "john_doe",
  "password": "SecurePass123"
}

Response 200 OK:
{
  "userId": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

### User Endpoints

#### Get Current User Profile
```http
GET /api/user/profile
Authorization: Bearer {token}

Response 200 OK:
{
  "id": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "createdAt": "2024-01-15T10:30:00Z",
  "postCount": 5
}
```

### Post Endpoints

#### Get All Posts (with Pagination, Search, Sort)
```http
GET /api/posts?page=1&pageSize=10&search=tutorial&sortBy=latest
Authorization: Bearer {token} (optional)

Query Parameters:
- page: Page number (default: 1)
- pageSize: Items per page (default: 10, max: 100)
- search: Search by title keyword (optional)
- sortBy: "latest" or "oldest" (default: "latest")

Response 200 OK:
{
  "data": [
    {
      "id": 1,
      "title": "My First Tutorial",
      "content": "Learn how to...",
      "createdAt": "2024-01-15T10:30:00Z",
      "updatedAt": null,
      "userId": 1,
      "username": "john_doe",
      "commentCount": 3
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3,
  "hasNextPage": true,
  "hasPreviousPage": false
}
```

#### Get Single Post
```http
GET /api/posts/1
Authorization: Bearer {token} (optional)

Response 200 OK:
{
  "id": 1,
  "title": "My First Post",
  "content": "This is my first blog post content...",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": null,
  "userId": 1,
  "username": "john_doe",
  "commentCount": 2
}

Response 404 Not Found:
{
  "message": "Post not found"
}
```

#### Create Post
```http
POST /api/posts
Authorization: Bearer {token} (required)
Content-Type: application/json

{
  "title": "My New Post",
  "content": "This is the content of my new post..."
}

Response 201 Created:
{
  "id": 5,
  "title": "My New Post",
  "content": "This is the content of my new post...",
  "createdAt": "2024-01-20T14:25:00Z",
  "updatedAt": null,
  "userId": 1,
  "username": "john_doe",
  "commentCount": 0
}

Response 400 Bad Request:
{
  "message": "Title is required"
}

Response 401 Unauthorized:
{
  "message": "Unauthorized"
}
```

#### Update Post
```http
PUT /api/posts/1
Authorization: Bearer {token} (required)
Content-Type: application/json

{
  "title": "Updated Post Title",
  "content": "Updated content here..."
}

Response 200 OK:
{
  "id": 1,
  "title": "Updated Post Title",
  "content": "Updated content here...",
  "createdAt": "2024-01-15T10:30:00Z",
  "updatedAt": "2024-01-20T15:45:00Z",
  "userId": 1,
  "username": "john_doe",
  "commentCount": 2
}

Response 403 Forbidden:
{
  "message": "You can only edit your own posts"
}

Response 404 Not Found:
{
  "message": "Post not found"
}
```

#### Delete Post
```http
DELETE /api/posts/1
Authorization: Bearer {token} (required)

Response 204 No Content

Response 403 Forbidden:
{
  "message": "You can only delete your own posts"
}

Response 404 Not Found:
{
  "message": "Post not found"
}
```

### Comment Endpoints

#### Get All Comments for a Post
```http
GET /api/posts/1/comments
Authorization: Bearer {token} (optional)

Response 200 OK:
[
  {
    "id": 1,
    "content": "Great post!",
    "createdAt": "2024-01-16T11:20:00Z",
    "updatedAt": null,
    "userId": 2,
    "username": "jane_doe",
    "postId": 1
  },
  {
    "id": 2,
    "content": "Thanks for sharing!",
    "createdAt": "2024-01-17T09:15:00Z",
    "updatedAt": null,
    "userId": 3,
    "username": "bob_smith",
    "postId": 1
  }
]

Response 404 Not Found:
{
  "message": "Post not found"
}
```

#### Add Comment to Post
```http
POST /api/posts/1/comments
Authorization: Bearer {token} (required)
Content-Type: application/json

{
  "content": "This is a great post!"
}

Response 201 Created:
{
  "id": 5,
  "content": "This is a great post!",
  "createdAt": "2024-01-20T16:30:00Z",
  "updatedAt": null,
  "userId": 1,
  "username": "john_doe",
  "postId": 1
}

Response 400 Bad Request:
{
  "message": "Content is required"
}

Response 404 Not Found:
{
  "message": "Post not found"
}
```

#### Delete Comment
```http
DELETE /api/posts/1/comments/5
Authorization: Bearer {token} (required)

Response 204 No Content

Response 403 Forbidden:
{
  "message": "You can only delete your own comments"
}

Response 404 Not Found:
{
  "message": "Comment not found"
}
```
