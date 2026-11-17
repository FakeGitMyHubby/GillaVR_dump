namespace Fusion;

public class NormalizedRectAttribute : PropertyAttribute
{
	public bool InvertY; //Field offset: 0x15
	public float AspectRatio; //Field offset: 0x18

	public NormalizedRectAttribute(bool invertY = null, float aspectRatio = null) { }

}

