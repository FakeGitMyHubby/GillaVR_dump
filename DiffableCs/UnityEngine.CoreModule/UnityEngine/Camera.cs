namespace UnityEngine;

[NativeHeader("Runtime/Graphics/CommandBuffer/RenderingCommandBuffer.h")]
[NativeHeader("Runtime/Misc/GameObjectUtility.h")]
[NativeHeader("Runtime/Camera/RenderManager.h")]
[NativeHeader("Runtime/Shaders/Shader.h")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
[NativeHeader("Runtime/Camera/Camera.h")]
[NativeHeader("Runtime/Graphics/RenderTexture.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
public sealed class Camera : Behaviour
{
	[CompilerGenerated]
	private static class <>O
	{
		public static Action <0>__Internal_EnterPlayModeLifecycleScope; //Field offset: 0x0

	}

	public enum MonoOrStereoscopicEye : int
	{
		Left = null,
		Right = null,
		Mono = null,
	}

	public enum StereoscopicEye : int
	{
		Left = null,
		Right = null,
	}

	public static CameraCallback onPreCull; //Field offset: 0x0
	public static CameraCallback onPreRender; //Field offset: 0x8
	public static CameraCallback onPostRender; //Field offset: 0x10
	internal uint m_NonSerializedVersion; //Field offset: 0x18

	public static Camera[] allCameras
	{
		 get { } //Length: 120
	}

	public static int allCamerasCount
	{
		 get { } //Length: 40
	}

	public bool allowDynamicResolution
	{
		 get { } //Length: 120
	}

	public bool allowHDR
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool allowMSAA
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public float aspect
	{
		 get { } //Length: 120
	}

	public Color backgroundColor
	{
		 get { } //Length: 148
		 set { } //Length: 144
	}

	public Matrix4x4 cameraToWorldMatrix
	{
		 get { } //Length: 168
	}

	public CameraType cameraType
	{
		 get { } //Length: 120
	}

	public CameraClearFlags clearFlags
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int cullingMask
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public Matrix4x4 cullingMatrix
	{
		 set { } //Length: 128
	}

	public static Camera current
	{
		 get { } //Length: 4
	}

	private static Camera currentInternal
	{
		[FreeFunction("GetCurrentCameraPPtr")]
		 get { } //Length: 96
	}

	public float depth
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public DepthTextureMode depthTextureMode
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public int eventMask
	{
		 get { } //Length: 120
	}

	[NativeProperty("Far")]
	public float farClipPlane
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[NativeProperty("VerticalFieldOfView")]
	public float fieldOfView
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	[NativeProperty("ForceIntoRT")]
	public bool forceIntoRenderTexture
	{
		 set { } //Length: 128
	}

	public bool isProcessingRenderRequest
	{
		[NativeMethod("IsProcessingRenderRequest")]
		 get { } //Length: 120
	}

	public static Camera main
	{
		[FreeFunction("FindMainCamera")]
		 get { } //Length: 96
	}

	[NativeProperty("Near")]
	public float nearClipPlane
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public OpaqueSortMode opaqueSortMode
	{
		 get { } //Length: 120
	}

	public bool orthographic
	{
		 get { } //Length: 120
	}

	public float orthographicSize
	{
		 get { } //Length: 120
	}

	public int pixelHeight
	{
		[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = True)]
		 get { } //Length: 120
	}

	[NativeProperty("ScreenViewportRect")]
	public Rect pixelRect
	{
		 get { } //Length: 148
	}

	public int pixelWidth
	{
		[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = True)]
		 get { } //Length: 120
	}

	public Matrix4x4 projectionMatrix
	{
		 get { } //Length: 168
		 set { } //Length: 128
	}

	[NativeProperty("NormalizedViewportRect")]
	public Rect rect
	{
		 get { } //Length: 148
		 set { } //Length: 144
	}

	public RenderingPath renderingPath
	{
		 set { } //Length: 128
	}

	public MonoOrStereoscopicEye stereoActiveEye
	{
		[FreeFunction("CameraScripting::GetStereoActiveEye", HasExplicitThis = True)]
		 get { } //Length: 120
	}

	public bool stereoEnabled
	{
		[NativeMethod("GetStereoEnabledForBuiltInOrSRP")]
		 get { } //Length: 120
	}

	public StereoTargetEyeMask stereoTargetEye
	{
		 set { } //Length: 176
	}

	[NativeProperty("StereoTargetEye")]
	internal StereoTargetEyeMask stereoTargetEyeInternal
	{
		 set { } //Length: 128
	}

	public int targetDisplay
	{
		 get { } //Length: 120
	}

	public RenderTexture targetTexture
	{
		 get { } //Length: 148
		 set { } //Length: 180
	}

	public bool useOcclusionCulling
	{
		 set { } //Length: 128
	}

	public bool usePhysicalProperties
	{
		 get { } //Length: 120
	}

	public Matrix4x4 worldToCameraMatrix
	{
		 get { } //Length: 168
		 set { } //Length: 128
	}

	public Camera() { }

	[RequiredByNativeCode]
	private static void BumpNonSerializedVersion(Camera cam) { }

	[FreeFunction("CameraScripting::CopyFrom", HasExplicitThis = True)]
	public void CopyFrom(Camera other) { }

	private static void CopyFrom_Injected(nint _unity_self, nint other) { }

	[RequiredByNativeCode]
	private static void FireOnPostRender(Camera cam) { }

	[RequiredByNativeCode]
	private static void FireOnPreCull(Camera cam) { }

	[RequiredByNativeCode]
	private static void FireOnPreRender(Camera cam) { }

	public static Camera[] get_allCameras() { }

	public static int get_allCamerasCount() { }

	public bool get_allowDynamicResolution() { }

	private static bool get_allowDynamicResolution_Injected(nint _unity_self) { }

	public bool get_allowHDR() { }

	private static bool get_allowHDR_Injected(nint _unity_self) { }

	public bool get_allowMSAA() { }

	private static bool get_allowMSAA_Injected(nint _unity_self) { }

	public float get_aspect() { }

	private static float get_aspect_Injected(nint _unity_self) { }

	public Color get_backgroundColor() { }

	private static void get_backgroundColor_Injected(nint _unity_self, out Color ret) { }

	public Matrix4x4 get_cameraToWorldMatrix() { }

	private static void get_cameraToWorldMatrix_Injected(nint _unity_self, out Matrix4x4 ret) { }

	public CameraType get_cameraType() { }

	private static CameraType get_cameraType_Injected(nint _unity_self) { }

	public CameraClearFlags get_clearFlags() { }

	private static CameraClearFlags get_clearFlags_Injected(nint _unity_self) { }

	public int get_cullingMask() { }

	private static int get_cullingMask_Injected(nint _unity_self) { }

	public static Camera get_current() { }

	[FreeFunction("GetCurrentCameraPPtr")]
	private static Camera get_currentInternal() { }

	private static nint get_currentInternal_Injected() { }

	public float get_depth() { }

	private static float get_depth_Injected(nint _unity_self) { }

	public DepthTextureMode get_depthTextureMode() { }

	private static DepthTextureMode get_depthTextureMode_Injected(nint _unity_self) { }

	public int get_eventMask() { }

	private static int get_eventMask_Injected(nint _unity_self) { }

	public float get_farClipPlane() { }

	private static float get_farClipPlane_Injected(nint _unity_self) { }

	public float get_fieldOfView() { }

	private static float get_fieldOfView_Injected(nint _unity_self) { }

	[NativeMethod("IsProcessingRenderRequest")]
	public bool get_isProcessingRenderRequest() { }

	private static bool get_isProcessingRenderRequest_Injected(nint _unity_self) { }

	[FreeFunction("FindMainCamera")]
	public static Camera get_main() { }

	private static nint get_main_Injected() { }

	public float get_nearClipPlane() { }

	private static float get_nearClipPlane_Injected(nint _unity_self) { }

	public OpaqueSortMode get_opaqueSortMode() { }

	private static OpaqueSortMode get_opaqueSortMode_Injected(nint _unity_self) { }

	public bool get_orthographic() { }

	private static bool get_orthographic_Injected(nint _unity_self) { }

	public float get_orthographicSize() { }

	private static float get_orthographicSize_Injected(nint _unity_self) { }

	[FreeFunction("CameraScripting::GetPixelHeight", HasExplicitThis = True)]
	public int get_pixelHeight() { }

	private static int get_pixelHeight_Injected(nint _unity_self) { }

	public Rect get_pixelRect() { }

	private static void get_pixelRect_Injected(nint _unity_self, out Rect ret) { }

	[FreeFunction("CameraScripting::GetPixelWidth", HasExplicitThis = True)]
	public int get_pixelWidth() { }

	private static int get_pixelWidth_Injected(nint _unity_self) { }

	public Matrix4x4 get_projectionMatrix() { }

	private static void get_projectionMatrix_Injected(nint _unity_self, out Matrix4x4 ret) { }

	public Rect get_rect() { }

	private static void get_rect_Injected(nint _unity_self, out Rect ret) { }

	[FreeFunction("CameraScripting::GetStereoActiveEye", HasExplicitThis = True)]
	public MonoOrStereoscopicEye get_stereoActiveEye() { }

	private static MonoOrStereoscopicEye get_stereoActiveEye_Injected(nint _unity_self) { }

	[NativeMethod("GetStereoEnabledForBuiltInOrSRP")]
	public bool get_stereoEnabled() { }

	private static bool get_stereoEnabled_Injected(nint _unity_self) { }

	public int get_targetDisplay() { }

	private static int get_targetDisplay_Injected(nint _unity_self) { }

	public RenderTexture get_targetTexture() { }

	private static nint get_targetTexture_Injected(nint _unity_self) { }

	public bool get_usePhysicalProperties() { }

	private static bool get_usePhysicalProperties_Injected(nint _unity_self) { }

	public Matrix4x4 get_worldToCameraMatrix() { }

	private static void get_worldToCameraMatrix_Injected(nint _unity_self, out Matrix4x4 ret) { }

	public static int GetAllCameras(Camera[] cameras) { }

	[FreeFunction("CameraScripting::GetAllCamerasCount")]
	private static int GetAllCamerasCount() { }

	[FreeFunction("CameraScripting::GetAllCameras")]
	private static int GetAllCamerasImpl(out Camera[] cam) { }

	private static int GetAllCamerasImpl_Injected(out Camera[] cam) { }

	[FreeFunction("ScriptableRenderPipeline_Bindings::GetCullingParameters_Internal")]
	[NativeHeader("Runtime/Export/RenderPipeline/ScriptableRenderPipeline.bindings.h")]
	private static bool GetCullingParameters_Internal(Camera camera, bool stereoAware, out ScriptableCullingParameters cullingParameters, int managedCullingParametersSize) { }

	private static bool GetCullingParameters_Internal_Injected(nint camera, bool stereoAware, out ScriptableCullingParameters cullingParameters, int managedCullingParametersSize) { }

	[FreeFunction("CameraScripting::GetStereoProjectionMatrix", HasExplicitThis = True)]
	public Matrix4x4 GetStereoProjectionMatrix(StereoscopicEye eye) { }

	private static void GetStereoProjectionMatrix_Injected(nint _unity_self, StereoscopicEye eye, out Matrix4x4 ret) { }

	[FreeFunction("CameraScripting::GetStereoViewMatrix", HasExplicitThis = True)]
	public Matrix4x4 GetStereoViewMatrix(StereoscopicEye eye) { }

	private static void GetStereoViewMatrix_Injected(nint _unity_self, StereoscopicEye eye, out Matrix4x4 ret) { }

	[FreeFunction("CameraScripting::Render", HasExplicitThis = True)]
	public void Render() { }

	private static void Render_Injected(nint _unity_self) { }

	[FreeFunction("CameraScripting::RenderWithShader", HasExplicitThis = True)]
	public void RenderWithShader(Shader shader, string replacementTag) { }

	private static void RenderWithShader_Injected(nint _unity_self, nint shader, ref ManagedSpanWrapper replacementTag) { }

	public Ray ScreenPointToRay(Vector3 pos) { }

	public Ray ScreenPointToRay(Vector3 pos, MonoOrStereoscopicEye eye) { }

	private Ray ScreenPointToRay(Vector2 pos, MonoOrStereoscopicEye eye) { }

	private static void ScreenPointToRay_Injected(nint _unity_self, in Vector2 pos, MonoOrStereoscopicEye eye, out Ray ret) { }

	public Vector3 ScreenToViewportPoint(Vector3 position) { }

	private static void ScreenToViewportPoint_Injected(nint _unity_self, in Vector3 position, out Vector3 ret) { }

	public void set_allowHDR(bool value) { }

	private static void set_allowHDR_Injected(nint _unity_self, bool value) { }

	public void set_allowMSAA(bool value) { }

	private static void set_allowMSAA_Injected(nint _unity_self, bool value) { }

	public void set_backgroundColor(Color value) { }

	private static void set_backgroundColor_Injected(nint _unity_self, in Color value) { }

	public void set_clearFlags(CameraClearFlags value) { }

	private static void set_clearFlags_Injected(nint _unity_self, CameraClearFlags value) { }

	public void set_cullingMask(int value) { }

	private static void set_cullingMask_Injected(nint _unity_self, int value) { }

	public void set_cullingMatrix(Matrix4x4 value) { }

	private static void set_cullingMatrix_Injected(nint _unity_self, in Matrix4x4 value) { }

	public void set_depth(float value) { }

	private static void set_depth_Injected(nint _unity_self, float value) { }

	public void set_depthTextureMode(DepthTextureMode value) { }

	private static void set_depthTextureMode_Injected(nint _unity_self, DepthTextureMode value) { }

	public void set_farClipPlane(float value) { }

	private static void set_farClipPlane_Injected(nint _unity_self, float value) { }

	public void set_fieldOfView(float value) { }

	private static void set_fieldOfView_Injected(nint _unity_self, float value) { }

	public void set_forceIntoRenderTexture(bool value) { }

	private static void set_forceIntoRenderTexture_Injected(nint _unity_self, bool value) { }

	public void set_nearClipPlane(float value) { }

	private static void set_nearClipPlane_Injected(nint _unity_self, float value) { }

	public void set_projectionMatrix(Matrix4x4 value) { }

	private static void set_projectionMatrix_Injected(nint _unity_self, in Matrix4x4 value) { }

	public void set_rect(Rect value) { }

	private static void set_rect_Injected(nint _unity_self, in Rect value) { }

	public void set_renderingPath(RenderingPath value) { }

	private static void set_renderingPath_Injected(nint _unity_self, RenderingPath value) { }

	public void set_stereoTargetEye(StereoTargetEyeMask value) { }

	internal void set_stereoTargetEyeInternal(StereoTargetEyeMask value) { }

	private static void set_stereoTargetEyeInternal_Injected(nint _unity_self, StereoTargetEyeMask value) { }

	public void set_targetTexture(RenderTexture value) { }

	private static void set_targetTexture_Injected(nint _unity_self, nint value) { }

	public void set_useOcclusionCulling(bool value) { }

	private static void set_useOcclusionCulling_Injected(nint _unity_self, bool value) { }

	public void set_worldToCameraMatrix(Matrix4x4 value) { }

	private static void set_worldToCameraMatrix_Injected(nint _unity_self, in Matrix4x4 value) { }

	public void SetStereoProjectionMatrix(StereoscopicEye eye, Matrix4x4 matrix) { }

	private static void SetStereoProjectionMatrix_Injected(nint _unity_self, StereoscopicEye eye, in Matrix4x4 matrix) { }

	public void SetStereoViewMatrix(StereoscopicEye eye, Matrix4x4 matrix) { }

	private static void SetStereoViewMatrix_Injected(nint _unity_self, StereoscopicEye eye, in Matrix4x4 matrix) { }

	[FreeFunction("CameraScripting::SetupCurrent")]
	public static void SetupCurrent(Camera cur) { }

	private static void SetupCurrent_Injected(nint cur) { }

	public void SubmitRenderRequest(RequestData renderRequest) { }

	[FreeFunction("CameraScripting::SubmitRenderRequests", HasExplicitThis = True)]
	private void SubmitRenderRequestsInternal(object requests) { }

	private static void SubmitRenderRequestsInternal_Injected(nint _unity_self, object requests) { }

	public bool TryGetCullingParameters(bool stereoAware, out ScriptableCullingParameters cullingParameters) { }

	public static float VerticalToHorizontalFieldOfView(float verticalFieldOfView, float aspectRatio) { }

	public Vector3 WorldToScreenPoint(Vector3 position) { }

	public Vector3 WorldToScreenPoint(Vector3 position, MonoOrStereoscopicEye eye) { }

	private static void WorldToScreenPoint_Injected(nint _unity_self, in Vector3 position, MonoOrStereoscopicEye eye, out Vector3 ret) { }

}

