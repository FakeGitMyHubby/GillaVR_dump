namespace UnityEngine.UIElements;

public class RepeatButton : TextElement
{
	public static readonly string ussClassName; //Field offset: 0x0
	private Clickable m_Clickable; //Field offset: 0x2C0
	private bool m_AcceptClicksIfDisabled; //Field offset: 0x2C8

	internal bool acceptClicksIfDisabled
	{
		 set { } //Length: 48
	}

	private static RepeatButton() { }

	public RepeatButton() { }

	public RepeatButton(Action clickEvent, long delay, long interval) { }

	internal void AddAction(Action clickEvent) { }

	internal void set_acceptClicksIfDisabled(bool value) { }

	public void SetAction(Action clickEvent, long delay, long interval) { }

}

