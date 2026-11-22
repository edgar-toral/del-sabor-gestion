namespace DelSabor.Application;

/// <summary>Identifies the application layer assembly for composition and tests.</summary>
public sealed class AssemblyMarker
{
    public static Type DomainAssemblyMarker => typeof(DelSabor.Domain.AssemblyMarker);
}
