namespace Fusion;

public class SpaceAfterAttribute : DecoratingPropertyAttribute
{
	public const int DefaultOrder = null; //Field offset: 0x0
	public readonly float Height; //Field offset: 0x18

	public SpaceAfterAttribute(float height = null) { }

}

