namespace System.ComponentModel;

[AttributeUsage(32767)]
public class PropertyTabAttribute : Attribute
{
	private Type[] _tabClasses; //Field offset: 0x10
	private string[] _tabClassNames; //Field offset: 0x18
	[CompilerGenerated]
	private PropertyTabScope[] <TabScopes>k__BackingField; //Field offset: 0x20

	public Type[] TabClasses
	{
		 get { } //Length: 800
	}

	protected string[] TabClassNames
	{
		 get { } //Length: 116
	}

	public PropertyTabScope[] TabScopes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public PropertyTabAttribute() { }

	public PropertyTabAttribute(Type tabClass) { }

	public PropertyTabAttribute(string tabClassName) { }

	public PropertyTabAttribute(Type tabClass, PropertyTabScope tabScope) { }

	public PropertyTabAttribute(string tabClassName, PropertyTabScope tabScope) { }

	public override bool Equals(object other) { }

	public bool Equals(PropertyTabAttribute other) { }

	public Type[] get_TabClasses() { }

	protected string[] get_TabClassNames() { }

	[CompilerGenerated]
	public PropertyTabScope[] get_TabScopes() { }

	public override int GetHashCode() { }

	protected void InitializeArrays(string[] tabClassNames, PropertyTabScope[] tabScopes) { }

	protected void InitializeArrays(Type[] tabClasses, PropertyTabScope[] tabScopes) { }

	private void InitializeArrays(string[] tabClassNames, Type[] tabClasses, PropertyTabScope[] tabScopes) { }

	[CompilerGenerated]
	private void set_TabScopes(PropertyTabScope[] value) { }

}

