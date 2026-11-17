namespace UnityEngine.UIElements;

public class DropdownMenu
{
	private List<DropdownMenuItem> m_MenuItems; //Field offset: 0x10
	private DropdownMenuEventInfo m_DropdownMenuEventInfo; //Field offset: 0x18
	[CompilerGenerated]
	private bool <repaintPanelBeforeDisplay>k__BackingField; //Field offset: 0x20

	internal int Count
	{
		 get { } //Length: 72
	}

	internal bool repaintPanelBeforeDisplay
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public DropdownMenu() { }

	public void AppendAction(string actionName, Action<DropdownMenuAction> action, Func<DropdownMenuAction, Status> actionStatusCallback, object userData = null) { }

	internal int get_Count() { }

	public void InsertSeparator(string subMenuPath, int atIndex) { }

	public List<DropdownMenuItem> MenuItems() { }

	public void PrepareForDisplay(EventBase e) { }

	[CompilerGenerated]
	internal void set_repaintPanelBeforeDisplay(bool value) { }

}

