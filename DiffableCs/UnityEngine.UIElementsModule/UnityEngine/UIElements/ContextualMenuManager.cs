namespace UnityEngine.UIElements;

public abstract class ContextualMenuManager
{
	[CompilerGenerated]
	private bool <displayMenuHandledOSX>k__BackingField; //Field offset: 0x10

	internal bool displayMenuHandledOSX
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal void AfterPointerUp() { }

	internal void BeforePointerDown() { }

	internal virtual bool CheckIfEventMatches(EventBase evt) { }

	public void DisplayMenu(EventBase triggerEvent, IEventHandler target) { }

	internal void DisplayMenu(EventBase triggerEvent, IEventHandler target, DropdownMenu menu) { }

	protected internal abstract void DoDisplayMenu(DropdownMenu menu, EventBase triggerEvent) { }

	internal static void ResetPointerDown(int pointerId) { }

	[CompilerGenerated]
	internal void set_displayMenuHandledOSX(bool value) { }

}

