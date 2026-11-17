namespace Fusion;

public abstract class DecoratingPropertyAttribute : PropertyAttribute
{
	public const int DefaultOrder = null; //Field offset: 0x0

	protected DecoratingPropertyAttribute(bool applyToCollection = null) { }

	protected DecoratingPropertyAttribute(int order, bool applyToCollection = null) { }

}

