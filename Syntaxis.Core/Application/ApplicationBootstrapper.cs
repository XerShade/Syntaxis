using Autofac;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Reoria.Client.Core.Screens;
using Reoria.Client.Core.Services;
using Reoria.Client.Core.Services.Interfaces;
using Serilog;
using Serilog.Core;
using Serilog.Extensions.Logging;
using Syntaxis.Core.Application.Configuration;
using Syntaxis.Core.Enumerations;
using System.Diagnostics;
using System.Reflection;
using Screen = MonoGame.Extended.Screens.Screen;

namespace Syntaxis.Core.Application;

/// <summary>
/// Defines a class for bootstrapping an application.
/// </summary>
/// <param name="platform">The platform that the application is running on.</param>
/// <param name="args">The command-line arguments passed to the application.</param>
public class ApplicationBootstrapper(Platform platform, string[] args) : IDisposable
{
    /// <summary>
    /// Gets the platform that the application is running on.
    /// </summary>
    protected virtual Platform Platform { get; init; } = platform;
    /// <summary>
    /// Gets the command-line arguments passed to the application.
    /// </summary>
    protected virtual string[] Args { get; init; } = args;
    /// <summary>
    /// Gets the Autofac container builder.
    /// </summary>
    protected virtual ContainerBuilder Builder { get; init; } = new();
    /// <summary>
    /// Gets the Autofac lifetime scope to resolve services.
    /// </summary>
    protected virtual ILifetimeScope Scope { get; set; } = default!;
    /// <summary>
    /// Gets the application configuration.
    /// </summary>
    protected virtual IConfiguration Configuration { get; set; } = default!;

    /// <summary>
    /// Raised when the application configuration is created.
    /// </summary>
    public Action<ApplicationConfigurationBuilder>? OnCreateConfiguration { get; set; }
    /// <summary>
    /// Raised when the application logger factory is created.
    /// </summary>
    public Action<ILoggerFactory>? OnCreateLoggerFactory { get; set; }

