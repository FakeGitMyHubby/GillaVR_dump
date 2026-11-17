namespace System.ComponentModel;

[ComVisible(True)]
public abstract class MemberDescriptor
{
	private string name; //Field offset: 0x10
	private string displayName; //Field offset: 0x18
	private int nameHash; //Field offset: 0x20
	private AttributeCollection attributeCollection; //Field offset: 0x28
	private Attribute[] attributes; //Field offset: 0x30
	private Attribute[] originalAttributes; //Field offset: 0x38
	private bool attributesFiltered; //Field offset: 0x40
	private bool attributesFilled; //Field offset: 0x41
	private int metadataVersion; //Field offset: 0x44
	private string category; //Field offset: 0x48
	private string description; //Field offset: 0x50
	private object lockCookie; //Field offset: 0x58

	protected virtual Attribute[] AttributeArray
	{
		 get { } //Length: 32
		 set { } //Length: 288
	}

	public virtual AttributeCollection Attributes
	{
		 get { } //Length: 308
	}

	public virtual string Category
	{
		 get { } //Length: 264
	}

	public virtual string Description
	{
		 get { } //Length: 268
	}

	public virtual bool DesignTimeOnly
	{
		 get { } //Length: 224
	}

	public virtual string DisplayName
	{
		 get { } //Length: 272
	}

	public virtual bool IsBrowsable
	{
		 get { } //Length: 204
	}

	public virtual string Name
	{
		 get { } //Length: 80
	}

	protected virtual int NameHashCode
	{
		 get { } //Length: 8
	}

	protected MemberDescriptor(string name) { }

	protected MemberDescriptor(string name, Attribute[] attributes) { }

	protected MemberDescriptor(MemberDescriptor descr) { }

	protected MemberDescriptor(MemberDescriptor oldMemberDescriptor, Attribute[] newAttributes) { }

	private void CheckAttributesValid() { }

	protected virtual AttributeCollection CreateAttributeCollection() { }

	public override bool Equals(object obj) { }

	protected virtual void FillAttributes(IList attributeList) { }

	private void FilterAttributesIfNeeded() { }

	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType, bool publicOnly) { }

	protected static MethodInfo FindMethod(Type componentClass, string name, Type[] args, Type returnType) { }

	protected virtual Attribute[] get_AttributeArray() { }

	public virtual AttributeCollection get_Attributes() { }

	public virtual string get_Category() { }

	public virtual string get_Description() { }

	public virtual bool get_DesignTimeOnly() { }

	public virtual string get_DisplayName() { }

	public virtual bool get_IsBrowsable() { }

	public virtual string get_Name() { }

	protected virtual int get_NameHashCode() { }

	public override int GetHashCode() { }

	protected virtual object GetInvocationTarget(Type type, object instance) { }

	[Obsolete("This method has been deprecated. Use GetInvocationTarget instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
	protected static object GetInvokee(Type componentClass, object component) { }

	protected static ISite GetSite(object component) { }

	protected virtual void set_AttributeArray(Attribute[] value) { }

}

