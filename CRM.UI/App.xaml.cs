using CRM.Application.Interfaces.Auth;
using CRM.Application.Interfaces.Customers;
using CRM.Application.Interfaces.Leads;
using CRM.Application.Interfaces.Opportunity;
using CRM.Application.Interfaces.Project;
using CRM.Application.Services;
using CRM.Infrastructure;
using CRM.UI.Services.Messages;
using CRM.UI.Services.Navigation;
using CRM.UI.Services.Session;
using CRM.UI.ViewModels;
using CRM.UI.ViewModels.Auth;
using CRM.UI.ViewModels.CustomerManagement;
using CRM.UI.ViewModels.LeadManagement;
using CRM.UI.Views.Auth;
using CRM.UI.Views.CustomerManagement;
using CRM.UI.Views.Dashboard;
using CRM.UI.Views.LeadManagement;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System.Windows;
using System.Windows.Threading;

namespace CRM.UI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        private IHost _host;
        private IServiceProvider _serviceProvider;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _host = CreateHostBuilder(e.Args).Build();
            _serviceProvider = _host.Services;

            ConfigureLogging();

            try
            {
                Log.Information("Application starting up");

                // Start the host
                await _host.StartAsync();

                // Create and show main window
                var mainWindow = _serviceProvider.GetRequiredService<LoginWindow>();
                mainWindow.Show();

                // Initialize navigation
                InitializeNavigation();

                // Load initial view
                await LoadInitialView();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application start-up failed");
                MessageBox.Show($"Application failed to start: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            try
            {
                Log.Information("Application shutting down");
                await _host?.StopAsync();
                _host?.Dispose();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Error during application shutdown");
            }
            finally
            {
                Log.CloseAndFlush();
                base.OnExit(e);
            }
        }

        private static IHostBuilder CreateHostBuilder(string[] args)
        {
            return Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((context, config) =>
                {
                    config.SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                          .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                          .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json",
                              optional: true, reloadOnChange: true)
                          .AddEnvironmentVariables()
                          .AddCommandLine(args);
                })
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(context.Configuration, services);
                })
                .ConfigureLogging((context, logging) =>
                {
                    logging.ClearProviders();
                    logging.AddSerilog();
                });
        }

        private static void ConfigureServices(IConfiguration configuration, IServiceCollection services)
        {
            services.AddInfrastructure(configuration);

            ConfigureApplicationServices(services);

            ConfigureUIServices(services);

            RegisterViewModels(services);

            RegisterViews(services);

            services.AddAutoMapper(config =>
            {
                config.AddMaps(Application.AssemblyReference.Assembly);
            });

            //services.AddHttpClient();
        }

        private static void ConfigureApplicationServices(IServiceCollection services)
        {
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<IPasswordService, PasswordService>();

            // lead management
            services.AddScoped<ILeadService, LeadService>();

            // customer
            services.AddScoped<ICustomerService, CustomerService>();

            // opportunity
            services.AddScoped<IOpportunityService, OpportunityService>();

            // project
            services.AddScoped<IProjectService, ProjectService>();
        }

        private static void ConfigureUIServices(IServiceCollection services)
        {
            services.AddSingleton<INavigationService, NavigationService>();
            services.AddSingleton<CRM.UI.Services.Dialog.IDialogService, Services.Dialog.DialogService>();
            services.AddSingleton<IMessageService, MessageService>();
            services.AddSingleton<ISessionService, SessionService>();

        }

        private static void RegisterViewModels(IServiceCollection services)
        {
            services.AddTransient<MainWindowViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<DashboardView>();

            // lead mângement
            services.AddTransient<LeadItemViewModel>();
            services.AddTransient<LeadManagementViewModel>();
            services.AddTransient<AddLeadViewModel>();
            services.AddTransient<ConvertStageViewModel>();

            // customer management
            services.AddTransient<CustomerItemViewModel>();
            services.AddTransient<CustomerManagementViewModel>();
        }

        private static void RegisterViews(IServiceCollection services)
        {
            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();

            // lead management
            services.AddTransient<LeadManagementView>();
            services.AddTransient<AddLeadDialog>();
            services.AddTransient<ConvertDialog>();

            // customer management
            services.AddTransient<CustomerManagementView>();
        }

        private void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Information)
                .Enrich.FromLogContext()
                .WriteTo.File(
                    path: "logs/crm-.log",
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        private void InitializeNavigation()
        {
            var navigationService = _serviceProvider.GetRequiredService<INavigationService>();


        }

        private async Task LoadInitialView()
        {
            var navigationService = _serviceProvider.GetRequiredService<INavigationService>();
            //await navigationService.NavigateToAsync<DashboardViewModel>();
        }

        private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            Log.Error(e.Exception, "Unhandled exception occurred");

            MessageBox.Show(
                $"An unexpected error occurred: {e.Exception.Message}",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }
    }
}
