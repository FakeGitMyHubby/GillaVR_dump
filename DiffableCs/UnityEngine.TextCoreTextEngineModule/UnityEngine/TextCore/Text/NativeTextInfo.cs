namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextInfo.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
internal struct NativeTextInfo
{
	private nint m_MeshInfosPtr; //Field offset: 0x0
	public int meshInfoCount; //Field offset: 0x8
	public int totalWidth; //Field offset: 0xC
	public int totalHeight; //Field offset: 0x10
	public bool isElided; //Field offset: 0x14

	public Span<ATGMeshInfo> meshInfos
	{
		 get { } //Length: 92
	}

	public Span<ATGMeshInfo> get_meshInfos() { }

}

