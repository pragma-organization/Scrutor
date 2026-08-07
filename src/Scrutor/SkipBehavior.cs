using System;

namespace Scrutor;

[Flags]
public enum SkipBehavior
{
    /// <summary>
    /// Skip existing services by service type.
    /// </summary>
    Default = 0,

    /// <summary>
    /// Skip existing services by service type (default).
    /// </summary>
    ServiceType = 1,

    /// <summary>
    /// Skip existing services by service- and implementation type. A service
    /// is only skipped if the same service type is already registered with
    /// the same implementation type.
    /// </summary>
    ImplementationType = 2
}
