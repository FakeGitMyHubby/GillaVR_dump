namespace Fusion;

public class NetworkAssetSourceAssetBundle`1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	public string AssetBundleName; //Field offset: 0x0
	public string AssetName; //Field offset: 0x0
	public string NestedAssetName; //Field offset: 0x0
	private object _state; //Field offset: 0x0
	private int _acquireCount; //Field offset: 0x0

	public string Description
	{
		 get { } //Length: 392
	}

	public bool IsCompleted
	{
		 get { } //Length: 140
	}

	public NetworkAssetSourceAssetBundle`1() { }

	public void Acquire(bool synchronous) { }

	public string get_Description() { }

	public bool get_IsCompleted() { }

	private static AssetBundle GetAssetBundle(string bundleName) { }

	private void LoadInternal(bool synchronous) { }

	public void Release() { }

	private void UnloadInternal() { }

	private T ValidateResult(object result) { }

	public T WaitForResult() { }

}

