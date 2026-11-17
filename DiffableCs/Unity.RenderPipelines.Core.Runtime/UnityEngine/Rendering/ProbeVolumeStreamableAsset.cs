namespace UnityEngine.Rendering;

[MovedFrom(False, "UnityEngine.Rendering", "Unity.RenderPipelines.Core.Runtime", "ProbeVolumeBakingSet.StreamableAsset")]
internal class ProbeVolumeStreamableAsset
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<ScratchBufferPool> <>9__26_0; //Field offset: 0x8
		public static Predicate<ScratchBufferPool> <>9__27_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <AllocateScratchBuffer>b__26_0(ScratchBufferPool o) { }

		internal bool <ReleaseScratchBuffer>b__27_0(ScratchBufferPool o) { }

	}

	[FormerlySerializedAs("assetGUID")]
	[SerializeField]
	private string m_AssetGUID; //Field offset: 0x10
	[FormerlySerializedAs("streamableAssetPath")]
	[SerializeField]
	private string m_StreamableAssetPath; //Field offset: 0x18
	[FormerlySerializedAs("elementSize")]
	[SerializeField]
	private int m_ElementSize; //Field offset: 0x20
	[FormerlySerializedAs("streamableCellDescs")]
	[SerializeField]
	private SerializedDictionary<int, StreamableCellDesc> m_StreamableCellDescs; //Field offset: 0x28
	[SerializeField]
	private TextAsset m_Asset; //Field offset: 0x30
	private string m_FinalAssetPath; //Field offset: 0x38
	private FileHandle m_AssetFileHandle; //Field offset: 0x40

	public TextAsset asset
	{
		 get { } //Length: 8
	}

	public string assetGUID
	{
		 get { } //Length: 8
	}

	public int elementSize
	{
		 get { } //Length: 8
	}

	public SerializedDictionary<int, StreamableCellDesc> streamableCellDescs
	{
		 get { } //Length: 8
	}

	public ProbeVolumeStreamableAsset(string apvStreamingAssetsPath, SerializedDictionary<int, StreamableCellDesc> cellDescs, int elementSize, string bakingSetGUID, string assetGUID) { }

	public void CloseFile() { }

	public void Dispose() { }

	public bool FileExists() { }

	public TextAsset get_asset() { }

	public string get_assetGUID() { }

	public int get_elementSize() { }

	public SerializedDictionary<int, StreamableCellDesc> get_streamableCellDescs() { }

	public string GetAssetPath() { }

	public long GetFileSize() { }

	internal bool HasValidAssetReference() { }

	public bool IsOpen() { }

	public bool IsValid() { }

	public FileHandle OpenFile() { }

	internal void RefreshAssetPath() { }

}

