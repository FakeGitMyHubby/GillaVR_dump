namespace System.ComponentModel;

public class CollectionChangeEventArgs : EventArgs
{
	[CompilerGenerated]
	private readonly CollectionChangeAction <Action>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly object <Element>k__BackingField; //Field offset: 0x18

	public virtual CollectionChangeAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public virtual object Element
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CollectionChangeEventArgs(CollectionChangeAction action, object element) { }

	[CompilerGenerated]
	public virtual CollectionChangeAction get_Action() { }

	[CompilerGenerated]
	public virtual object get_Element() { }

}

