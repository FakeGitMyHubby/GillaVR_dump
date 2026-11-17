namespace Fusion;

[AttributeUsage(256, AllowMultiple = False)]
public abstract class PropertyAttribute : PropertyAttribute
{
	private static readonly Lazy<FieldInfo> ApplyToCollectionField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly bool <applyToCollection>k__BackingField; //Field offset: 0x15

	public bool applyToCollection
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static PropertyAttribute() { }

	public PropertyAttribute(bool applyToCollection = null) { }

	[CompilerGenerated]
	public bool get_applyToCollection() { }

}

