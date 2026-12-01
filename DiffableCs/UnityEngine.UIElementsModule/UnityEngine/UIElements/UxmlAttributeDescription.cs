namespace UnityEngine.UIElements;

public abstract class UxmlAttributeDescription
{
	public struct UxmlSerializedDataOverride
	{
		public int m_ElementId; //Field offset: 0x0
		public List<int> m_ElementIdsPath; //Field offset: 0x8
		public UxmlSerializedData m_SerializedData; //Field offset: 0x10

	}

	private string <name>k__BackingField; //Field offset: 0x10
	private string <type>k__BackingField; //Field offset: 0x18
	private string <typeNamespace>k__BackingField; //Field offset: 0x20
	private Use <use>k__BackingField; //Field offset: 0x28
	private UxmlTypeRestriction <restriction>k__BackingField; //Field offset: 0x30

	public string name
	{
		 set { } //Length: 8
	}

	public UxmlTypeRestriction restriction
	{
		 set { } //Length: 8
	}

	protected internal string type
	{
		 set { } //Length: 8
	}

	protected string typeNamespace
	{
		 set { } //Length: 8
	}

	public Use use
	{
		 set { } //Length: 8
	}

	protected UxmlAttributeDescription() { }

	public void set_name(string value) { }

	public void set_restriction(UxmlTypeRestriction value) { }

	protected internal void set_type(string value) { }

	protected void set_typeNamespace(string value) { }

	public void set_use(Use value) { }

}

