namespace DelSabor.UnitTests;

public sealed class ArchitectureTests
{
    [Fact]
    public void ApplicationAssemblyReferencesDomainAssembly()
    {
        _ = DelSabor.Application.AssemblyMarker.DomainAssemblyMarker;
        var applicationAssembly = typeof(DelSabor.Application.AssemblyMarker).Assembly;
        var referencedAssemblies = applicationAssembly.GetReferencedAssemblies();

        Assert.Contains(referencedAssemblies, assembly => assembly.Name == "DelSabor.Domain");
    }
}
