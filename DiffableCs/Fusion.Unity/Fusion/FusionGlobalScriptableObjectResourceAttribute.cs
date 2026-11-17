namespace Fusion;

[Preserve]
public class FusionGlobalScriptableObjectResourceAttribute : FusionGlobalScriptableObjectSourceAttribute
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Action<AsyncOperation> <>9__12_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <UnloadInternal>b__12_0(AsyncOperation op) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public Object instance; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <HandleInstance>b__0(FusionGlobalScriptableObject x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		public Object clone; //Field offset: 0x10

		public <>c__DisplayClass11_1() { }

		internal void <HandleInstance>b__1(FusionGlobalScriptableObject x) { }

	}

	[CompilerGenerated]
	private readonly string <ResourcePath>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <InstantiateIfLoadedInEditor>k__BackingField; //Field offset: 0x28

	public bool InstantiateIfLoadedInEditor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string ResourcePath
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public FusionGlobalScriptableObjectResourceAttribute(Type objectType, string resourcePath = null) { }

	[CompilerGenerated]
	public bool get_InstantiateIfLoadedInEditor() { }

	[CompilerGenerated]
	public string get_ResourcePath() { }

	private string GetResourcePath(Type type, FusionGlobalScriptableObjectAttribute attribute) { }

	private FusionGlobalScriptableObjectLoadResult HandleInstance(Object instance) { }

	public override FusionGlobalScriptableObjectLoadResult Load(Type type) { }

	public override Task<FusionGlobalScriptableObjectLoadResult> LoadAsync(Type type) { }

	[CompilerGenerated]
	public void set_InstantiateIfLoadedInEditor(bool value) { }

}

