using System.Reflection;
using Api.Commons.Extentions;
using Application.Commons.Mappers.Implementations;
using Application.Trips.GpxFile.Services;
using Infrastructure.Commons.Parsers;
using Scrutor;

namespace Api.DI;

internal static partial class DIextentions
{
    private static readonly string[] sourceArray = ["Application", "Infrastructure", "Domain", "Api"];

    public static IServiceCollection InjectServices(this IServiceCollection services)
    {
        var assemblies = sourceArray
            .Select(Assembly.Load)
            .ToArray();

        return services
            .AddHttpContextAccessor()
            .InjectServices(assemblies)
            .InjectMappers()
            .InjectParsers();
    }

    private static IServiceCollection InjectParsers(this IServiceCollection services)
    {
        return services.AddScoped<IGpxParser, GpxParser>();
    }

    private static IServiceCollection InjectMappers(this IServiceCollection services)
    {
        services.AddScoped<PeakMapper>();
        services.AddScoped<RegionMapper>();
        return services;
    }

    private static IServiceCollection InjectServices(this IServiceCollection services, Assembly[] targetAssemblies)
    {
        return services.Scan(scan =>
        {
            ScanMarked<IService>(scan, targetAssemblies, type => type.GetServiceInterfaces(), singleton: false);
            ScanMarked<ISingletonService>(scan, targetAssemblies, type => type.GetServiceInterfaces(), singleton: true);
            ScanMarked<IScopedStorage>(scan, targetAssemblies, type => type.GetStorageInterfaces(), singleton: false);
            ScanMarked<IStorage>(scan, targetAssemblies, type => type.GetStorageInterfaces(), singleton: true);
        });
    }

    private static void ScanMarked<TMarker>(
        ITypeSourceSelector scan,
        Assembly[] targetAssemblies,
        Func<Type, IEnumerable<Type>> interfaceSelector,
        bool singleton
    )
    {
        var lifetime = scan
            .FromAssemblies(targetAssemblies)
            .AddClasses(
                classes =>
                    classes
                        .AssignableTo<TMarker>()
                        .WithoutDecorators(),
                publicOnly: false
            )
            .As(interfaceSelector);

        if (singleton)
        {
            lifetime.WithSingletonLifetime();
        }
        else
        {
            lifetime.WithScopedLifetime();
        }
    }
}
