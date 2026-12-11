using Application.Interfaces;
using Application.Services;
using Domain.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Application Services (ErrorOr refactored)
builder.Services.AddScoped<IFacilityService, FacilityService>();
builder.Services.AddScoped<ILocationService, LocationService>();
builder.Services.AddScoped<IReservationService, ReservationService>();
builder.Services.AddScoped<IWorkspaceService, WorkspaceService>();
builder.Services.AddScoped<IWorkspaceTypeService, WorkspaceTypeService>();

// TODO: Keep/add your remaining services, repositories, and DbContext registrations here, e.g.:
// builder.Services.AddScoped<IFacilityRepository, FacilityRepository>();
// builder.Services.AddScoped<ILocationRepository, LocationRepository>();
// builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
// builder.Services.AddScoped<IWorkspaceRepository, WorkspaceRepository>();
// builder.Services.AddScoped<IWorkspaceTypeRepository, WorkspaceTypeRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();