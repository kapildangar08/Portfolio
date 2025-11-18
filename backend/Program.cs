using Microsoft.OpenApi.Models;
using Microsoft.Extensions.FileProviders;
using Portfolio.Api.Models;
using Portfolio.Api.Services;
using System.IO;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        var allowedOrigin = builder.Configuration["Frontend:BaseUrl"] ?? "http://localhost:3000";
        policy.WithOrigins(allowedOrigin, "http://localhost:3000", "http://127.0.0.1:3000")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Register services
builder.Services.AddSingleton<IProjectService, ProjectService>();
builder.Services.AddSingleton<ISkillService, SkillService>();
builder.Services.AddSingleton<IContactService, ContactService>();
builder.Services.AddSingleton<IAdminService, AdminService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Portfolio API",
        Version = "v1",
        Description = "API powering the portfolio site."
    });
});

var app = builder.Build();

// CORS must be before other middleware
app.UseCors("AllowFrontend");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Only redirect HTTPS in production, allow HTTP in development
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Enable static file serving for assets
var assetsPath = Path.Combine(builder.Environment.ContentRootPath, "..", "..", "assets");
if (Directory.Exists(assetsPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(assetsPath),
        RequestPath = "/assets"
    });
}

// Get services
var projectService = app.Services.GetRequiredService<IProjectService>();
var skillService = app.Services.GetRequiredService<ISkillService>();
var contactService = app.Services.GetRequiredService<IContactService>();

// Projects endpoints
app.MapGet("/api/projects", () => 
{
    var projects = projectService.GetAllProjects();
    return Results.Ok(projects);
})
.WithName("GetAllProjects")
.WithTags("Projects")
.Produces<IEnumerable<Project>>(StatusCodes.Status200OK);

app.MapGet("/api/projects/{title}", (string title) =>
{
    var project = projectService.GetProjectByTitle(title);
    if (project == null)
    {
        return Results.NotFound(new { message = $"Project with title '{title}' not found." });
    }
    return Results.Ok(project);
})
.WithName("GetProjectByTitle")
.WithTags("Projects")
.Produces<Project>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

// Skills endpoint
app.MapGet("/api/skills", () =>
{
    var skills = skillService.GetAllSkills();
    return Results.Ok(new { categories = skills });
})
.WithName("GetAllSkills")
.WithTags("Skills")
.Produces<object>(StatusCodes.Status200OK);

// Contact endpoint
app.MapPost("/api/contact", (ContactRequest request, IContactService contactService) =>
{
    if (string.IsNullOrWhiteSpace(request.Name) ||
        string.IsNullOrWhiteSpace(request.Email) ||
        string.IsNullOrWhiteSpace(request.Message))
    {
        return Results.BadRequest(new { message = "Name, email, and message are required." });
    }

    var response = contactService.ProcessContactRequest(request);
    return Results.Ok(response);
})
.WithName("SubmitContact")
.WithTags("Contact")
.Produces<ContactResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest);

// Get all contact submissions (for viewing stored contacts)
app.MapGet("/api/contacts", (IContactService contactService) =>
{
    var submissions = contactService.GetAllSubmissions();
    return Results.Ok(submissions);
})
.WithName("GetAllContacts")
.WithTags("Contact")
.Produces<IEnumerable<ContactSubmission>>(StatusCodes.Status200OK);

// Get contact submission by ID
app.MapGet("/api/contacts/{id}", (int id, IContactService contactService) =>
{
    var submission = contactService.GetSubmissionById(id);
    if (submission == null)
    {
        return Results.NotFound(new { message = $"Contact submission with ID {id} not found." });
    }
    return Results.Ok(submission);
})
.WithName("GetContactById")
.WithTags("Contact")
.Produces<ContactSubmission>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound);

// Delete contact submission (Admin only)
app.MapDelete("/api/admin/contacts/{id}", (int id, string? token, IAdminService adminService, IContactService contactService) =>
{
    if (!adminService.ValidateToken(token))
    {
        return Results.Unauthorized();
    }

    if (contactService.DeleteSubmission(id))
    {
        return Results.Ok(new { message = "Contact submission deleted successfully." });
    }
    return Results.NotFound(new { message = $"Contact submission with ID {id} not found." });
})
.WithName("DeleteContact")
.WithTags("Admin")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.Produces(StatusCodes.Status401Unauthorized);

// Update contact status (Admin only)
app.MapPut("/api/admin/contacts/{id}/status", (int id, UpdateContactStatusRequest request, string? token, IAdminService adminService, IContactService contactService) =>
{
    if (!adminService.ValidateToken(token))
    {
        return Results.Unauthorized();
    }

    if (id != request.Id)
    {
        return Results.BadRequest(new { message = "ID mismatch." });
    }

    if (contactService.UpdateStatus(id, request.Status))
    {
        return Results.Ok(new { message = "Status updated successfully." });
    }
    return Results.NotFound(new { message = $"Contact submission with ID {id} not found." });
})
.WithName("UpdateContactStatus")
.WithTags("Admin")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status404NotFound)
.Produces(StatusCodes.Status401Unauthorized);

// Admin Authentication
app.MapPost("/api/admin/login", (LoginRequest request, IAdminService adminService) =>
{
    var response = adminService.Authenticate(request);
    if (response.Success)
    {
        return Results.Ok(response);
    }
    return Results.Unauthorized();
})
.WithName("AdminLogin")
.WithTags("Admin")
.Produces<LoginResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized);

// Admin protected endpoints
app.MapGet("/api/admin/validate", (string? token, IAdminService adminService) =>
{
    if (adminService.ValidateToken(token))
    {
        return Results.Ok(new { valid = true });
    }
    return Results.Unauthorized();
})
.WithName("ValidateAdminToken")
.WithTags("Admin")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized);

// Get all data for admin dashboard
app.MapGet("/api/admin/dashboard", (string? token, IAdminService adminService, IContactService contactService) =>
{
    if (!adminService.ValidateToken(token))
    {
        return Results.Unauthorized();
    }

    var dashboardData = new
    {
        contacts = contactService.GetAllSubmissions()
    };

    return Results.Ok(dashboardData);
})
.WithName("GetAdminDashboard")
.WithTags("Admin")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized);

// Resume endpoint
app.MapGet("/api/resume", () =>
{
    var resumePath = Path.Combine(builder.Environment.ContentRootPath, "..", "..", "assets", "resume.pdf");
    
    if (!File.Exists(resumePath))
    {
        return Results.NotFound(new { message = "Resume file not found." });
    }

    var fileBytes = File.ReadAllBytes(resumePath);
    return Results.File(fileBytes, "application/pdf", "Kapil_Dangar_Resume.pdf");
});

app.Run();

