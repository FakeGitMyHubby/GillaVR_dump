namespace Fusion;

public static class FusionPlatform
{
	public static readonly FusionScriptingBackend CurrentBackend; //Field offset: 0x0
	public static readonly bool IsWebGL; //Field offset: 0x4

	private static FusionPlatform() { }

	public static T GetAnyAssemblyAttribute(IReadOnlyList<Assembly> assemblies) { }

	public static T GetAnyLoadedAssemblyAttribute() { }

	public static T[] GetAssemblyAttributes(IReadOnlyList<Assembly> assemblies) { }

	public static IReadOnlyList<Assembly> GetLoadedAssemblies() { }

	public static T[] GetLoadedAssemblyAttributes() { }

	public static string GetLoadedPath(Assembly assembly) { }

}

