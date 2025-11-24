# API Endpoints Documentation

## Overview

This document provides comprehensive documentation for all API endpoints. The API uses JWT token-based authentication for protected endpoints and follows RESTful conventions with standardized HTTP status codes and RFC 7807 problem details for error responses.

## Base URL

- **Development**: `http://localhost:5241` or `https://localhost:7204`
- **API Path Prefix**: `/api`

## Authentication

Most endpoints require JWT authentication via the `Authorization: Bearer <token>` header. Obtain tokens through the `/api/auth/login` endpoint.

---

## Authentication Endpoints (`/api/auth`)

### Register User

Create a new user account.

**Endpoint**: `POST /api/auth/register`

**Authentication**: Not required

**Request Body**:
```json
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

**Validation Rules**:
- `Username`: Required, 3-50 characters, must be unique
- `Email`: Required, valid email format
- `Password`: Required, minimum 8 characters, must contain uppercase, lowercase, numbers, and special characters
- `ConfirmPassword`: Must match Password

**Success Response** (201 Created):
```json
{
  "id": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "createdAt": "2025-11-21T10:00:00Z"
}
```

**Error Responses**:

- **400 Bad Request** - Validation Errors:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Please check the errors property for details.",
  "errors": {
    "Username": ["Username must be between 3 and 50 characters."],
    "Email": ["Email must be a valid email address."],
    "Password": ["Password must contain uppercase, lowercase, numbers, and special characters."]
  }
}
```

---

### Login

Authenticate a user and receive a JWT token.

**Endpoint**: `POST /api/auth/login`

**Authentication**: Not required

**Request Body**:
```json
{
  "username": "john_doe",
  "password": "SecurePassword123!"
}
```

**Success Response** (200 OK):
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "userId": 1,
  "username": "john_doe",
  "expiresIn": 3600
}
```

**Error Responses**:

- **401 Unauthorized** - Invalid credentials:
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid username or password."
}
```

---

### Get Current User

Retrieve information about the authenticated user.

**Endpoint**: `GET /api/auth/me`

**Authentication**: Required (Bearer token)

**Headers**:
```
Authorization: Bearer <jwt_token>
```

**Success Response** (200 OK):
```json
{
  "id": 1,
  "username": "john_doe",
  "email": "john@example.com",
  "createdAt": "2025-11-21T10:00:00Z"
}
```

**Error Responses**:

- **401 Unauthorized** - Missing or invalid token:
```json
{
  "type": "https://tools.ietf.org/html/rfc7235#section-3.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Authorization token is missing or invalid."
}
```

- **404 Not Found** - User not found:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "User not found."
}
```

---

## PoC Management Endpoints (`/api/pocs`)

All PoC endpoints require JWT authentication. Users can only access and modify their own PoCs.

### Create PoC

Create a new Proof of Concept design.

**Endpoint**: `POST /api/pocs`

**Authentication**: Required (Bearer token)

**Request Body**:
```json
{
  "title": "My Landing Page",
  "description": "A sample landing page design",
  "content": "{\"root\":{\"props\":{\"children\":[]}}}"
}
```

**Request Fields**:
- `title` (string, required): 1-255 characters
- `description` (string, optional): Up to 1000 characters
- `content` (string, required): Valid JSON serialized Puck editor design

**Success Response** (201 Created):
```json
{
  "id": 1,
  "title": "My Landing Page",
  "description": "A sample landing page design",
  "createdAt": "2025-11-24T10:00:00Z"
}
```

**Error Responses**:

- **400 Bad Request** - Validation errors
- **401 Unauthorized** - Missing authentication
- **404 Not Found** - User not found

---

### Get PoC by ID

Retrieve detailed information about a specific PoC.

**Endpoint**: `GET /api/pocs/{id}`

**Authentication**: Required (Bearer token)

**Path Parameters**:
- `id` (integer, required): PoC ID

**Success Response** (200 OK):
```json
{
  "id": 1,
  "title": "My Landing Page",
  "description": "A sample landing page design",
  "content": "{\"root\":{\"props\":{\"children\":[]}}}",
  "createdAt": "2025-11-24T10:00:00Z",
  "updatedAt": "2025-11-24T10:00:00Z"
}
```

**Error Responses**:

- **401 Unauthorized** - Missing authentication
- **403 Forbidden** - PoC owned by another user:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
  "title": "Forbidden",
  "status": 403,
  "detail": "You do not have permission to access this PoC."
}
```

- **404 Not Found** - PoC does not exist

---

### List User's PoCs

Retrieve a paginated list of all PoCs owned by the authenticated user.

