namespace Architecture.Tests;

public class StorageConventionTests
{
    // Storage implementations are named by role (*Storage), regardless of whether they're scoped or singleton.
    [Fact]
    public void Every_storage_implementation_ends_with_Storage()
    {
        var misnamed = ProductionTypes
            .StorageImplementations.Where(type => !type.Name.EndsWith("Storage", StringComparison.Ordinal))
            .ToArray();

        Assert.True(
            misnamed.Length == 0,
            $"Storage implementations not named *Storage:{Environment.NewLine}{misnamed.Describe()}"
        );
    }
}
