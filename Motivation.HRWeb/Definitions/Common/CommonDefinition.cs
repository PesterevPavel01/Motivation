using Calabonga.AspNetCore.AppDefinitions;
using Motivation.HRWeb.Application.Clients;
using Motivation.HRWeb.Application.Navigation;
using Motivation.HRWeb.Application.Services;
using Motivation.HRWeb.Application.Services.MatrixCards;
using Motivation.HRWeb.Application.Services.MatrixIndicators;
using Motivation.HRWeb.Application.Services.MatrixKpiRows;
using Motivation.HRWeb.Application.Services.MatrixSummary;
using Motivation.HRWeb.Application.Validators;
using Motivation.HRWeb.Components;
using Motivation.HRWeb.Components.Pages.EmployeesPage.ViewModels;
using Motivation.HRWeb.Components.Pages.ExtraPartsAndDeductions.ViewModels;
using Motivation.HRWeb.Components.Pages.HomePage.ViewModels;
using Motivation.HRWeb.Components.Pages.KpiPage.ViewModels;
using Motivation.HRWeb.Components.Pages.RegisterPage.ViewModels;
using Motivation.HRWeb.Components.Pages.TargetPage.ViewModels;
using Motivation.HRWeb.Components.Pages.TimeSheet.ViewModels;
using Motivation.HRWeb.Extensions;

namespace Motivation.HRWeb.Definitions.Common;

public class CommonDefinition : AppDefinition
{
    public override void ConfigureApplication(WebApplication app)
    {
        if (app.Environment.IsProduction())
        {
            app.Use((context, next) =>
            {
                context.Request.Scheme = "https";
                return next();
            });

            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseAntiforgery();
        app.MapStaticAssets();
        app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
        app.MapGroup("/authentication").MapLoginAndLogout();
    }

    public override void ConfigureServices(WebApplicationBuilder builder)
    {
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents(options =>
            {
                options.DetailedErrors = builder.Environment.IsDevelopment();
            });

        builder.Services.AddAuthorization();
        AddApiClients(builder.Services);
        AddApplicationServices(builder.Services);
        AddViewModels(builder.Services);

        builder.Services.AddMediator(options =>
        {
            options.ServiceLifetime = ServiceLifetime.Scoped;
        });

        builder.Services.AddHttpClient();
        builder.Services.AddHttpContextAccessor();
    }

    private static void AddApiClients(IServiceCollection services)
    {
        services.AddScoped<EmployeeApiClient>();
        services.AddScoped<IdentityApiClient>();
        services.AddScoped<PositionApiClient>();
        services.AddScoped<StandardHoursApiClient>();
        services.AddScoped<KpiApiClient>();
        services.AddScoped<MeasurementUnitApiClient>();
    }

    private static void AddApplicationServices(IServiceCollection services)
    {
        services.AddScoped<ICurrentUserContext, CurrentUserContext>();
        services.AddScoped<IMatrixEmployeeProvider, MatrixEmployeeProvider>();
        services.AddScoped<IKpiValidator, KpiValidator>();
        services.AddSingleton<INavMenuProvider, NavMenuProvider>();
        services.AddSingleton<IMatrixIndicatorPolicy, MatrixIndicatorPolicy>();
        services.AddScoped<IMatrixCardsBuilder, MatrixCardsBuilder>();
        services.AddScoped<IMatrixKpiRowsBuilder, MatrixKpiRowsBuilder>();
        services.AddScoped<IMatrixSummaryMetricsCalculator, MatrixSummaryMetricsCalculator>();
        services.AddScoped<IMatrixSummaryBuilder, MatrixSummaryBuilder>();
        services.AddScoped<IMatrixSummaryRowProvider, NonPieceRateSumSummaryRowProvider>();
        services.AddScoped<IMatrixSummaryRowProvider, WorkedHoursBonusSummaryRowProvider>();
        services.AddScoped<IMatrixSummaryRowProvider, DeductionSummaryRowProvider>();
        services.AddScoped<IMatrixSummaryRowProvider, TotalSalarySummaryRowProvider>();
    }

    private static void AddViewModels(IServiceCollection services)
    {
        services.AddScoped<RegisterUserViewModel>();
        services.AddScoped<EmployeesViewModel>();
        services.AddScoped<FilterViewModel>();
        services.AddScoped<CreateEmployeeModalViewModel>();
        services.AddScoped<EditEmployeeModalViewModel>();
        services.AddScoped<DeleteEmployeeModalViewModel>();
        services.AddScoped<AssignEmployeeModalViewModel>();
        services.AddScoped<DismissEmployeeModalViewModel>();
        services.AddScoped<TimeSheetViewModel>();
        services.AddScoped<ExtraPartAndDeductionViewModel>();
        services.AddScoped<EditExtraPartModalViewModel>();
        services.AddScoped<KpiViewModel>();
        services.AddScoped<EditKpiViewModel>();
        services.AddScoped<TargetsViewModel>();
        services.AddScoped<HomeViewModel>();
        services.AddTransient<EditableFactCellViewModel>();
    }
}