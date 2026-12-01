namespace UnityEngine.Rendering.Universal;

public class SupportedOnRendererAttribute : Attribute
{
	private readonly Type[] <rendererTypes>k__BackingField; //Field offset: 0x10

	public Type[] rendererTypes
	{
		 get { } //Length: 8
	}

	public SupportedOnRendererAttribute(Type renderer) { }

	public SupportedOnRendererAttribute(Type[] renderers) { }

	public Type[] get_rendererTypes() { }

}

