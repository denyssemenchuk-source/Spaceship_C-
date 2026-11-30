using Tests.Common;
using Xunit;

namespace Api.Tests.Integration;

/// <summary>
/// All integration test classes share one web factory (and therefore one PostgreSQL container).
/// Classes of one collection run sequentially, so they do not interfere with each other.
/// </summary>
[CollectionDefinition(Name)]
public class IntegrationTestCollection : ICollectionFixture<IntegrationTestWebFactory>
{
    public const string Name = "Integration tests";
}
