using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor;

internal static class ServiceCollectionExtensions
{
    public static bool HasRegistration(this IServiceCollection services, Type serviceType)
    {
        return services.Any(x => x.ServiceType == serviceType);
    }

    public static bool HasRegistration(this IServiceCollection services, ServiceDescriptor descriptor)
    {
        var implementationType = descriptor.GetImplementationType();

        return services.Any(x => x.ServiceType == descriptor.ServiceType
            && Equals(x.ServiceKey, descriptor.ServiceKey)
            && x.GetImplementationType() == implementationType);
    }
}
