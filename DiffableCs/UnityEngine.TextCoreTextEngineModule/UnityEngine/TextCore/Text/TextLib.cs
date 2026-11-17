namespace UnityEngine.TextCore.Text;

[NativeHeader("Modules/TextCoreTextEngine/Native/TextLib.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "Unity.UIElements.PlayModeTests", "UnityEngine.IMGUIModule"})]
internal class TextLib
{
	public struct Enumerator
	{
		private readonly RenderedText m_Source; //Field offset: 0x0
		private int m_Stage; //Field offset: 0x20
		private int m_StageIndex; //Field offset: 0x24
		private char m_Current; //Field offset: 0x28

		public char Current
		{
			 get { } //Length: 8
		}

		public Enumerator(in RenderedText source) { }

		public char get_Current() { }

		public bool MoveNext() { }

	}

	private readonly nint m_Ptr; //Field offset: 0x10

	public TextLib(byte[] icuData) { }

	[NativeMethod(Name = "TextLib::FindIntersectingLink")]
	public static int FindIntersectingLink(Vector2 point, nint textGenerationInfo) { }

	private static int FindIntersectingLink_Injected(in Vector2 point, nint textGenerationInfo) { }

	public NativeTextInfo GenerateText(NativeTextGenerationSettings settings, nint textGenerationInfo, ref bool wasCached) { }

	[NativeMethod(Name = "TextLib::GenerateTextMesh", IsThreadSafe = True)]
	private NativeTextInfo GenerateTextInternal(NativeTextGenerationSettings settings, nint textGenerationInfo, ref bool uvsAreGenerated) { }

	private static void GenerateTextInternal_Injected(nint _unity_self, in NativeTextGenerationSettings settings, nint textGenerationInfo, ref bool uvsAreGenerated, out NativeTextInfo ret) { }

	[NativeMethod(Name = "TextLib::GetCharacterCount")]
	public static int GetCharacterCount(nint textGenerationInfo) { }

	private static nint GetInstance(byte[] icuData) { }

	private static nint GetInstance_Injected(ref ManagedSpanWrapper icuData) { }

	public bool HasMissingGlyphs(NativeTextInfo textInfo, ref Dictionary<EntityId, HashSet<uint>> missingGlyphsPerFontAsset) { }

	[NativeMethod(Name = "TextLib::IsMainDirectionRTL")]
	public static bool IsMainDirectionRTL(nint textGenerationInfo) { }

	[NativeMethod(Name = "TextLib::MeasureText")]
	public Vector2 MeasureText(NativeTextGenerationSettings settings, nint textGenerationInfo) { }

	private static void MeasureText_Injected(nint _unity_self, in NativeTextGenerationSettings settings, nint textGenerationInfo, out Vector2 ret) { }

	public void ProcessMeshInfos(NativeTextInfo textInfo, NativeTextGenerationSettings settings, ref List<List<List<int>>> textElementIndicesByMesh, ref List<bool> hasMultipleColorsByMesh, bool uvsAreGenerated) { }

	[NativeMethod(IsThreadSafe = True)]
	public void ShapeText(NativeTextGenerationSettings settings, nint textGenerationInfo) { }

	private static void ShapeText_Injected(nint _unity_self, in NativeTextGenerationSettings settings, nint textGenerationInfo) { }

}