    /// <inheritdoc />
    public void Dispose()
    {
        // Dispose the scope.
        this.Scope?.Dispose();
        
        // Suppress finalization calls to avoid double-disposing.
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Runs the application bootstrapper and returns the game service.
    /// </summary>
    /// <typeparam name="TGameService">The game service type to resolve.</typeparam>
    /// <returns>An instance of the game service.</returns>
    public virtual TGameService Run<TGameService>() where TGameService : class
    {
        // Start a stopwatch.
        Stopwatch stopwatch = Stopwatch.StartNew();

        // Initialize bootstrap logging.
        this.InitalizeBootstrapLogging().Information("Starting application bootstrap.");

        // Get the application configuration.
        this.Configuration = this.GetConfiguration();

        // Get the application logger factory.
        this.CreateLoggerFactory();

        // Configure the Autofac container.
        this.ConfigureContainer<TGameService>();

        // Create the lifetime scope.
        this.Scope = this.Builder.Build();

        // Stop the stopwatch and log the elapsed time.
        stopwatch.Stop();
        Log.Information("Application bootstrap completed in {Time}ms.", stopwatch.ElapsedMilliseconds);

        // Resolve the game service and return it.
        return this.Scope.Resolve<TGameService>();
    }

    /// <summary>
    /// Initializes the static Serilog logger for the application bootstrap phase.
    /// </summary>
    /// <returns>The configured Serilog logger.</returns>
    protected virtual Serilog.ILogger InitalizeBootstrapLogging()
    {
        // Close and flush any existing Serilog logger to prevent conflicts.
        Log.CloseAndFlush();

        // Create a new Serilog logger that only writes to the console.
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateLogger();

        // Return the configured Serilog logger.
        return Log.Logger;
    }

    /// <summary>
    /// Gets the configuration for the application.
    /// </summary>
    /// <returns>An instance of <see cref="IConfiguration"/>.</returns>
    /// <exception cref="InvalidOperationException">Raised when the configuration cannot be built.</exception>
    /// <remarks>
    /// This method builds the application configuration by:
    /// 1. Creating a new configuration builder
    /// 2. Adding default configuration sources (appsettings.json files)
    /// 3. Invoking bootstrap configuration phase participants
    /// 4. Adding command-line arguments
    /// 5. Building the final configuration
    /// </remarks>
    protected virtual IConfiguration GetConfiguration()
    {
        // Create a new configuration builder.
        ApplicationConfigurationBuilder builder = new();

        // Add the default configuration sources.
        _ = builder.AddConfigurationSource("appsettings.json", false, true);
        _ = builder.AddConfigurationSource("appsettings.logging.json", true, true);

        // Invoke the OnCreateConfiguration event.
        this.OnCreateConfiguration?.Invoke(builder);

        // Add command-line arguments to override configuration values.
        _ = builder.AddCommandLine(this.Args);

        // Build the configuration and return it.
        IConfiguration configuration = builder.Build() ?? throw new InvalidOperationException("Failed to build configuration.");

        // Regiseter the configuration into the container.
        _ = this.Builder.RegisterInstance(configuration)
            .As<IConfiguration>()
            .SingleInstance();

        // Return the configuration.
        return configuration;
    }

    /// <summary>
    /// Creates the logger factory for the application.
    /// </summary>
    /// <remarks>
    /// This method creates and configures the logger factory by:
    /// 1. Creating a new logger factory
    /// 2. Closing and flushing any existing Serilog logger
    /// 3. Creating a new Serilog logger based on configuration
    /// 4. Adding the Serilog provider to the logger factory
    /// 5. Invoking bootstrap logging phase participants for custom configuration
    /// </remarks>
    public virtual void CreateLoggerFactory()
    {
        // Create the logger factory.
        LoggerFactory loggerFactory = new();

        // Create a new Serilog logger based on application configuration.
        Logger logger = this.Configuration is not null
            ? new LoggerConfiguration()
                .ReadFrom.Configuration(this.Configuration)
                .CreateLogger()
            : new LoggerConfiguration()
                .WriteTo.Console()
                .CreateLogger();

        // Add the Serilog logger to the logger factory as a provider.
        loggerFactory.AddProvider(new SerilogLoggerProvider(logger));

        // Invoke the OnCreateLoggerFactory event.
        this.OnCreateLoggerFactory?.Invoke(loggerFactory);

        // Register the logger factory and logger type into the container.
        _ = this.Builder.RegisterInstance(loggerFactory)
            .As<ILoggerFactory>()
            .SingleInstance();
        _ = this.Builder.RegisterGeneric(typeof(Logger<>))
            .As(typeof(ILogger<>))
            .SingleInstance();
    }

    /// <summary>
    /// Configures the Autofac container for the application.
    /// </summary>
    /// <typeparam name="TGameService">The game service type to add to the container.</typeparam>
    protected virtual void ConfigureContainer<TGameService>() where TGameService : class
    {
        // Register Autofac modules.
        _ = this.Builder.RegisterAssemblyModules(Assembly.GetExecutingAssembly());

        // Register the platform service into the container.
        _ = this.Builder.Register(_ => this.Platform).Keyed<Platform>("Platform").As<Platform>();

        // Register the command-line arguments into the container.
        _ = this.Builder.Register(_ => this.Args).Keyed<string[]>("CommandLineArgs").As<string[]>();

        // Register the game service into the container.
        _ = this.Builder.RegisterType<TGameService>()
            .As<TGameService>()
            .SingleInstance();

        // Temporarily register game services.
        this.RegisterServices();
    }

    /// <summary>
    /// Register services temporarily.
    /// </summary>
    protected virtual void RegisterServices()
    {
        // Todo: None of this is going to remain here.
        _ = this.Builder.RegisterType<GraphicsDeviceService>()
            .As<IGraphicsDeviceService>()
            .SingleInstance();
        _ = this.Builder.RegisterType<ContentManagerService>()
            .As<IContentManagerService>()
            .SingleInstance();
        _ = this.Builder.RegisterType<SpriteBatchService>()
            .As<ISpriteBatchService>()
            .SingleInstance();
        _ = this.Builder.RegisterType<CameraService>()
            .As<ICameraService>()
            .SingleInstance();
        _ = this.Builder.RegisterType<ScreenService>()
            .As<IScreenService>()
            .SingleInstance();
        _ = this.Builder.RegisterType<MainMenuScreen>()
            .As<Screen>()
            .InstancePerLifetimeScope();
        _ = this.Builder.RegisterType<InGameScreen>()
            .As<Screen>()
            .InstancePerLifetimeScope();
    }
}