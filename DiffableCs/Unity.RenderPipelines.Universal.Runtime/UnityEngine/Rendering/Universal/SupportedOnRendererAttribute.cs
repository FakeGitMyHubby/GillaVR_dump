namespace UnityEngine.Rendering.Universal;

[AttributeUsage(4)]
public class SupportedOnRendererAttribute : Attribute
{
	[CompilerGenerated]
	private readonly Type[] <rendererTypes>k__BackingField; //Field offset: 0x10

	public Type[] rendererTypes
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SupportedOnRendererAttribute(Type renderer) { }

	public SupportedOnRendererAttribute(Type[] renderers) { }

	[CompilerGenerated]
	public Type[] get_rendererTypes() { }

}

