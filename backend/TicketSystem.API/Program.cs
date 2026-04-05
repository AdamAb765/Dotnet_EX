using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using TicketSystem.API.DTOs;
using TicketSystem.API.Interfaces;
using TicketSystem.API.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────────────────────
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ITicketService, TicketService>();

if (builder.Environment.IsDevelopment())
    builder.Services.AddScoped<IEmailService, MockEmailService>();
else
    builder.Services.AddScoped<IEmailService, SmtpEmailService>();

builder.Services.AddScoped<IAiService, GeminiAiService>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

// ── Auth ─────────────────────────────────────────────────

// POST /auth/login — returns JWT
app.MapPost("/auth/login", (LoginDTO loginDTO, IAuthService auth) =>
{
    var token = auth.Authenticate(loginDTO.Username, loginDTO.Password);

    if (token is null)
    {
        return Results.Unauthorized();
    }
    else
    {
        return Results.Ok(new { token });
    }
})
.AllowAnonymous();

// ── Tickets ───────────────────────────────────────────────

// GET /tickets?status=&search=  (public — anyone can view)
app.MapGet("/tickets", async (ITicketService ticketService, string? status, string? search) =>
{
    var tickets = await ticketService.GetAllTicketsAsync();

    if (!string.IsNullOrWhiteSpace(status))
        tickets = tickets.Where(ticket => ticket.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

    if (!string.IsNullOrWhiteSpace(search))
        tickets = tickets.Where(ticket =>
            ticket.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            ticket.Description.Contains(search, StringComparison.OrdinalIgnoreCase));

    return Results.Ok(tickets.Select(ticket => new TicketResponseDTO
    {
        Id = ticket.Id,
        Name = ticket.Name,
        Email = ticket.Email,
        Description = ticket.Description,
        Summary = ticket.Summary,
        Status = ticket.Status,
        Resolution = ticket.Resolution,
        CreatedAt = ticket.CreatedAt,
        UpdatedAt = ticket.UpdatedAt
    }));
})
.AllowAnonymous();

// GET /tickets/{id}  (public)
app.MapGet("/tickets/{id}", async (string id, ITicketService service) =>
{
    var ticket = await service.GetTicketByIdAsync(id);

    if (ticket is null)
        return Results.NotFound();

    return Results.Ok(new TicketResponseDTO
    {
        Id = ticket.Id,
        Name = ticket.Name,
        Email = ticket.Email,
        Description = ticket.Description,
        Summary = ticket.Summary,
        Status = ticket.Status,
        Resolution = ticket.Resolution,
        CreatedAt = ticket.CreatedAt,
        UpdatedAt = ticket.UpdatedAt
    });
})
.AllowAnonymous();

// POST /tickets  (public — anyone can open a ticket)
app.MapPost("/tickets", async (CreateTicketDTO createTicketDTO, ITicketService service) =>
{
    if (string.IsNullOrWhiteSpace(createTicketDTO.Name) || string.IsNullOrWhiteSpace(createTicketDTO.Email) || string.IsNullOrWhiteSpace(createTicketDTO.Description))
        return Results.BadRequest("Name, email, and description are required.");

    var ticket = await service.CreateNewTicketAsync(createTicketDTO);

    return Results.Created($"/tickets/{ticket.Id}", new TicketResponseDTO
    {
        Id = ticket.Id,
        Name = ticket.Name,
        Email = ticket.Email,
        Description = ticket.Description,
        Summary = ticket.Summary,
        Status = ticket.Status,
        Resolution = ticket.Resolution,
        CreatedAt = ticket.CreatedAt,
        UpdatedAt = ticket.UpdatedAt
    });
})
.AllowAnonymous();

// PATCH /tickets/{id}  (admin only — must be logged in)
app.MapPatch("/tickets/{id}", async (string id, UpdateTicketDTO updateTicketDTO, ITicketService service) =>
{
    var ticket = await service.UpdateTicketAsync(id, updateTicketDTO);
    if (ticket is null) return Results.NotFound();

    return Results.Ok(new TicketResponseDTO
    {
        Id = ticket.Id,
        Name = ticket.Name,
        Email = ticket.Email,
        Description = ticket.Description,
        Summary = ticket.Summary,
        Status = ticket.Status,
        Resolution = ticket.Resolution,
        CreatedAt = ticket.CreatedAt,
        UpdatedAt = ticket.UpdatedAt
    });
})
.RequireAuthorization(policy => policy.RequireRole("Admin"));

app.Run();
