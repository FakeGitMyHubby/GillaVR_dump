namespace System.ComponentModel;

[DefaultMember("Item")]
public class ComponentCollection : ReadOnlyCollectionBase
{

	public virtual IComponent Item
	{
		 get { } //Length: 1376
	}

	public virtual IComponent Item
	{
		 get { } //Length: 144
	}

	public ComponentCollection(IComponent[] components) { }

	public void CopyTo(IComponent[] array, int index) { }

	public virtual IComponent get_Item(string name) { }

	public virtual IComponent get_Item(int index) { }

}

