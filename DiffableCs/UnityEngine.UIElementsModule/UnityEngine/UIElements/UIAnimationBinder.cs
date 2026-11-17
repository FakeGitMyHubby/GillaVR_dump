namespace UnityEngine.UIElements;

[NativeHeader("Modules/UIElements/Core/Native/UIAnimationBinder.h")]
internal sealed class UIAnimationBinder : Object, T
{
	private struct Manager
	{
		public struct NativeRectParams
		{
			public Rect rect; //Field offset: 0x0
			public Rect subRect; //Field offset: 0x10
			public Rect uv; //Field offset: 0x20
			public Color color; //Field offset: 0x30
			public ScaleMode scaleMode; //Field offset: 0x40
			public nint backgroundRepeatInstanceList; //Field offset: 0x48
			public int backgroundRepeatInstanceListStartIndex; //Field offset: 0x50
			public int backgroundRepeatInstanceListEndIndex; //Field offset: 0x54
			public Vector2 topLeftRadius; //Field offset: 0x58
			public Vector2 topRightRadius; //Field offset: 0x60
			public Vector2 bottomRightRadius; //Field offset: 0x68
			public Vector2 bottomLeftRadius; //Field offset: 0x70
			public Rect backgroundRepeatRect; //Field offset: 0x78
			public nint texture; //Field offset: 0x88
			public nint sprite; //Field offset: 0x90
			public nint vectorImage; //Field offset: 0x98
			public nint spriteTexture; //Field offset: 0xA0
			public nint spriteVertices; //Field offset: 0xA8
			public nint spriteUVs; //Field offset: 0xB0
			public nint spriteTriangles; //Field offset: 0xB8
			public Rect spriteGeomRect; //Field offset: 0xC0
			public Vector2 contentSize; //Field offset: 0xD0
			public Vector2 textureSize; //Field offset: 0xD8
			public float texturePixelsPerPoint; //Field offset: 0xE0
			public int leftSlice; //Field offset: 0xE4
			public int topSlice; //Field offset: 0xE8
			public int rightSlice; //Field offset: 0xEC
			public int bottomSlice; //Field offset: 0xF0
			public float sliceScale; //Field offset: 0xF4
			public Vector4 rectInset; //Field offset: 0xF8
			public NativeColorPage colorPage; //Field offset: 0x108
			public int meshFlags; //Field offset: 0x110

		}

		private static readonly ContainsPointDelegate k_ContainsPointDelegate; //Field offset: 0x0
		private static readonly ProfilerMarker k_InvokeContainsPointMarker; //Field offset: 0x8
		private readonly UnmanagedDataStore m_Nodes; //Field offset: 0x0
		private readonly UnmanagedDataStore m_Panels; //Field offset: 0x18
		private readonly UnmanagedDataHandle m_DefaultPanelHandle; //Field offset: 0x30
		private readonly nint m_ContainsPoint; //Field offset: 0x38
		private readonly TransformData* m_InitialStyleTransform; //Field offset: 0x40

		private static Manager() { }

		public Manager() { }

		[MonoPInvokeCallback(typeof(ContainsPointDelegate))]
		private static bool ContainsPoint(UnmanagedDataHandle handle, float x, float y) { }

	}

	private static readonly int[] m_ChannelCount; //Field offset: 0x0
	private static readonly PropertyType[] m_PropertyTypeMapping; //Field offset: 0x8
	[CompilerGenerated]
	private VisualElement <rootVisualElement>k__BackingField; //Field offset: 0x18
	private bool exposeRootElement; //Field offset: 0x20
	internal List<KeyValuePair<string, VisualElement>> m_Elements; //Field offset: 0x28
	internal Dictionary<PropertyName, VisualElement> m_ElementsMap; //Field offset: 0x30

	private VisualElement rootVisualElement
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private static UIAnimationBinder() { }

	internal void ApplyAnimatedValues() { }

	[RequiredByNativeCode(Optional = True)]
	private void ClearElementCaches() { }

	private void ClearElementNames() { }

	[RequiredByNativeCode(Optional = True)]
	private void FetchCurrentValue(nint values, int count) { }

	private void GatherAnimatableElements(string path, VisualElement element, bool skipElement) { }

	[CompilerGenerated]
	private VisualElement get_rootVisualElement() { }

	internal int GetChannelCount(StylePropertyId id) { }

	[RequiredByNativeCode(Optional = True)]
	internal float GetFloatValue(int elementIndex, int propertyId, int channel) { }

	internal EntityId GetObjectValue(int elementIndex, int propertyId, int channel) { }

	internal PropertyType GetPropertyTypeMapping(StylePropertyId id) { }

	private void Internal_ApplyBoundValues() { }

	private static void Internal_ApplyBoundValues_Injected(nint _unity_self) { }

	private void Internal_AssignKnownElementNames(string[] names, PropertyName[] propertyHashes) { }

	private static void Internal_AssignKnownElementNames_Injected(nint _unity_self, string[] names, ref ManagedSpanWrapper propertyHashes) { }

	[RequiredByNativeCode(Optional = True)]
	private void IterateOnBoundValues(nint values, int count) { }

	internal void RegisterRootDocument(VisualElement element, bool exposeRootElement) { }

	[CompilerGenerated]
	private void set_rootVisualElement(VisualElement value) { }

	internal void SetFloatValue(int elementIndex, int propertyId, int channel, float value) { }

	internal void SetObjectValue(int elementIndex, int propertyId, int channel, EntityId value) { }

	private void UnityEngine.UIElements.Experimental.IValueAnimationUpdate.Tick(long currentTimeMs) { }

	[RequiredByNativeCode(Optional = True)]
	private void UnregisterRootElement() { }

	[RequiredByNativeCode(Optional = True)]
	internal void UpdateElementNames() { }

}

