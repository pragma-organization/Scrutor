using System;
using Microsoft.Extensions.DependencyInjection;

namespace Scrutor;

public abstract class DecorationStrategy
{
    protected DecorationStrategy(Type serviceType, string? serviceKey)
    {
        ServiceType = serviceType;
        ServiceKey = serviceKey;
    }

    public Type ServiceType { get; }

    public string? ServiceKey { get; }

    public virtual bool CanDecorate(ServiceDescriptor descriptor) =>
        // object.Equals is used to support decorating services with object keys (e.g., KeyedService.AnyKey).
        Equals(ServiceKey, descriptor.ServiceKey) && CanDecorate(descriptor.ServiceType);

    protected abstract bool CanDecorate(Type serviceType);

    public abstract Func<IServiceProvider, object?, object> CreateDecorator(Type serviceType, string serviceKey);

    /// <summary>
    /// Creates a <see cref="DecorationStrategy"/> for decorating services of the specified
    /// <paramref name="serviceType"/> and <paramref name="serviceKey"/> using <paramref name="decoratorType"/>.
    /// The resulting strategy can be passed directly to the <c>Decorate(DecorationStrategy)</c> and
    /// <c>TryDecorate(DecorationStrategy)</c> extension methods, including for keyed services, without
    /// requiring reflection against non-public members.
    /// </summary>
    /// <param name="serviceType">The type of service to decorate.</param>
    /// <param name="serviceKey">The key of the keyed service to decorate, or <see langword="null"/> to target a non-keyed service.</param>
    /// <param name="decoratorType">The type used to decorate matching services.</param>
    public static DecorationStrategy WithType(Type serviceType, string? serviceKey, Type decoratorType) =>
        Create(serviceType, serviceKey, decoratorType, decoratorFactory: null);

    internal static DecorationStrategy WithFactory(Type serviceType, string? serviceKey, Func<object, IServiceProvider, object> decoratorFactory) =>
        Create(serviceType, serviceKey, decoratorType: null, decoratorFactory);

    protected static Func<IServiceProvider, object?, object> TypeDecorator(Type serviceType, string serviceKey, Type decoratorType)
    {
        return (serviceProvider, _) =>
        {
            var instanceToDecorate = serviceProvider.GetRequiredKeyedService(serviceType, serviceKey);
            return ActivatorUtilities.CreateInstance(serviceProvider, decoratorType, instanceToDecorate);
        };
    }

    protected static Func<IServiceProvider, object?, object> FactoryDecorator(Type serviceType, string serviceKey, Func<object, IServiceProvider, object> decoratorFactory) => (serviceProvider, _) =>
    {
        var instanceToDecorate = serviceProvider.GetRequiredKeyedService(serviceType, serviceKey);
        return decoratorFactory(instanceToDecorate, serviceProvider);
    };

    private static DecorationStrategy Create(Type serviceType, string? serviceKey, Type? decoratorType, Func<object, IServiceProvider, object>? decoratorFactory)
    {
        if (serviceType.IsOpenGeneric())
        {
            return new OpenGenericDecorationStrategy(serviceType, serviceKey, decoratorType, decoratorFactory);
        }

        return new ClosedTypeDecorationStrategy(serviceType, serviceKey, decoratorType, decoratorFactory);
    }
}