**Endpoint**: `GET /api/pocs`

**Authentication**: Required (Bearer token)

**Query Parameters**:
- `pageNumber` (integer, optional): Page number, 1-based. Default: 1
- `pageSize` (integer, optional): Items per page (1-50). Default: 10

**Example Request**:
```
GET /api/pocs?pageNumber=1&pageSize=10
Authorization: Bearer <jwt_token>
```

**Success Response** (200 OK):
```json
{
  "poCs": [
    {
      "id": 1,
      "title": "My Landing Page",
      "description": "A sample landing page design",
      "createdAt": "2025-11-24T10:00:00Z",
      "updatedAt": "2025-11-24T10:00:00Z"
    },
    {
      "id": 2,
      "title": "Product Showcase",
      "description": null,
      "createdAt": "2025-11-24T11:00:00Z",
      "updatedAt": "2025-11-24T11:00:00Z"
    }
  ],
  "totalCount": 2,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1
}
```

**Response Fields**:
- `poCs`: Array of PoC summaries (without full content)
- `totalCount`: Total number of PoCs owned by user
- `pageNumber`: Current page number
- `pageSize`: Number of items per page
- `totalPages`: Total number of pages

**Error Responses**:

- **400 Bad Request** - Invalid pagination parameters
- **401 Unauthorized** - Missing authentication

---

### Update PoC

Update an existing PoC design.

**Endpoint**: `PUT /api/pocs/{id}`

**Authentication**: Required (Bearer token)

**Path Parameters**:
- `id` (integer, required): PoC ID

**Request Body**:
```json
{
  "title": "Updated Title",
  "description": "Updated description",
  "content": "{\"root\":{\"props\":{\"children\":[]}}}"
}
```

**Request Fields**:
- `title` (string, required): 1-255 characters
- `description` (string, optional): Up to 1000 characters
- `content` (string, required): Valid JSON serialized Puck editor design

**Success Response** (200 OK):
```json
{
  "id": 1,
  "title": "Updated Title",
  "description": "Updated description",
  "updatedAt": "2025-11-24T10:05:00Z"
}
```

**Error Responses**:

- **400 Bad Request** - Validation errors
- **401 Unauthorized** - Missing authentication
- **403 Forbidden** - PoC owned by another user
- **404 Not Found** - PoC does not exist

---

### Delete PoC

Delete a PoC permanently.

**Endpoint**: `DELETE /api/pocs/{id}`

**Authentication**: Required (Bearer token)

**Path Parameters**:
- `id` (integer, required): PoC ID

**Success Response** (204 No Content)

Empty response body.

**Error Responses**:

- **401 Unauthorized** - Missing authentication
- **403 Forbidden** - PoC owned by another user
- **404 Not Found** - PoC does not exist

---

### Search PoCs

Search through user's PoCs by title and description.

**Endpoint**: `GET /api/pocs/search`

**Authentication**: Required (Bearer token)

**Query Parameters**:
- `q` (string, required): Search term (1-100 characters)
- `pageNumber` (integer, optional): Page number, 1-based. Default: 1
- `pageSize` (integer, optional): Items per page (1-50). Default: 10

**Example Request**:
```
GET /api/pocs/search?q=landing&pageNumber=1&pageSize=10
Authorization: Bearer <jwt_token>
```

**Success Response** (200 OK):
```json
{
  "poCs": [
    {
      "id": 1,
      "title": "My Landing Page",
      "description": "A sample landing page design",
      "createdAt": "2025-11-24T10:00:00Z",
      "updatedAt": "2025-11-24T10:00:00Z"
    }
  ],
  "totalCount": 1,
  "pageNumber": 1,
  "pageSize": 10,
  "totalPages": 1,
  "searchTerm": "landing"
}
```

**Response Fields**:
- `poCs`: Array of matching PoC summaries (without full content)
- `totalCount`: Total number of matching PoCs
- `pageNumber`: Current page number
- `pageSize`: Number of items per page
- `totalPages`: Total number of pages
- `searchTerm`: The search term that was used

**Search Behavior**:
- Case-insensitive search across both title and description fields
- Returns PoCs where either title OR description contains the search term
- Results ordered by CreatedAt (descending, newest first)

**Error Responses**:

