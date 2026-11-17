namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/ATGMeshInfo.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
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

