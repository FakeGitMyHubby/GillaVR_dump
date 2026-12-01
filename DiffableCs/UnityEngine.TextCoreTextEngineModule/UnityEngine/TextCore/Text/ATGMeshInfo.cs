namespace UnityEngine.TextCore.Text;

internal struct ATGMeshInfo
{
	private nint m_TextElementInfosPtr; //Field offset: 0x0
	private int m_TextElementCount; //Field offset: 0x8
	public EntityId textAssetId; //Field offset: 0x10

	public Span<NativeTextElementInfo> textElementInfos
	{
		 get { } //Length: 104
	}

	public Span<NativeTextElementInfo> get_textElementInfos() { }

}

