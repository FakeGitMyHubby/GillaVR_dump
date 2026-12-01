namespace Fusion;

public class FusionGlobalScriptableObjectResourceAttribute : FusionGlobalScriptableObjectSourceAttribute
{
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Action<AsyncOperation> <>9__12_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal void <UnloadInternal>b__12_0(AsyncOperation op) { }

	}

	private sealed class <>c__DisplayClass11_0
	{
		public Object instance; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal void <HandleInstance>b__0(FusionGlobalScriptableObject x) { }

	}

	private sealed class <>c__DisplayClass11_1
	{
		public Object clone; //Field offset: 0x10

		public <>c__DisplayClass11_1() { }

		internal void <HandleInstance>b__1(FusionGlobalScriptableObject x) { }

	}

	private readonly string <ResourcePath>k__BackingField; //Field offset: 0x20
	private bool <InstantiateIfLoadedInEditor>k__BackingField; //Field offset: 0x28

	public bool InstantiateIfLoadedInEditor
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string ResourcePath
	{
		 get { } //Length: 8
	}

	public FusionGlobalScriptableObjectResourceAttribute(Type objectType, string resourcePath = null) { }

	public bool get_InstantiateIfLoadedInEditor() { }

	public string get_ResourcePath() { }

	private string GetResourcePath(Type type, FusionGlobalScriptableObjectAttribute attribute) { }

	private FusionGlobalScriptableObjectLoadResult HandleInstance(Object instance) { }

	public override FusionGlobalScriptableObjectLoadResult Load(Type type) { }

	public override Task<FusionGlobalScriptableObjectLoadResult> LoadAsync(Type type) { }

	public void set_InstantiateIfLoadedInEditor(bool value) { }

}

