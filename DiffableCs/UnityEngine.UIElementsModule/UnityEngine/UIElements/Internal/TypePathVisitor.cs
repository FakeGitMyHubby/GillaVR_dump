namespace UnityEngine.UIElements.Internal;

internal class TypePathVisitor : IEnumerator<PlayerRef>, T, IEnumerator<PlayerRef>
{
	private PropertyPath <Path>k__BackingField; //Field offset: 0x10
	private Type <resolvedType>k__BackingField; //Field offset: 0xA0
	private VisitReturnCode <ReturnCode>k__BackingField; //Field offset: 0xA8
	private Type m_LastType; //Field offset: 0xB0
	private int m_PathIndex; //Field offset: 0xB8

	public PropertyPath Path
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	private Type resolvedType
	{
		 set { } //Length: 8
	}

	public VisitReturnCode ReturnCode
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public TypePathVisitor() { }

	public PropertyPath get_Path() { }

	public VisitReturnCode get_ReturnCode() { }

	private static Type GetElementType(Type type) { }

	private bool IsLastPartReached() { }

	public void Reset() { }

	public void set_Path(PropertyPath value) { }

	private void set_resolvedType(Type value) { }

	internal void set_ReturnCode(VisitReturnCode value) { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TElement> properties, ref TElement container) { }

	private void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TContainer> property, ref TContainer container) { }

	private void Unity.Properties.ITypeVisitor.Visit() { }

}

