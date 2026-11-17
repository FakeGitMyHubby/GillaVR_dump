namespace UnityEngine.Rendering.Universal;

public abstract class UniversalResourceDataBase : ContextItem
{
	[ReloadGroup]
	public sealed class ShaderResources
	{
		[Reload("Shaders/Utils/Blit.shader", 1)]
		public Shader blitPS; //Field offset: 0x10
		[Reload("Shaders/Utils/CopyDepth.shader", 1)]
		public Shader copyDepthPS; //Field offset: 0x18
		[Obsolete("Obsolete, this feature will be supported by new 'ScreenSpaceShadows' renderer feature. #from(2021.1) #breakingFrom(2023.1)", True)]
		public Shader screenSpaceShadowPS; //Field offset: 0x20
		[Reload("Shaders/Utils/Sampling.shader", 1)]
		public Shader samplingPS; //Field offset: 0x28
		[Reload("Shaders/Utils/StencilDeferred.shader", 1)]
		public Shader stencilDeferredPS; //Field offset: 0x30
		[Reload("Shaders/Utils/FallbackError.shader", 1)]
		public Shader fallbackErrorPS; //Field offset: 0x38
		[Reload("Shaders/Utils/FallbackLoading.shader", 1)]
		public Shader fallbackLoadingPS; //Field offset: 0x40
		[Obsolete("Use fallbackErrorPS instead. #from(2022.2) #breakingFrom(2023.1)", True)]
		[Reload("Shaders/Utils/MaterialError.shader", 1)]
		public Shader materialErrorPS; //Field offset: 0x48
		[Reload("Shaders/Utils/CoreBlit.shader", 1)]
		[SerializeField]
		internal Shader coreBlitPS; //Field offset: 0x50
		[Reload("Shaders/Utils/CoreBlitColorAndDepth.shader", 1)]
		[SerializeField]
		internal Shader coreBlitColorAndDepthPS; //Field offset: 0x58
		[Reload("Shaders/CameraMotionVectors.shader", 1)]
		public Shader cameraMotionVector; //Field offset: 0x60
		[Reload("Shaders/ObjectMotionVectors.shader", 1)]
		public Shader objectMotionVector; //Field offset: 0x68

		public ShaderResources() { }

	}

	[CompilerGenerated]
	private bool <isAccessible>k__BackingField; //Field offset: 0x10

	internal bool isAccessible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected UniversalResourceDataBase() { }

	protected TextureHandle CheckAndGetTextureHandle(ref TextureHandle handle) { }

	protected TextureHandle[] CheckAndGetTextureHandle(ref TextureHandle[] handle) { }

	protected void CheckAndSetTextureHandle(ref TextureHandle handle, in TextureHandle newHandle) { }

	protected void CheckAndSetTextureHandle(ref TextureHandle[] handle, in TextureHandle[] newHandle) { }

	protected bool CheckAndWarnAboutAccessibility() { }

	internal void EndFrame() { }

	[CompilerGenerated]
	internal bool get_isAccessible() { }

	internal void InitFrame() { }

	[CompilerGenerated]
	internal void set_isAccessible(bool value) { }

}

