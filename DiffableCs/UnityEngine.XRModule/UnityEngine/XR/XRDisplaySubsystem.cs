namespace UnityEngine.XR;

[NativeConditional("ENABLE_XR")]
[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.h")]
[NativeHeader("Modules/XR/XRPrefix.h")]
[UsedByNativeCode]
public class XRDisplaySubsystem
{
	[Flags]
	public enum FoveatedRenderingFlags : int
	{
		None = null,
		GazeAllowed = null,
	}

	public enum StereoRenderingMode : int
	{
		MultiPass = null,
		SinglePass = null,
		SinglePassInstanced = null,
		SinglePassMultiview = null,
	}

	[Flags]
	public enum TextureLayout : int
	{
		Texture2DArray = null,
		SingleTexture2D = null,
		SeparateTexture2Ds = null,
	}

	[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
	[NativeHeader("Runtime/Graphics/RenderTexture.h")]
	public struct XRBlitParams
	{
		public RenderTexture srcTex; //Field offset: 0x0
		public int srcTexArraySlice; //Field offset: 0x8
		public Rect srcRect; //Field offset: 0xC
		public Rect destRect; //Field offset: 0x1C
		public nint foveatedRenderingInfo; //Field offset: 0x30
		public bool srcHdrEncoded; //Field offset: 0x38
		public ColorGamut srcHdrColorGamut; //Field offset: 0x3C
		public int srcHdrMaxLuminance; //Field offset: 0x40

	}

	[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
	public struct XRMirrorViewBlitDesc
	{
		private nint displaySubsystemInstance; //Field offset: 0x0
		public bool nativeBlitAvailable; //Field offset: 0x8
		public bool nativeBlitInvalidStates; //Field offset: 0x9
		public int blitParamsCount; //Field offset: 0xC

		[NativeConditional("ENABLE_XR")]
		[NativeMethod(Name = "XRMirrorViewBlitDescScriptApi::GetBlitParameter", IsFreeFunction = True, HasExplicitThis = True)]
		public void GetBlitParameter(int blitParameterIndex, out XRBlitParams blitParameter) { }

	}

	[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
	public struct XRRenderParameter
	{
		public Matrix4x4 view; //Field offset: 0x0
		public Matrix4x4 projection; //Field offset: 0x40
		public Rect viewport; //Field offset: 0x80
		public Mesh occlusionMesh; //Field offset: 0x90
		public Mesh visibleMesh; //Field offset: 0x98
		public int textureArraySlice; //Field offset: 0xA0
		public Matrix4x4 previousView; //Field offset: 0xA4
		public bool isPreviousViewValid; //Field offset: 0xE4

	}

	[NativeHeader("Runtime/Graphics/RenderTextureDesc.h")]
	[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
	[NativeHeader("Modules/XR/Subsystems/Display/XRDisplaySubsystem.bindings.h")]
	public struct XRRenderPass
	{
		private nint displaySubsystemInstance; //Field offset: 0x0
		public int renderPassIndex; //Field offset: 0x8
		public RenderTargetIdentifier renderTarget; //Field offset: 0x10
		public RenderTextureDescriptor renderTargetDesc; //Field offset: 0x38
		public int renderTargetScaledWidth; //Field offset: 0x6C
		public int renderTargetScaledHeight; //Field offset: 0x70
		public bool hasMotionVectorPass; //Field offset: 0x74
		public RenderTargetIdentifier motionVectorRenderTarget; //Field offset: 0x78
		public RenderTextureDescriptor motionVectorRenderTargetDesc; //Field offset: 0xA0
		public bool shouldFillOutDepth; //Field offset: 0xD4
		public bool spaceWarpRightHandedNDC; //Field offset: 0xD5
		public int cullingPassIndex; //Field offset: 0xD8
		public nint foveatedRenderingInfo; //Field offset: 0xE0

		[NativeConditional("ENABLE_XR")]
		[NativeMethod(Name = "XRRenderPassScriptApi::GetRenderParameter", IsFreeFunction = True, HasExplicitThis = True, ThrowsException = True)]
		public void GetRenderParameter(Camera camera, int renderParameterIndex, out XRRenderParameter renderParameter) { }

		private static void GetRenderParameter_Injected(ref XRRenderPass _unity_self, nint camera, int renderParameterIndex, out XRRenderParameter renderParameter) { }

		[NativeConditional("ENABLE_XR")]
		[NativeMethod(Name = "XRRenderPassScriptApi::GetRenderParameterCount", IsFreeFunction = True, HasExplicitThis = True)]
		public int GetRenderParameterCount() { }

	}

	private static readonly List<XRDisplaySubsystem> s_DisplaySubsystems; //Field offset: 0x0
	private static readonly XRDisplaySubsystemDefault s_Default; //Field offset: 0x8
	[CompilerGenerated]
	private Action<bool> displayFocusChanged; //Field offset: 0x20
	private HDROutputSettings m_HDROutputSettings; //Field offset: 0x28

	public float appliedViewportScale
	{
		 get { } //Length: 144
	}

	public bool disableLegacyRenderer
	{
		 set { } //Length: 160
	}

	public FoveatedRenderingFlags foveatedRenderingFlags
	{
		 set { } //Length: 160
	}

	public float foveatedRenderingLevel
	{
		 set { } //Length: 160
	}

	public float globalDynamicScale
	{
		 get { } //Length: 144
	}

	public HDROutputSettings hdrOutputSettings
	{
		 get { } //Length: 116
	}

	public float scaleOfAllRenderTargets
	{
		 set { } //Length: 160
	}

	public bool sRGB
	{
		 set { } //Length: 160
	}

	public TextureLayout textureLayout
	{
		 set { } //Length: 160
	}

	public float zFar
	{
		 set { } //Length: 160
	}

	public float zNear
	{
		 set { } //Length: 160
	}

	private static XRDisplaySubsystem() { }

	public XRDisplaySubsystem() { }

	[NativeConditional("ENABLE_XR")]
	[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
	[NativeMethod(Name = "AddGraphicsThreadMirrorViewBlit", IsThreadSafe = False)]
	public bool AddGraphicsThreadMirrorViewBlit(CommandBuffer cmd, bool allowGraphicsStateInvalidate, int mode) { }

	private static bool AddGraphicsThreadMirrorViewBlit_Injected(nint _unity_self, nint cmd, bool allowGraphicsStateInvalidate, int mode) { }

	public void BeginRecordingIfLateLatched(Camera camera) { }

	public void EndRecordingIfLateLatched(Camera camera) { }

	public float get_appliedViewportScale() { }

	private static float get_appliedViewportScale_Injected(nint _unity_self) { }

	public float get_globalDynamicScale() { }

	private static float get_globalDynamicScale_Injected(nint _unity_self) { }

	public HDROutputSettings get_hdrOutputSettings() { }

	public void GetCullingParameters(Camera camera, int cullingPassIndex, out ScriptableCullingParameters scriptableCullingParameters) { }

	[NativeConditional("ENABLE_XR")]
	[NativeMethod(Name = "QueryMirrorViewBlitDesc", IsThreadSafe = False)]
	public bool GetMirrorViewBlitDesc(RenderTexture mirrorRt, out XRMirrorViewBlitDesc outDesc, int mode) { }

	private static bool GetMirrorViewBlitDesc_Injected(nint _unity_self, nint mirrorRt, out XRMirrorViewBlitDesc outDesc, int mode) { }

	[NativeConditional("ENABLE_XR")]
	[NativeMethod(Name = "GetPreferredMirrorViewBlitMode", IsThreadSafe = False)]
	public int GetPreferredMirrorBlitMode() { }

	private static int GetPreferredMirrorBlitMode_Injected(nint _unity_self) { }

	public void GetRenderPass(int renderPassIndex, out XRRenderPass renderPass) { }

	public int GetRenderPassCount() { }

	private static int GetRenderPassCount_Injected(nint _unity_self) { }

	[NativeMethod("TryBeginRecordingIfLateLatched")]
	private bool Internal_TryBeginRecordingIfLateLatched(Camera camera) { }

	private static bool Internal_TryBeginRecordingIfLateLatched_Injected(nint _unity_self, nint camera) { }

	[NativeMethod("TryEndRecordingIfLateLatched")]
	private bool Internal_TryEndRecordingIfLateLatched(Camera camera) { }

	private static bool Internal_TryEndRecordingIfLateLatched_Injected(nint _unity_self, nint camera) { }

	[NativeHeader("Runtime/Graphics/ScriptableRenderLoop/ScriptableCulling.h")]
	[NativeMethod("TryGetCullingParams")]
	private bool Internal_TryGetCullingParams(Camera camera, int cullingPassIndex, out ScriptableCullingParameters scriptableCullingParameters) { }

	private static bool Internal_TryGetCullingParams_Injected(nint _unity_self, nint camera, int cullingPassIndex, out ScriptableCullingParameters scriptableCullingParameters) { }

	[NativeMethod("TryGetRenderPass")]
	private bool Internal_TryGetRenderPass(int renderPassIndex, out XRRenderPass renderPass) { }

	private static bool Internal_TryGetRenderPass_Injected(nint _unity_self, int renderPassIndex, out XRRenderPass renderPass) { }

	[RequiredByNativeCode]
	private void InvokeDisplayFocusChanged(bool focus) { }

	public int ScaledTextureHeight(RenderTexture renderTexture) { }

	private static int ScaledTextureHeight_Injected(nint _unity_self, nint renderTexture) { }

	public int ScaledTextureWidth(RenderTexture renderTexture) { }

	private static int ScaledTextureWidth_Injected(nint _unity_self, nint renderTexture) { }

	public void set_disableLegacyRenderer(bool value) { }

	private static void set_disableLegacyRenderer_Injected(nint _unity_self, bool value) { }

	public void set_foveatedRenderingFlags(FoveatedRenderingFlags value) { }

	private static void set_foveatedRenderingFlags_Injected(nint _unity_self, FoveatedRenderingFlags value) { }

	public void set_foveatedRenderingLevel(float value) { }

	private static void set_foveatedRenderingLevel_Injected(nint _unity_self, float value) { }

	public void set_scaleOfAllRenderTargets(float value) { }

	private static void set_scaleOfAllRenderTargets_Injected(nint _unity_self, float value) { }

	public void set_sRGB(bool value) { }

	private static void set_sRGB_Injected(nint _unity_self, bool value) { }

	public void set_textureLayout(TextureLayout value) { }

	private static void set_textureLayout_Injected(nint _unity_self, TextureLayout value) { }

	public void set_zFar(float value) { }

	private static void set_zFar_Injected(nint _unity_self, float value) { }

	public void set_zNear(float value) { }

	private static void set_zNear_Injected(nint _unity_self, float value) { }

	public void SetMSAALevel(int level) { }

	private static void SetMSAALevel_Injected(nint _unity_self, int level) { }

	[NativeConditional("ENABLE_XR")]
	[NativeMethod(Name = "SetPreferredMirrorViewBlitMode", IsThreadSafe = False)]
	public void SetPreferredMirrorBlitMode(int blitMode) { }

	private static void SetPreferredMirrorBlitMode_Injected(nint _unity_self, int blitMode) { }

}

