namespace System.ComponentModel;

public class ListChangedEventArgs : EventArgs
{
	private readonly ListChangedType <ListChangedType>k__BackingField; //Field offset: 0x10
	private readonly int <NewIndex>k__BackingField; //Field offset: 0x14
	private readonly int <OldIndex>k__BackingField; //Field offset: 0x18
	private readonly PropertyDescriptor <PropertyDescriptor>k__BackingField; //Field offset: 0x20

	public ListChangedType ListChangedType
	{
		 get { } //Length: 8
	}

	public int NewIndex
	{
		 get { } //Length: 8
	}

	public int OldIndex
	{
		 get { } //Length: 8
	}

	public PropertyDescriptor PropertyDescriptor
	{
		 get { } //Length: 8
	}

	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex) { }

	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, PropertyDescriptor propDesc) { }

	public ListChangedEventArgs(ListChangedType listChangedType, PropertyDescriptor propDesc) { }

	public ListChangedEventArgs(ListChangedType listChangedType, int newIndex, int oldIndex) { }

	public ListChangedType get_ListChangedType() { }

	public int get_NewIndex() { }

	public int get_OldIndex() { }

	public PropertyDescriptor get_PropertyDescriptor() { }

}

