namespace UnityEngine.UIElements.UIR;

[NativeHeader("Modules/UIElements/Core/Native/Renderer/UIRendererUtility.h")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"Unity.UIElements"})]
internal class Utility
{
	[CompilerGenerated]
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

	[CompilerGenerated]
	private static Action<bool> GraphicsResourcesRecreate; //Field offset: 0x0
	[CompilerGenerated]
	private static Action EngineUpdate; //Field offset: 0x8
	[CompilerGenerated]
	private static Action FlushPendingResources; //Field offset: 0x10
	private static ProfilerMarker s_MarkerRaiseEngineUpdate; //Field offset: 0x18

	public static event Action EngineUpdate
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event Action FlushPendingResources
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static event Action<bool> GraphicsResourcesRecreate
	{
		[CompilerGenerated]
		 add { } //Length: 240
		[CompilerGenerated]
		 remove { } //Length: 240
	}

	private static Utility() { }

	[CompilerGenerated]
	public static void add_EngineUpdate(Action value) { }

	[CompilerGenerated]
	public static void add_FlushPendingResources(Action value) { }

	[CompilerGenerated]
	public static void add_GraphicsResourcesRecreate(Action<bool> value) { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint AllocateBuffer(int elementCount, int elementStride, int bufferFlags) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint AllocateTextureRef(Texture texture) { }

	private static nint AllocateTextureRef_Injected(nint texture) { }

	public static void CopyBufferRanges(nint srcBuffer, nint dstBuffer, nint ranges, int rangeCount, GfxCopyBufferRangesFlags flags) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool CPUFencePassed(uint fence) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint CreateStencilState(StencilState stencilState) { }

	private static nint CreateStencilState_Injected(in StencilState stencilState) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void DisableScissor() { }

	[NativeMethod(IsThreadSafe = True)]
	public static void DrawRanges(nint ib, nint* vertexStreams, int streamCount, nint ranges, int rangeCount, nint vertexDecl) { }

	[NativeMethod(IsThreadSafe = True)]
	private static void FreeBuffer(nint buffer) { }

	[NativeMethod(IsThreadSafe = True)]
	public static RectInt GetActiveViewport() { }

	private static void GetActiveViewport_Injected(out RectInt ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static Matrix4x4 GetUnityProjectionMatrix() { }

	private static void GetUnityProjectionMatrix_Injected(out Matrix4x4 ret) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint GetVertexDeclaration(VertexAttributeDescriptor[] vertexAttributes) { }

	private static nint GetVertexDeclaration_Injected(ref ManagedSpanWrapper vertexAttributes) { }

	[NativeMethod(IsThreadSafe = True)]
	public static bool HasMappedBufferRange() { }

	[NativeMethod(IsThreadSafe = True)]
	public static uint InsertCPUFence() { }

	public static void NotifyOfUIREvents(bool subscribe) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void ProfileDrawChainBegin() { }

	[NativeMethod(IsThreadSafe = True)]
	public static void ProfileDrawChainEnd() { }

	[RequiredByNativeCode]
	internal static void RaiseEngineUpdate() { }

	[RequiredByNativeCode]
	internal static void RaiseFlushPendingResources() { }

	[RequiredByNativeCode]
	internal static void RaiseGraphicsResourcesRecreate(bool recreate) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void ReleaseTextureRef(nint textureRef) { }

	[CompilerGenerated]
	public static void remove_EngineUpdate(Action value) { }

	[CompilerGenerated]
	public static void remove_FlushPendingResources(Action value) { }

	[CompilerGenerated]
	public static void remove_GraphicsResourcesRecreate(Action<bool> value) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetPropertyBlock(MaterialPropertyBlock props) { }

	private static void SetPropertyBlock_Injected(nint props) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetScissorRect(RectInt scissorRect) { }

	private static void SetScissorRect_Injected(in RectInt scissorRect) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SetStencilState(nint stencilState, int stencilRef) { }

	public static void SyncJobFence(JobHandle fence) { }

	private static void SyncJobFence_Injected(in JobHandle fence) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void SyncRenderThread() { }

	private static void UpdateBufferRanges(nint buffer, nint ranges, int rangeCount, int writeRangeStart, int writeRangeEnd) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void WaitForCPUFencePassed(uint fence) { }

}

