using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Scrutor.Tests;

public class KeyedDecorationTests : TestBase
{
    [Fact]
    public void CanDecorateKeyedServiceUsingPublicWithTypeStrategy()
    {
        var provider = ConfigureProvider(services =>
        {
            services.AddKeyedSingleton<IKeyedDecoratedService, KeyedDecorated>("key1");
            services.AddKeyedSingleton<IKeyedDecoratedService, OtherKeyedDecorated>("key2");

            services.Decorate(DecorationStrategy.WithType(typeof(IKeyedDecoratedService), "key1", typeof(KeyedDecorator)));
        });

        var decoratedInstance = provider.GetRequiredKeyedService<IKeyedDecoratedService>("key1");
        var decorator = Assert.IsType<KeyedDecorator>(decoratedInstance);
        Assert.IsType<KeyedDecorated>(decorator.Inner);

        var undecoratedInstance = provider.GetRequiredKeyedService<IKeyedDecoratedService>("key2");
        Assert.IsType<OtherKeyedDecorated>(undecoratedInstance);
    }

    [Fact]
    public void TryDecorateKeyedServiceUsingPublicWithTypeStrategyReturnsTrueWhenMatched()
    {
        var services = new ServiceCollection();
        services.AddKeyedSingleton<IKeyedDecoratedService, KeyedDecorated>("key1");

        var wasDecorated = services.TryDecorate(DecorationStrategy.WithType(typeof(IKeyedDecoratedService), "key1", typeof(KeyedDecorator)));

        Assert.True(wasDecorated);
    }

    #region Mocks

    public interface IKeyedDecoratedService { }

    public class KeyedDecorated : IKeyedDecoratedService { }

    public class OtherKeyedDecorated : IKeyedDecoratedService { }

    public class KeyedDecorator : IKeyedDecoratedService
    {
        public KeyedDecorator(IKeyedDecoratedService inner)
        {
            Inner = inner;
        }

        public IKeyedDecoratedService Inner { get; }
    }

    #endregion
}
