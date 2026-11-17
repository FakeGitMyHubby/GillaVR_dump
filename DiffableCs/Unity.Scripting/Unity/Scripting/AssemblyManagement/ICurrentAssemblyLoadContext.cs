namespace Unity.Scripting.AssemblyManagement;

[NullableContext(1)]
internal interface ICurrentAssemblyLoadContext
{
	[CompilerGenerated]
	[Nullable(2)]
	private static ICurrentAssemblyLoadContext <Instance>k__BackingField; //Field offset: 0x0

	[Nullable(2)]
	public static ICurrentAssemblyLoadContext Instance
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 72
		[CompilerGenerated]
		[NullableContext(2)]
		internal set { } //Length: 88
	}

	[CompilerGenerated]
	[NullableContext(2)]
	public static ICurrentAssemblyLoadContext get_Instance() { }

	public IReadOnlyList<Assembly> GetLoadedAssemblies() { }

	internal bool IsAssemblyInUserCodeALC(Assembly assembly) { }

	public Assembly LoadFromPath(string assemblyPath) { }

	public Assembly LoadFromStream(Stream assemblyStream, Stream symbolsStream) { }

	[CompilerGenerated]
	[NullableContext(2)]
	internal static void set_Instance(ICurrentAssemblyLoadContext value) { }

}

