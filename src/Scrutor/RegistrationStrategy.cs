using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Scrutor;

public abstract class RegistrationStrategy
{
    /// <summary>
    /// Skips registrations for services that already exists, using <see cref="SkipBehavior.Default"/>.
    /// </summary>
    public static readonly RegistrationStrategy Skip = new SkipRegistrationStrategy(SkipBehavior.Default);

    /// <summary>
    /// Appends a new registration for existing services.
    /// </summary>
    public static readonly RegistrationStrategy Append = new AppendRegistrationStrategy();

    /// <summary>
    /// Throws when trying to register an existing service.
    /// </summary>
    public static readonly RegistrationStrategy Throw = new ThrowRegistrationStrategy();

    /// <summary>
    /// Skips registrations for services that already exists, based on the specified <see cref="SkipBehavior"/>.
    /// </summary>
    /// <param name="behavior">The behavior to use when skipping services.</param>
    /// <remarks>
    /// This is called <c>SkipBy</c>, and not <c>Skip</c>, because <see cref="Skip"/> is a field,
    /// and C# doesn't allow a field and a method to share the same name.
    /// </remarks>
    public static RegistrationStrategy SkipBy(SkipBehavior behavior)
    {
        return new SkipRegistrationStrategy(behavior);
    }

    /// <summary>
    /// Replaces existing service registrations using <see cref="ReplacementBehavior.Default"/>.
    /// </summary>
    public static RegistrationStrategy Replace()
    {
        return Replace(ReplacementBehavior.Default);
    }

    /// <summary>
    /// Replaces existing service registrations based on the specified <see cref="ReplacementBehavior"/>.
    /// </summary>
    /// <param name="behavior">The behavior to use when replacing services.</param>
    public static RegistrationStrategy Replace(ReplacementBehavior behavior)
    {
        return new ReplaceRegistrationStrategy(behavior);
    }

    /// <summary>
    /// Applies the the <see cref="ServiceDescriptor"/> to the <see cref="IServiceCollection"/>.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <param name="descriptor">The descriptor to apply.</param>
    public abstract void Apply(IServiceCollection services, ServiceDescriptor descriptor);

    private sealed class SkipRegistrationStrategy : RegistrationStrategy
    {
        public SkipRegistrationStrategy(SkipBehavior behavior)
        {
            Behavior = behavior;
        }

        private SkipBehavior Behavior { get; }

        public override void Apply(IServiceCollection services, ServiceDescriptor descriptor)
        {
            var behavior = Behavior;

            if (behavior == SkipBehavior.Default)
            {
                behavior = SkipBehavior.ServiceType;
            }

            // Descriptors without an implementation type, i.e. the ones created by
            // AsSelfWithInterfaces, can't be told apart by implementation type, so
            // they fall back to skipping by service type.
            if (behavior.HasFlag(SkipBehavior.ImplementationType) && descriptor.GetImplementationType() is not null)
            {
                if (!services.HasRegistration(descriptor))
                {
                    services.Add(descriptor);
                }

                return;
            }

            services.TryAdd(descriptor);
        }
    }

    private sealed class AppendRegistrationStrategy : RegistrationStrategy
    {
        public override void Apply(IServiceCollection services, ServiceDescriptor descriptor) => services.Add(descriptor);
    }

    private sealed class ThrowRegistrationStrategy : RegistrationStrategy
    {
        public override void Apply(IServiceCollection services, ServiceDescriptor descriptor)
        {
            if (services.HasRegistration(descriptor.ServiceType))
            {
                throw new DuplicateTypeRegistrationException(descriptor.ServiceType);
            }

            services.Add(descriptor);
        }
    }

    private sealed class ReplaceRegistrationStrategy : RegistrationStrategy
    {
        public ReplaceRegistrationStrategy(ReplacementBehavior behavior)
        {
            Behavior = behavior;
        }

        private ReplacementBehavior Behavior { get; }

        public override void Apply(IServiceCollection services, ServiceDescriptor descriptor)
        {
            var behavior = Behavior;

            if (behavior == ReplacementBehavior.Default)
            {
                behavior = ReplacementBehavior.ServiceType;
            }

            if (behavior.HasFlag(ReplacementBehavior.ServiceType))
            {
                for (var i = services.Count - 1; i >= 0; i--)
                {
                    if (services[i].ServiceType == descriptor.ServiceType)
                    {
                        services.RemoveAt(i);
                    }
                }
            }

            if (behavior.HasFlag(ReplacementBehavior.ImplementationType))
            {
                for (var i = services.Count - 1; i >= 0; i--)
                {
                    if (services[i].ImplementationType == descriptor.ImplementationType)
                    {
                        services.RemoveAt(i);
                    }
                }
            }

            services.Add(descriptor);
        }
    }
}
