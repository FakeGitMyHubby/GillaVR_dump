namespace UnityEngine.Rendering.Universal;

public abstract class UniversalResourceDataBase : ContextItem
{
	public sealed class ShaderResources
	{
		public Shader blitPS; //Field offset: 0x10
		public Shader copyDepthPS; //Field offset: 0x18
		public Shader screenSpaceShadowPS; //Field offset: 0x20
		public Shader samplingPS; //Field offset: 0x28
		public Shader stencilDeferredPS; //Field offset: 0x30
		public Shader fallbackErrorPS; //Field offset: 0x38
		public Shader fallbackLoadingPS; //Field offset: 0x40
		public Shader materialErrorPS; //Field offset: 0x48
		internal Shader coreBlitPS; //Field offset: 0x50
		internal Shader coreBlitColorAndDepthPS; //Field offset: 0x58
		public Shader cameraMotionVector; //Field offset: 0x60
		public Shader objectMotionVector; //Field offset: 0x68

		public ShaderResources() { }

	}

	private bool <isAccessible>k__BackingField; //Field offset: 0x10

	internal bool isAccessible
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected UniversalResourceDataBase() { }

	protected TextureHandle CheckAndGetTextureHandle(ref TextureHandle handle) { }

	protected TextureHandle[] CheckAndGetTextureHandle(ref TextureHandle[] handle) { }

	protected void CheckAndSetTextureHandle(ref TextureHandle handle, in TextureHandle newHandle) { }

	protected void CheckAndSetTextureHandle(ref TextureHandle[] handle, in TextureHandle[] newHandle) { }

	protected bool CheckAndWarnAboutAccessibility() { }

	internal void EndFrame() { }

	internal bool get_isAccessible() { }

	internal void InitFrame() { }

	internal void set_isAccessible(bool value) { }

}

