namespace UnityEngine.UIElements.UIR;

internal class Utility
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StylePropertyName, StylePropertyId> <>9__6_0; //Field offset: 0x8
		public static Func<StylePropertyId, StylePropertyName> <>9__8_0; //Field offset: 0x10
		public static Func<FilterFunction, UnmanagedFilterFunction> <>9__11_0; //Field offset: 0x18
		public static Func<UnmanagedFilterFunction, FilterFunction> <>9__12_0; //Field offset: 0x20
		public static Func<UnmanagedFilterFunction, FilterFunction> <>9__13_0; //Field offset: 0x28
		public static Func<MaterialPropertyValue, UnmanagedMaterialPropertyValue> <>9__14_0; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal UnmanagedFilterFunction <CopyFrom>b__11_0(FilterFunction f) { }

		internal UnmanagedMaterialPropertyValue <CopyFrom>b__14_0(MaterialPropertyValue mpv) { }

		internal StylePropertyId <CopyFrom>b__6_0(StylePropertyName name) { }

		internal FilterFunction <CopyTo>b__12_0(UnmanagedFilterFunction f) { }

		internal FilterFunction <ToManaged>b__13_0(UnmanagedFilterFunction f) { }

		internal StylePropertyName <ToManaged>b__8_0(StylePropertyId id) { }

	}

	internal enum GPUBufferType : int
	{
		Vertex = null,
		Index = null,
	}

	private static Action<bool> GraphicsResourcesRecreate; //Field offset: 0x0
	private static Action EngineUpdate; //Field offset: 0x8
	private static Action FlushPendingResources; //Field offset: 0x10
	private static ProfilerMarker s_MarkerRaiseEngineUpdate; //Field offset: 0x18

	public static event Action EngineUpdate
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static event Action FlushPendingResources
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static event Action<bool> GraphicsResourcesRecreate
	{
		 add { } //Length: 240
		 remove { } //Length: 240
	}

	private static Utility() { }

	public static void add_EngineUpdate(Action value) { }

	public static void add_FlushPendingResources(Action value) { }

	public static void add_GraphicsResourcesRecreate(Action<bool> value) { }

	private static nint AllocateBuffer(int elementCount, int elementStride, int bufferFlags) { }

	public static nint AllocateTextureRef(Texture texture) { }

	private static nint AllocateTextureRef_Injected(nint texture) { }

	public static void CopyBufferRanges(nint srcBuffer, nint dstBuffer, nint ranges, int rangeCount, GfxCopyBufferRangesFlags flags) { }

	public static bool CPUFencePassed(uint fence) { }

	public static nint CreateStencilState(StencilState stencilState) { }

	private static nint CreateStencilState_Injected(in StencilState stencilState) { }

	public static void DisableScissor() { }

	public static void DrawRanges(nint ib, nint* vertexStreams, int streamCount, nint ranges, int rangeCount, nint vertexDecl) { }

	private static void FreeBuffer(nint buffer) { }

	public static RectInt GetActiveViewport() { }

	private static void GetActiveViewport_Injected(out RectInt ret) { }

	public static Matrix4x4 GetUnityProjectionMatrix() { }

	private static void GetUnityProjectionMatrix_Injected(out Matrix4x4 ret) { }

	public static nint GetVertexDeclaration(VertexAttributeDescriptor[] vertexAttributes) { }

	private static nint GetVertexDeclaration_Injected(ref ManagedSpanWrapper vertexAttributes) { }

	public static bool HasMappedBufferRange() { }

	public static uint InsertCPUFence() { }

	public static void NotifyOfUIREvents(bool subscribe) { }

	public static void ProfileDrawChainBegin() { }

	public static void ProfileDrawChainEnd() { }

	internal static void RaiseEngineUpdate() { }

	internal static void RaiseFlushPendingResources() { }

	internal static void RaiseGraphicsResourcesRecreate(bool recreate) { }

	public static void ReleaseTextureRef(nint textureRef) { }

	public static void remove_EngineUpdate(Action value) { }

	public static void remove_FlushPendingResources(Action value) { }

	public static void remove_GraphicsResourcesRecreate(Action<bool> value) { }

	public static void SetPropertyBlock(MaterialPropertyBlock props) { }

	private static void SetPropertyBlock_Injected(nint props) { }

	public static void SetScissorRect(RectInt scissorRect) { }

	private static void SetScissorRect_Injected(in RectInt scissorRect) { }

	public static void SetStencilState(nint stencilState, int stencilRef) { }

	public static void SyncJobFence(JobHandle fence) { }

	private static void SyncJobFence_Injected(in JobHandle fence) { }

	public static void SyncRenderThread() { }

	private static void UpdateBufferRanges(nint buffer, nint ranges, int rangeCount, int writeRangeStart, int writeRangeEnd) { }

	public static void WaitForCPUFencePassed(uint fence) { }

}

