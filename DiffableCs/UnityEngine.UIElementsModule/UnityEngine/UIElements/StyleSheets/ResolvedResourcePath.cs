namespace UnityEngine.UIElements.StyleSheets;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct ResolvedResourcePath : TValue
{
	[CompilerGenerated]
	private readonly string <path>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <subAssetName>k__BackingField; //Field offset: 0x8

	public bool hasSubAssetName
	{
		 get { } //Length: 32
	}

	public bool isPathValid
	{
		 get { } //Length: 32
	}

	public string path
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public string subAssetName
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
	}

	public ResolvedResourcePath(string path, string subAssetName) { }

	public bool Equals(ResolvedResourcePath other) { }

	public bool get_hasSubAssetName() { }

	public bool get_isPathValid() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_path() { }

	[CompilerGenerated]
	[IsReadOnly]
	public string get_subAssetName() { }

	public T LoadResource(float dpiScaling = null) { }

	public override string ToString() { }

}

