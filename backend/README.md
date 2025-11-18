# Portfolio API Backend

A .NET 8.0 minimal API backend for the Portfolio website.

## Project Structure

```
backend/
├── Models/              # Data models
│   ├── Project.cs      # Project and ProjectLink models
│   ├── Skill.cs        # SkillCategory model
│   └── Contact.cs      # ContactRequest and ContactResponse models
├── Services/           # Business logic services
│   ├── IProjectService.cs
│   ├── ProjectService.cs
│   ├── ISkillService.cs
│   ├── SkillService.cs
│   ├── IContactService.cs
│   └── ContactService.cs
├── Program.cs          # Main application entry point
└── appsettings.json    # Configuration
```

## API Endpoints

### Projects
- `GET /api/projects` - Get all projects
- `GET /api/projects/{title}` - Get a specific project by title

### Skills
- `GET /api/skills` - Get all skill categories

### Contact
- `POST /api/contact` - Submit a contact form
- `GET /api/contacts` - Get all stored contact submissions
- `GET /api/contacts/{id}` - Get a specific contact submission by ID

### Resume
- `GET /api/resume` - Download resume PDF

### Static Files
- `/assets/*` - Serve static assets (images, PDFs, etc.)

## Running the Application

```bash
cd backend
dotnet run
```

The API will be available at:
- HTTP: `http://localhost:5000`
- HTTPS: `https://localhost:5001`

Swagger UI (Development only):
- `https://localhost:5001/swagger`

## Configuration

Update `appsettings.json` to configure:
- Frontend base URL for CORS
- Logging levels
- Other application settings

## Features

- ✅ Clean architecture with separation of concerns
- ✅ Dependency injection for services
- ✅ Swagger/OpenAPI documentation
- ✅ CORS support for frontend
- ✅ Static file serving
- ✅ RESTful API design
- ✅ Type-safe models using records
- ✅ Contact form storage (in-memory)
- ✅ Optional phone number field in contact form
- ✅ View stored contact submissions via API

## Adding New Projects

Edit `backend/Services/ProjectService.cs` and add new projects to the `_projects` list in the constructor.

## Adding New Skills

Edit `backend/Services/SkillService.cs` and add new skill categories to the `_skills` list in the constructor.


