using Data.Context;
using Microsoft.EntityFrameworkCore;
using MuscleGroups;
using Exercises;
using Workouts;
using Sets;
using Users;
using Dashboards;
using Calendars;
using Microsoft.AspNetCore.Identity;


var builder = WebApplication.CreateBuilder(args);

// OpenAPI
builder.Services.AddOpenApi();

//Controllers
builder.Services.AddControllers();

// Database connection
var connectionString = builder.Configuration
    .GetConnectionString("ProgressLabConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'ProgressLabConnection' not found."
    );

builder.Services.AddDbContext<ProgressLabDbContext>(options =>
    options.UseNpgsql(connectionString)
);

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>()
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ProgressLabDbContext>();

builder.Services.AddAuthorization();

// Repositories
builder.Services.AddScoped<IMuscleGroupRepository, MuscleGroupRepository>();
builder.Services.AddScoped<IExerciseRepository, ExerciseRepository>();
builder.Services.AddScoped<IWorkoutRepository, WorkoutRepository>();
builder.Services.AddScoped<ISetRepository, SetRepository>();
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<ICalendarRepository, CalendarRepository>();

// Services
builder.Services.AddScoped<MuscleGroupService>();
builder.Services.AddScoped<ExerciseService>();
builder.Services.AddScoped<WorkoutService>();
builder.Services.AddScoped<SetService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<CalendarService>();

// Calculators
builder.Services.AddScoped<ExercisePersonalRecordsCalculator>();
builder.Services.AddScoped<ExerciseProgressCalculator>();

// Mappers
builder.Services.AddScoped<
    IMapper<MuscleGroup, MuscleGroupDetailedDto>,
    MuscleGroupEntityToDetailedDtoMapper>();

builder.Services.AddScoped<
    IMapper<MuscleGroup, MuscleGroupSummaryDto>,
    MuscleGroupEntityToSummaryDtoMapper>();

builder.Services.AddScoped<
    IMapper<CreateMuscleGroupDto, MuscleGroup>,
    CreateMuscleGroupDtoToEntityMapper>();

builder.Services.AddScoped<
    IMapper<CreateExerciseDto, Exercise>,
    CreateExerciseDtoToEntityMapper>();

builder.Services.AddScoped<
    IMapper<Exercise, ExerciseDetailedDto>,
    ExerciseEntityToDetailedDtoMapper>();

builder.Services.AddScoped<
    IMapper<Exercise, ExerciseSummaryDto>,
    ExerciseEntityToSummaryDtoMapper>();

builder.Services.AddScoped<
    IMapper<Exercise, ExerciseHistoryDto>,
    ExerciseEntityToExerciseHistoryDtoMapper>();

builder.Services.AddScoped<
    IMapper<CreateWorkoutDto, Workout>,
    CreateWorkoutDtoToEntityMapper>();

builder.Services.AddScoped<
    IMapper<Workout, WorkoutDetailedDto>,
    WorkoutEntityToDetailedDtoMapper>();

builder.Services.AddScoped<
    IMapper<Workout, WorkoutSummaryDto>,
    WorkoutEntityToSummaryDtoMapper>();

builder.Services.AddScoped<
    IMapper<Set, SetDetailedDto>,
    SetEntityToDetailedDtoMapper>();

builder.Services.AddScoped<
    IMapper<Set, SetSummaryDto>,
    SetEntityToSummaryDtoMapper>();

var app = builder.Build();

const string adminRole = "Admin";

var adminEmail = app.Configuration["SeedAdmin:Email"];

if (!string.IsNullOrWhiteSpace(adminEmail))
{
    using var scope = app.Services.CreateScope();

    var roleManager = scope.ServiceProvider
        .GetRequiredService<RoleManager<IdentityRole<Guid>>>();

    var userManager = scope.ServiceProvider
        .GetRequiredService<UserManager<ApplicationUser>>();

    // Cria a role Admin se não existir
    if (!await roleManager.RoleExistsAsync(adminRole))
    {
        var roleResult = await roleManager.CreateAsync(
            new IdentityRole<Guid>(adminRole));

        if (!roleResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to create Admin role: " +
                string.Join(", ", roleResult.Errors.Select(e => e.Description)));
        }
    }

    // Encontra o usuário com o email especificado
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        throw new InvalidOperationException(
            $"No user found with email {adminEmail}.");
    }

    // Atribui a role Admin ao usuário se ele ainda não tiver
    if (!await userManager.IsInRoleAsync(adminUser, adminRole))
    {
        var assignmentResult = await userManager.AddToRoleAsync(
            adminUser,
            adminRole);

        if (!assignmentResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"Failed to assign Admin role: " +
                string.Join(", ", assignmentResult.Errors.Select(e => e.Description)));
        }
    }
}

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGroup("/api/auth")
    .MapIdentityApi<ApplicationUser>();

app.Run();
public partial class Program { }