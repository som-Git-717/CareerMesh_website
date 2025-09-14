Tescra Connect — Learners, Mentors, Recruiters

Overview
- Backend: ASP.NET Core Web API (.NET 8) with MongoDB + Redis
- Frontend: HTML/CSS/JS (vanilla) in `frontend/`
- ML (optional): Python FastAPI microservice for résumé NER in `ml-service/`

Key Features
- JWT auth (access + refresh), users with roles: Learner, Mentor, Recruiter, Admin
- Profiles, jobs, applications, mentors, bookings, messages, admin reports
- MongoDB indexes for top queries; Redis for caching and rate-limit counters
- Secure headers and basic Redis-backed rate limiting

Repo Layout
- backend/Tescra.Api — Web API
- frontend — static SPA-like UI using fetch to the API
- ml-service — optional NER microservice (spaCy-backed; falls back if not installed)
- docker-compose.yml — MongoDB, Redis, (optional) ML service

Quick Start (no installs performed automatically)
1) API prerequisites
   - .NET 8 SDK
   - MongoDB and Redis running (local or Docker)

2) Configure environment (example for local dev)
   - backend/Tescra.Api/appsettings.json already points to `mongodb://localhost:27017` and `localhost:6379`
   - Set `Jwt:SigningKey` via env var for security in real deployments

3) Run services (only after you approve installs)
   - .NET restore/build/run for API
   - Python deps for ML service (optional)
   - Docker compose for MongoDB/Redis if needed

Endpoints (representative)
- Auth: POST /auth/register, /auth/login, /auth/refresh, /auth/logout
- Users: GET /me, PATCH /me, POST /me/resume
- Jobs: GET /jobs, POST /jobs, PATCH /jobs/:id, POST /jobs/:id/apply
- Mentors: GET /mentors, POST /mentors/slots, POST /mentors/:id/book
- Messages: POST /threads/with/:userId, GET/POST /threads/:id/messages
- Admin: GET /admin/reports, POST /admin/users/:id/ban, POST /admin/listings/:id/approve

Security Notes
- PBKDF2 password hashing; JWT with short-lived access tokens
- Refresh tokens stored server-side and rotated
- Rate limiting on hot endpoints with Redis counters (fallback allows if Redis is absent)
- Secure headers (HSTS, CSP, frame/x-content options)

Performance Notes
- Cache-aside via Redis for job and mentor listings (10 min TTL)
- MongoDB indexes are created on startup

Frontend
- Open `frontend/index.html` in a static server and set API base if not `http://localhost:5000`.

ML Service
- `ml-service/main.py` uses spaCy if installed; otherwise a simple fallback.
- To install dependencies (only with your approval):
  - pip install -r ml-service/requirements.txt
  - python -m spacy download en_core_web_sm

Asks/Approvals
- Per your instruction: I will not install anything without asking first.
- If you want, I can: install .NET packages, run Docker containers, or set up the ML service — just say which you approve.

