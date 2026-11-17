namespace UnityEngine.Rendering;

[AttributeUsage(4, AllowMultiple = False)]
public class SupportedOnRenderPipelineAttribute : Attribute
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(CommandBuffer commandBuffer) { }

	}

	public enum SupportedMode : int
	{
		Unsupported = null,
		Supported = null,
		SupportedByBaseClass = null,
	}

	private static readonly Lazy<Type[]> k_DefaultRenderPipelineAsset; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Type[] <renderPipelineTypes>k__BackingField; //Field offset: 0x10

	public Type[] renderPipelineTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static SupportedOnRenderPipelineAttribute() { }

	public SupportedOnRenderPipelineAttribute(Type renderPipeline) { }

	public SupportedOnRenderPipelineAttribute(Type[] renderPipeline) { }

	[CompilerGenerated]
	public Type[] get_renderPipelineTypes() { }

	public SupportedMode GetSupportedMode(Type renderPipelineAssetType) { }

	internal static SupportedMode GetSupportedMode(Type[] renderPipelineTypes, Type renderPipelineAssetType) { }

	public static bool IsTypeSupportedOnRenderPipeline(Type type, Type renderPipelineAssetType) { }

}

