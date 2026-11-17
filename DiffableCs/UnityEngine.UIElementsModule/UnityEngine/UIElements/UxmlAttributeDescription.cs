namespace UnityEngine.UIElements;

[Obsolete("UxmlTraits system is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
public abstract class UxmlAttributeDescription
{
	public struct UxmlSerializedDataOverride
	{
		public int m_ElementId; //Field offset: 0x0
		public List<int> m_ElementIdsPath; //Field offset: 0x8
		[SerializeReference]
		public UxmlSerializedData m_SerializedData; //Field offset: 0x10

	}

	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <typeNamespace>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private Use <use>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private UxmlTypeRestriction <restriction>k__BackingField; //Field offset: 0x30

	public string name
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public UxmlTypeRestriction restriction
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected internal string type
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected string typeNamespace
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Use use
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected UxmlAttributeDescription() { }

	[CompilerGenerated]
	public void set_name(string value) { }

	[CompilerGenerated]
	public void set_restriction(UxmlTypeRestriction value) { }

	[CompilerGenerated]
	protected internal void set_type(string value) { }

	[CompilerGenerated]
	protected void set_typeNamespace(string value) { }

	[CompilerGenerated]
	public void set_use(Use value) { }

}

