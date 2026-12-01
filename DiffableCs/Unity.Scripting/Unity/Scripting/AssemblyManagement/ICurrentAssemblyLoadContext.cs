namespace Unity.Scripting.AssemblyManagement;

internal interface ICurrentAssemblyLoadContext
{
	private static ICurrentAssemblyLoadContext <Instance>k__BackingField; //Field offset: 0x0

	public static ICurrentAssemblyLoadContext Instance
	{
		 get { } //Length: 72
		internal set { } //Length: 88
	}

	public static ICurrentAssemblyLoadContext get_Instance() { }

	public IReadOnlyList<Assembly> GetLoadedAssemblies() { }

	internal bool IsAssemblyInUserCodeALC(Assembly assembly) { }

	public Assembly LoadFromPath(string assemblyPath) { }

	public Assembly LoadFromStream(Stream assemblyStream, Stream symbolsStream) { }

	internal static void set_Instance(ICurrentAssemblyLoadContext value) { }

}

