namespace UnityEngine.UIElements.Internal;

internal class TypePathVisitor : TResult, T, TResult
{
	[CompilerGenerated]
	private PropertyPath <Path>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Type <resolvedType>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private VisitReturnCode <ReturnCode>k__BackingField; //Field offset: 0xA8
	private Type m_LastType; //Field offset: 0xB0
	private int m_PathIndex; //Field offset: 0xB8

	public PropertyPath Path
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 36
	}

	private Type resolvedType
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VisitReturnCode ReturnCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public TypePathVisitor() { }

	[CompilerGenerated]
	public PropertyPath get_Path() { }

	[CompilerGenerated]
	public VisitReturnCode get_ReturnCode() { }

	private static Type GetElementType(Type type) { }

	private bool IsLastPartReached() { }

	public void Reset() { }

	[CompilerGenerated]
	public void set_Path(PropertyPath value) { }

	[CompilerGenerated]
	private void set_resolvedType(Type value) { }

	[CompilerGenerated]
	internal void set_ReturnCode(VisitReturnCode value) { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	private void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container) { }

	private void Unity.Properties.ITypeVisitor.Visit() { }

}

