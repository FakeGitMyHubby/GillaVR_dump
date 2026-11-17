namespace Unity.Properties;

public abstract class Property`2 : T, IEnumerator<Rune>, T, IEnumerator<Match>
{
	private List<Attribute> m_Attributes; //Field offset: 0x0

	public abstract bool IsReadOnly
	{
		 get { } //Length: 0
	}

	public abstract string Name
	{
		 get { } //Length: 0
	}

	private List<Attribute> Unity.Properties.Internal.IAttributes.Attributes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected Property`2() { }

	public void Accept(IPropertyVisitor visitor, ref TContainer container) { }

	protected void AddAttribute(Attribute attribute) { }

	protected void AddAttributes(IEnumerable<Attribute> attributes) { }

	public Type DeclaredValueType() { }

	public abstract bool get_IsReadOnly() { }

	public abstract string get_Name() { }

	public TAttribute GetAttribute() { }

	public abstract TValue GetValue(ref TContainer container) { }

	public bool HasAttribute() { }

	public abstract void SetValue(ref TContainer container, TValue value) { }

	private void Unity.Properties.Internal.IAttributes.AddAttribute(Attribute attribute) { }

	private void Unity.Properties.Internal.IAttributes.AddAttributes(IEnumerable<Attribute> attributes) { }

	private AttributesScope Unity.Properties.Internal.IAttributes.CreateAttributesScope(IAttributes attributes) { }

	private List<Attribute> Unity.Properties.Internal.IAttributes.get_Attributes() { }

	private void Unity.Properties.Internal.IAttributes.set_Attributes(List<Attribute> value) { }

}

