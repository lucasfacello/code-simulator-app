using System.Diagnostics.CodeAnalysis;
using Assembly.Abstractions;
using Assembly.Loader;
using CodeSimulator.BusinessLogic;
using CodeSimulator.BusinessLogic.Attribute;
using CodeSimulator.BusinessLogic.Attribute.Validator;
using CodeSimulator.BusinessLogic.Class;
using CodeSimulator.BusinessLogic.Class.Validator;
using CodeSimulator.BusinessLogic.DataType;
using CodeSimulator.BusinessLogic.Interface;
using CodeSimulator.BusinessLogic.Interface.Validator;
using CodeSimulator.BusinessLogic.Key;
using CodeSimulator.BusinessLogic.LocalVariable;
using CodeSimulator.BusinessLogic.LocalVariable.Validator;
using CodeSimulator.BusinessLogic.MethodExecution;
using CodeSimulator.BusinessLogic.MethodExecution.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation;
using CodeSimulator.BusinessLogic.MethodImplementation.Validator;
using CodeSimulator.BusinessLogic.MethodImplementation.ValidatorFactory;
using CodeSimulator.BusinessLogic.MethodImplementation.ValidatorStrategy;
using CodeSimulator.BusinessLogic.MethodSignature;
using CodeSimulator.BusinessLogic.MethodSignature.Validator;
using CodeSimulator.BusinessLogic.Namespace;
using CodeSimulator.BusinessLogic.Namespace.Validator;
using CodeSimulator.BusinessLogic.Parameter;
using CodeSimulator.BusinessLogic.Parameter.Validator;
using CodeSimulator.BusinessLogic.Validators;
using CodeSimulator.Persistence;
using CodeSimulator.Repository;
using CodeSimulator.Repository.Abstractions;
using CodeSimulator.WebApi.Filters;
using Microsoft.EntityFrameworkCore;

namespace CodeSimulator.WebApi;
[ExcludeFromCodeCoverage]
public static class ServiceCollectionExtensions
{
    public static void ConfigureCors(
        this IServiceCollection services,
        IConfiguration config)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontendApp", policy =>
                policy.WithOrigins(
                        config["Frontend:Url1"] ?? "http://localhost:4200",
                        config["Frontend:Url2"] ?? "http://localhost:8080")
                    .AllowAnyHeader()
                    .AllowAnyMethod());
        });
    }

    public static void AddApplicationServices(this IServiceCollection services)
    {
        // Business logic registrations
        services.AddScoped<IClassEntityLogic, ClassEntityLogic>();
        services.AddScoped<IInterfaceEntityLogic, InterfaceEntityLogic>();
        services.AddScoped<IDataTypeEntityLogic, DataTypeEntityLogic>();
        services.AddScoped<IAttributeEntityLogic, AttributeEntityLogic>();
        services.AddScoped<ILocalVariableEntityLogic, LocalVariableEntityLogic>();
        services.AddScoped<IParameterEntityLogic, ParameterEntityLogic>();

        // Validators
        services.AddScoped<IClassEntityValidator, ClassEntityValidator>();
        services.AddScoped<IInterfaceEntityValidator, InterfaceEntityValidator>();
        services.AddScoped<IAttributeEntityValidator, AttributeEntityValidator>();
        services.AddScoped<ILocalVariableEntityValidator, LocalVariableEntityValidator>();
        services.AddScoped<IParameterEntityValidator, ParameterEntityValidator>();
        services.AddScoped<IEntityValidators, EntityValidators>();

        // Method execution
        services.AddScoped<IMethodExecutionLogic, MethodExecutionLogic>();
        services.AddScoped<IMethodExecutionValidator, MethodExecutionValidator>();

        // Method implementation strategies & factory
        services.AddScoped<IMethodImplementationEntityLogic, MethodImplementationEntityLogic>();
        services.AddScoped<IMethodImplementationEntityRepository, MethodImplementationEntityRepository>();
        services.AddScoped<IMethodImplementationEntityValidator, MethodImplementationEntityValidator>();
        services.AddScoped<IMethodInheritanceValidationStrategy, RegularMethodValidationStrategy>();
        services.AddScoped<IMethodInheritanceValidationStrategy, VirtualMethodValidationStrategy>();
        services.AddScoped<IMethodInheritanceValidationStrategy, OverrideMethodValidationStrategy>();
        services.AddScoped<IMethodInheritanceValidationStrategy, SealedMethodValidationStrategy>();
        services.AddScoped<IMethodInheritanceValidationStrategy, AbstractMethodValidationStrategy>();
        services.AddScoped<MethodInheritanceValidationFactory>();

        // Method signature
        services.AddScoped<IMethodSignatureEntityLogic, MethodSignatureEntityLogic>();
        services.AddScoped<IMethodSignatureEntityValidator, MethodSignatureEntityValidator>();

        // Namespace
        services.AddScoped<INamespaceEntityLogic, NamespaceEntityLogic>();
        services.AddScoped<INamespaceEntityValidator, NamespaceEntityValidator>();

        // Key
        services.AddScoped<IKeyEntityValidator, KeyEntityValidator>();
    }

    public static void AddPersistenceServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connString = configuration.GetConnectionString("CodeSimulator")
                         ?? throw new InvalidOperationException("Connection string 'CodeSimulator' not found.");

        services.AddDbContext<DbContext, CodeSimulatorDbContext>(
            opts => opts.UseSqlServer(connString));

        services.AddScoped(typeof(IRepository<>), typeof(RepositoryBase<>));

        // Persistence repositories
        services.AddScoped<IClassEntityRepository, ClassEntityRepository>();
        services.AddScoped<IInterfaceEntityRepository, InterfaceEntityRepository>();
        services.AddScoped<IDataTypeEntityRepository, DataTypeEntityRepository>();
        services.AddScoped<IAttributeEntityRepository, AttributeEntityRepository>();
        services.AddScoped<IMethodImplementationEntityRepository, MethodImplementationEntityRepository>();
        services.AddScoped<IMethodSignatureEntityRepository, MethodSignatureEntityRepository>();
        services.AddScoped<INamespaceEntityRepository, NamespaceEntityRepository>();
    }

    public static void AddPluginServices(this IServiceCollection services)
    {
        var pluginFolder = Path.Combine(AppContext.BaseDirectory, "Plugins");
        Directory.CreateDirectory(pluginFolder);

        services.AddSingleton<IPluginLoader<IResponseTransformer>>(_ =>
            new PluginLoader<IResponseTransformer>(pluginFolder));
    }

    public static void AddWebApiServices(this IServiceCollection services)
    {
        services.AddControllers(options =>
            {
                options.Filters.Add<ExceptionFilter>();
            })
            .ConfigureApiBehaviorOptions(opts =>
            {
                opts.SuppressModelStateInvalidFilter = true;
            });
    }
}
