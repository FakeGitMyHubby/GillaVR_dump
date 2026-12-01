namespace UnityEngine.UIElements.StyleSheets;

internal struct ResolvedResourcePath : IEnumerator<nint>
{
	private readonly string <path>k__BackingField; //Field offset: 0x0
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
		 get { } //Length: 8
	}

	public string subAssetName
	{
		 get { } //Length: 8
	}

	public ResolvedResourcePath(string path, string subAssetName) { }

	public bool Equals(ResolvedResourcePath other) { }

	public bool get_hasSubAssetName() { }

	public bool get_isPathValid() { }

	public string get_path() { }

	public string get_subAssetName() { }

	public T LoadResource(float dpiScaling = null) { }

	public override string ToString() { }

}

