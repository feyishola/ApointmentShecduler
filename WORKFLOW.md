# Appointment Scheduler — API Workflow Guide

## Table of Contents
- [Roles](#roles)
- [Pre-seeded Accounts](#pre-seeded-accounts)
- [Starting the App](#starting-the-app)
- [Full Testing Workflow](#full-testing-workflow)
  - [Step 1 — Authenticate](#step-1--authenticate)
  - [Step 2 — Browse Services](#step-2--browse-services-no-auth-needed)
  - [Step 3 — Check Available Slots](#step-3--check-available-slots-no-auth-needed)
  - [Step 4 — Book an Appointment](#step-4--book-an-appointment-customer-only)
  - [Step 5 — View Your Appointments](#step-5--view-your-appointments)
  - [Step 6 — Cancel an Appointment](#step-6--cancel-an-appointment)
- [Provider Workflow](#provider-workflow)
- [Admin Role](#admin-role)
- [Quick Reference](#quick-reference-cheat-sheet)
- [HTTP Status Codes](#http-status-codes)

---

## Roles

There are 3 roles. The `role` field in registration accepts an integer:

| Role | Number | Permissions |
|------|--------|-------------|
| **Customer** | `0` | Browse services, check available slots, book appointments, cancel, view own appointments |
| **Provider** | `1` | Create/update/delete own services, set availability, view their schedule |
| **Admin** | `2` | Cannot self-register — only accessible via the seeded account |

> **Note:** You cannot register as Admin through the API. The Admin account is created automatically on first startup via seed data.

---

## Pre-seeded Accounts

These accounts are created automatically when the app starts for the first time. No registration required.

| Email | Password | Role |
|-------|----------|------|
| `admin@appointmentscheduler.com` | `Admin123!` | Admin |
| `provider@appointmentscheduler.com` | `Provider123!` | Provider |
| `customer@appointmentscheduler.com` | `Customer123!` | Customer |

The seeded **Provider** account comes with:
- 4 services: Haircut (45min/$35), Swedish Massage (60min/$85), Deep Tissue Massage (90min/$120), Facial (60min/$65)
- Availability: Monday–Friday, 9:00 AM – 5:00 PM (Friday ends at 3:00 PM), 60-minute slots

---

## Starting the App

```bash
# Start all services (PostgreSQL, Redis, Adminer, API)
docker-compose up

# Or rebuild the API image first
docker-compose up --build
```

| URL | Description |
|-----|-------------|
| `http://localhost:5000/swagger` | Swagger UI — interactive API documentation |
| `http://localhost:5000/hangfire` | Hangfire dashboard — background job monitor |
| `http://localhost:8080` | Adminer — database browser (server: `postgres`, user: `scheduler`, pass: `Scheduler123!`) |

---

## Full Testing Workflow

### Step 1 — Authenticate

All write operations require a JWT token. Get one by logging in or registering.

#### Option A — Login with a seeded account (fastest)

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "customer@appointmentscheduler.com",
  "password": "Customer123!"
}
```

#### Option B — Register a new Customer

```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane@example.com",
  "password": "MyPass123!",
  "phoneNumber": "+1-555-0101",
  "role": 0
}
```

#### Option C — Register a new Provider

```http
POST /api/auth/register
Content-Type: application/json

{
  "firstName": "Bob",
  "lastName": "Smith",
  "email": "bob@example.com",
  "password": "MyPass123!",
  "phoneNumber": "+1-555-0202",
  "role": 1
}
```

#### Response (same for login and register)

```json
{
  "userId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "firstName": "Jane",
  "lastName": "Doe",
  "email": "jane@example.com",
  "role": "Customer",
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

#### Authorize in Swagger

1. Copy the `token` value from the response
2. Click the **Authorize** button (top-right of Swagger UI)
3. Enter: `Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...`
4. Click **Authorize** → all protected endpoints are now unlocked

---

### Step 2 — Browse Services (no auth needed)

#### Get all active services

```http
GET /api/services
```

#### Filter by provider

```http
GET /api/services?providerId=<provider-guid>
```

#### Get a single service

```http
GET /api/services/<service-guid>
```

**Example response:**
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "name": "Swedish Massage",
    "description": "Relaxing 60-minute full body massage",
    "durationMinutes": 60,
    "price": 85.00,
    "isActive": true,
    "providerId": "...",
    "providerName": "Jane Smith",
    "createdAt": "2026-06-09T14:18:21Z"
  }
]
```

> Save the `id` (serviceId) — you need it for checking available slots and booking.

---

### Step 3 — Check Available Slots (no auth needed)

Takes a `serviceId` and a future date. Returns all bookable time windows for that day.

```http
GET /api/appointments/available-slots?serviceId=<guid>&date=2026-06-16
```

**Example response:**
```json
[
  {
    "startTime": "2026-06-16T09:00:00Z",
    "endTime": "2026-06-16T10:00:00Z",
    "providerId": "...",
    "providerName": "Jane Smith"
  },
  {
    "startTime": "2026-06-16T10:00:00Z",
    "endTime": "2026-06-16T11:00:00Z",
    "providerId": "...",
    "providerName": "Jane Smith"
  }
]
```

> Slots are only returned for days the provider has set availability. Already-booked slots are automatically excluded. Results are cached in Redis for 5 minutes.

---

### Step 4 — Book an Appointment (Customer only)

Use a `startTime` from the available slots response. The `endTime` is calculated automatically from the service duration.

```http
POST /api/appointments
Authorization: Bearer <customer-token>
Content-Type: application/json

{
  "serviceId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "startTime": "2026-06-16T09:00:00Z",
  "notes": "First time customer, please be gentle"
}
```

**Example response (201 Created):**
```json
{
  "id": "abc12345-...",
  "customerId": "...",
  "customerName": "Jane Doe",
  "customerEmail": "jane@example.com",
  "providerId": "...",
  "providerName": "Jane Smith",
  "serviceId": "...",
  "serviceName": "Swedish Massage",
  "serviceDurationMinutes": 60,
  "servicePrice": 85.00,
  "startTime": "2026-06-16T09:00:00Z",
  "endTime": "2026-06-16T10:00:00Z",
  "status": 1,
  "notes": "First time customer, please be gentle",
  "cancellationReason": null,
  "createdAt": "2026-06-09T15:00:00Z"
}
```

**Booking rules enforced:**
- Appointment must be in the future
- Time slot must be available (no double-booking)
- Service must be active
- Only Customers can book (Providers cannot book appointments)
- A confirmation email is sent automatically (logged to console in mock mode)

**Appointment status values:**

| Value | Meaning |
|-------|---------|
| `0` | Pending |
| `1` | Confirmed |
| `2` | Cancelled |
| `3` | Completed |
| `4` | No Show |

---

### Step 5 — View Your Appointments

The same endpoint works for both Customers and Providers — it returns appointments relevant to the authenticated user.

```http
GET /api/appointments/my
Authorization: Bearer <token>
```

#### Filter upcoming only

```http
GET /api/appointments/my?upcomingOnly=true
```

#### Filter by status

```http
GET /api/appointments/my?status=1          # Confirmed
GET /api/appointments/my?status=2          # Cancelled
GET /api/appointments/my?status=3          # Completed
```

#### Combine filters

```http
GET /api/appointments/my?upcomingOnly=true&status=1
```

> A **Customer** sees all appointments they booked. A **Provider** sees all appointments on their schedule. Same endpoint, different data based on role.

---

### Step 6 — Cancel an Appointment

```http
PATCH /api/appointments/<appointment-id>/cancel
Authorization: Bearer <token>
Content-Type: application/json

{
  "reason": "Change of plans"
}
```

**Cancellation rules:**
- **Customers** cannot cancel within **2 hours** of the appointment start time
- **Providers** can cancel at any time
- Cannot cancel an already-cancelled or completed appointment
- A cancellation email is sent automatically (logged to console in mock mode)

**Success response:** `204 No Content`

---

## Provider Workflow

Log in as a Provider (or register with `"role": 1`), then:

### Create a service

```http
POST /api/services
Authorization: Bearer <provider-token>
Content-Type: application/json

{
  "name": "Hot Stone Massage",
  "description": "90-minute therapeutic treatment with heated basalt stones",
  "durationMinutes": 90,
  "price": 130.00
}
```

### Update a service

```http
PUT /api/services/<service-id>
Authorization: Bearer <provider-token>
Content-Type: application/json

{
  "name": "Hot Stone Massage",
  "description": "Updated description",
  "durationMinutes": 90,
  "price": 140.00,
  "isActive": true
}
```

### Delete a service

```http
DELETE /api/services/<service-id>
Authorization: Bearer <provider-token>
```

### Add availability for a day of the week

```http
POST /api/availability
Authorization: Bearer <provider-token>
Content-Type: application/json

{
  "dayOfWeek": 6,
  "startTime": "10:00:00",
  "endTime": "16:00:00",
  "slotDurationMinutes": 60
}
```

**Day of week values:**

| Value | Day |
|-------|-----|
| `0` | Sunday |
| `1` | Monday |
| `2` | Tuesday |
| `3` | Wednesday |
| `4` | Thursday |
| `5` | Friday |
| `6` | Saturday |

### View provider availability

```http
GET /api/availability/provider/<provider-id>
```
> This endpoint is public — no auth required.

### Remove an availability slot

```http
DELETE /api/availability/<slot-id>
Authorization: Bearer <provider-token>
```

### View schedule (upcoming appointments)

```http
GET /api/appointments/my?upcomingOnly=true
Authorization: Bearer <provider-token>
```

---

## Admin Role

The Admin account (`admin@appointmentscheduler.com`) exists as a **foundation for future features**. In the current MVP it can:

- Log in and receive a valid JWT
- Use all public/read endpoints

There are no admin-specific endpoints yet (no user management, no reporting dashboard). These would be natural next additions to the project.

---

## Quick Reference Cheat Sheet

```
# 1. Login
POST   /api/auth/login                         → get token

# 2. Register
POST   /api/auth/register                      → role: 0 (Customer) or 1 (Provider)

# 3. Services (public)
GET    /api/services                           → list all
GET    /api/services?providerId=<id>           → filter by provider
GET    /api/services/<id>                      → get one

# 4. Services (Provider only)
POST   /api/services                           → create
PUT    /api/services/<id>                      → update
DELETE /api/services/<id>                      → delete

# 5. Availability (public read, Provider write)
GET    /api/availability/provider/<id>         → view slots
POST   /api/availability                       → add slot
DELETE /api/availability/<id>                  → remove slot

# 6. Appointments (public read, auth required for write)
GET    /api/appointments/available-slots?serviceId=<id>&date=YYYY-MM-DD
POST   /api/appointments                       → book (Customer only)
GET    /api/appointments/my                    → my appointments
GET    /api/appointments/my?upcomingOnly=true  → upcoming only
PATCH  /api/appointments/<id>/cancel           → cancel
```

---

## HTTP Status Codes

| Code | Meaning |
|------|---------|
| `200 OK` | Request succeeded |
| `201 Created` | Resource created successfully |
| `204 No Content` | Action succeeded, no body returned (cancel, delete) |
| `400 Bad Request` | Validation failed — check the `errors` field in the response |
| `401 Unauthorized` | Missing or invalid JWT token |
| `403 Forbidden` | Valid token but wrong role (e.g. Customer trying to create a service) |
| `404 Not Found` | Resource does not exist |
| `409 Conflict` | Business rule violated (slot already booked, already cancelled, etc.) |
