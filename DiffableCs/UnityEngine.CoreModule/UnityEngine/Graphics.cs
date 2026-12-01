namespace UnityEngine;

public class Graphics
{
	internal static readonly int kMaxDrawMeshInstanceCount; //Field offset: 0x0
	internal static Dictionary<int, RenderInstancedDataLayout> s_RenderInstancedDataLayouts; //Field offset: 0x8
	internal static Dictionary<int, RenderSpriteInstancedDataLayout> s_RenderSpriteInstancedDataLayouts; //Field offset: 0x10

	public static GraphicsTier activeTier
	{
		 get { } //Length: 40
	}

	public static OpenGLESVersion minOpenGLESVersion
	{
		 get { } //Length: 104
	}

	public static bool preserveFramebufferAlpha
	{
		 get { } //Length: 104
	}

	private static Graphics() { }

	public static void Blit(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset) { }

	public static void Blit(Texture source, RenderTexture dest, Material mat, int pass) { }

	public static void Blit(Texture source, RenderTexture dest, Material mat) { }

	private static void Blit4(Texture source, RenderTexture dest, Vector2 scale, Vector2 offset) { }

	private static void Blit4_Injected(nint source, nint dest, in Vector2 scale, in Vector2 offset) { }

	public static void ClearRandomWriteTargets() { }

	public static void CopyTexture(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, Texture dst, int dstElement, int dstMip, int dstX, int dstY) { }

	public static void CopyTexture(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) { }

	private static void CopyTexture_Region(Texture src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, Texture dst, int dstElement, int dstMip, int dstX, int dstY) { }

	private static void CopyTexture_Region_Injected(nint src, int srcElement, int srcMip, int srcX, int srcY, int srcWidth, int srcHeight, nint dst, int dstElement, int dstMip, int dstX, int dstY) { }

	private static void CopyTexture_Slice(Texture src, int srcElement, int srcMip, Texture dst, int dstElement, int dstMip) { }

	private static void CopyTexture_Slice_Injected(nint src, int srcElement, int srcMip, nint dst, int dstElement, int dstMip) { }

	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties) { }

	public static void DrawMesh(Mesh mesh, Matrix4x4 matrix, Material material, int layer, Camera camera, int submeshIndex, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage) { }

	public static void DrawMesh(Mesh mesh, Vector3 position, Quaternion rotation, Material material, int layer, Camera camera) { }

	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera) { }

	public static void DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage) { }

	public static void DrawMeshNow(Mesh mesh, Matrix4x4 matrix, int materialIndex) { }

	public static void ExecuteCommandBuffer(CommandBuffer buffer) { }

	private static void ExecuteCommandBuffer_Injected(nint buffer) { }

	public static GraphicsTier get_activeTier() { }

	public static OpenGLESVersion get_minOpenGLESVersion() { }

	public static bool get_preserveFramebufferAlpha() { }

	internal static OpenGLESVersion GetMinOpenGLESVersion() { }

	internal static bool GetPreserveFramebufferAlpha() { }

	private static void Internal_BlitMaterial5(Texture source, RenderTexture dest, Material mat, int pass, bool setRT) { }

	private static void Internal_BlitMaterial5_Injected(nint source, nint dest, nint mat, int pass, bool setRT) { }

	private static void Internal_DrawMesh(Mesh mesh, int submeshIndex, Matrix4x4 matrix, Material material, int layer, Camera camera, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, Transform probeAnchor, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	private static void Internal_DrawMesh_Injected(nint mesh, int submeshIndex, in Matrix4x4 matrix, nint material, int layer, nint camera, nint properties, ShadowCastingMode castShadows, bool receiveShadows, nint probeAnchor, LightProbeUsage lightProbeUsage, nint lightProbeProxyVolume) { }

	private static void Internal_DrawMeshInstanced(Mesh mesh, int submeshIndex, Material material, Matrix4x4[] matrices, int count, MaterialPropertyBlock properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, Camera camera, LightProbeUsage lightProbeUsage, LightProbeProxyVolume lightProbeProxyVolume) { }

	private static void Internal_DrawMeshInstanced_Injected(nint mesh, int submeshIndex, nint material, ref ManagedSpanWrapper matrices, int count, nint properties, ShadowCastingMode castShadows, bool receiveShadows, int layer, nint camera, LightProbeUsage lightProbeUsage, nint lightProbeProxyVolume) { }

	private static void Internal_DrawMeshNow2(Mesh mesh, int subsetIndex, Matrix4x4 matrix) { }

	private static void Internal_DrawMeshNow2_Injected(nint mesh, int subsetIndex, in Matrix4x4 matrix) { }

	private static int Internal_GetMaxDrawMeshInstanceCount() { }

	private static void Internal_SetNullRT() { }

	private static void Internal_SetRTSimple(RenderBuffer color, RenderBuffer depth, int mip, CubemapFace face, int depthSlice) { }

	private static void Internal_SetRTSimple_Injected(in RenderBuffer color, in RenderBuffer depth, int mip, CubemapFace face, int depthSlice) { }

	public static void SetRenderTarget(RenderTexture rt) { }

	public static void SetRenderTarget(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice) { }

	public static void SetRenderTarget(RenderTexture rt, int mipLevel) { }

	internal static void SetRenderTargetImpl(RenderBuffer colorBuffer, RenderBuffer depthBuffer, int mipLevel, CubemapFace face, int depthSlice) { }

	internal static void SetRenderTargetImpl(RenderTexture rt, int mipLevel, CubemapFace face, int depthSlice) { }

}