- **400 Bad Request** - Invalid search term or pagination parameters:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Please check the errors property for details.",
  "errors": {
    "SearchTerm": ["Search term is required."],
    "PageSize": ["Page size must not exceed 50."]
  }
}
```
- **401 Unauthorized** - Missing authentication

---

### Duplicate PoC

Create a duplicate copy of an existing PoC.

**Endpoint**: `POST /api/pocs/{id}/duplicate`

**Authentication**: Required (Bearer token)

**Path Parameters**:
- `id` (integer, required): Source PoC ID to duplicate

**Request Body** (optional):
```json
{
  "newTitle": "Custom Title for Copy"
}
```

**Request Fields**:
- `newTitle` (string, optional): Custom title for the duplicate. If omitted, appends " (Copy)" to original title. Maximum 255 characters.

**Success Response** (201 Created):
```json
{
  "id": 5,
  "title": "My Landing Page (Copy)",
  "description": "A sample landing page design",
  "createdAt": "2025-11-24T11:00:00Z"
}
```

**Duplication Behavior**:
- Copies title, description, and full content (Puck design JSON)
- Generates new CreatedAt and UpdatedAt timestamps
- New PoC is owned by the requesting user
- Source PoC remains unchanged

**Error Responses**:

- **400 Bad Request** - Validation errors:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "One or more validation errors occurred.",
  "status": 400,
  "detail": "Please check the errors property for details.",
  "errors": {
    "NewTitle": ["New title must not exceed 255 characters."]
  }
}
```

- **401 Unauthorized** - Missing authentication
- **403 Forbidden** - Source PoC owned by another user:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.3",
  "title": "Forbidden",
  "status": 403,
  "detail": "You do not have permission to duplicate this PoC."
}
```

- **404 Not Found** - Source PoC does not exist:
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.4",
  "title": "Not Found",
  "status": 404,
  "detail": "Source PoC not found."
}
```

---

## Error Handling

All error responses follow the RFC 7807 Problem Details format:

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.5.1",
  "title": "Short error title",
  "status": 400,
  "detail": "Detailed error message",
  "errors": {}
}
```

### HTTP Status Codes

| Code | Meaning | Scenario |
|------|---------|----------|
| 200 | OK | Successful GET/PUT request |
| 201 | Created | Successful POST request |
| 204 | No Content | Successful DELETE request |
| 400 | Bad Request | Validation errors, invalid request format |
| 401 | Unauthorized | Missing or invalid authentication token |
| 403 | Forbidden | Insufficient permissions (e.g., accessing another user's PoC) |
| 404 | Not Found | Resource does not exist |
| 500 | Internal Server Error | Unexpected server error |

---

## Authentication Flow

### 1. Register
```bash
POST /api/auth/register
{
  "username": "john_doe",
  "email": "john@example.com",
  "password": "SecurePassword123!",
  "confirmPassword": "SecurePassword123!"
}
```

### 2. Login
```bash
POST /api/auth/login
{
  "username": "john_doe",
  "password": "SecurePassword123!"
}
# Response contains JWT token
```

### 3. Use Token in Protected Endpoints
```bash
GET /api/pocs
Authorization: Bearer <token_from_login>
```

---

## Rate Limiting

Currently not implemented. Future versions may include rate limiting on authentication endpoints.

---

## Examples Using cURL

### Register User
```bash
curl -X POST http://localhost:5241/api/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john_doe",
    "email": "john@example.com",
    "password": "SecurePassword123!",
    "confirmPassword": "SecurePassword123!"
  }'
```

### Login
```bash
curl -X POST http://localhost:5241/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "john_doe",
    "password": "SecurePassword123!"
  }'
```

### Create PoC
```bash
curl -X POST http://localhost:5241/api/pocs \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "My Landing Page",
    "description": "A sample design",
    "content": "{\"root\":{\"props\":{\"children\":[]}}}"
  }'
```

### List PoCs
```bash
curl -X GET "http://localhost:5241/api/pocs?pageNumber=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Update PoC
```bash
curl -X PUT http://localhost:5241/api/pocs/1 \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "title": "Updated Title",
    "description": "Updated description",
    "content": "{\"root\":{\"props\":{\"children\":[]}}}"
  }'
```

### Delete PoC
```bash
curl -X DELETE http://localhost:5241/api/pocs/1 \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Search PoCs
```bash
curl -X GET "http://localhost:5241/api/pocs/search?q=landing&pageNumber=1&pageSize=10" \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Duplicate PoC
```bash
# Without custom title (adds " (Copy)" to original)
curl -X POST http://localhost:5241/api/pocs/1/duplicate \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"

# With custom title
curl -X POST http://localhost:5241/api/pocs/1/duplicate \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{
    "newTitle": "My Custom Copy Title"
  }'
```

---

## Swagger/OpenAPI

Interactive API documentation is available at:
```
http://localhost:5241/swagger
```

Use the Swagger UI to test endpoints directly without cURL.
