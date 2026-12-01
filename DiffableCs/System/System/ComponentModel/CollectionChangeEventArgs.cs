namespace System.ComponentModel;

public class CollectionChangeEventArgs : EventArgs
{
	private readonly CollectionChangeAction <Action>k__BackingField; //Field offset: 0x10
	private readonly object <Element>k__BackingField; //Field offset: 0x18

	public virtual CollectionChangeAction Action
	{
		 get { } //Length: 8
	}

	public virtual object Element
	{
		 get { } //Length: 8
	}

	public CollectionChangeEventArgs(CollectionChangeAction action, object element) { }

	public virtual CollectionChangeAction get_Action() { }

	public virtual object get_Element() { }

}

