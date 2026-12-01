namespace Fusion;

public abstract class PropertyAttribute : PropertyAttribute
{
	private static readonly Lazy<FieldInfo> ApplyToCollectionField; //Field offset: 0x0
	private readonly bool <applyToCollection>k__BackingField; //Field offset: 0x15

	public bool applyToCollection
	{
		 get { } //Length: 8
	}

	private static PropertyAttribute() { }

	public PropertyAttribute(bool applyToCollection = null) { }

	public bool get_applyToCollection() { }

}

