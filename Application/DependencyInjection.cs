using Application.Interfaces;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class DependencyInjection
{
    /// <summary>Regjistron validatorët FluentValidation të Application (ADR-0004). Pa MediatR (ADR-0005).</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IWorkspaceService, WorkspaceService>();
        services.AddScoped<IFacilityService, FacilityService>();
        services.AddScoped<IReservationService, ReservationService>();
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IPersonService, PersonService>();
        services.AddScoped<ILocationService, LocationService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<IWorkspaceTypeService, WorkspaceTypeService>();


        return services;
    }

}