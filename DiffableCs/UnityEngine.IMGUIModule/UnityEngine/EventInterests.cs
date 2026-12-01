namespace UnityEngine;

internal struct EventInterests
{
	private bool <wantsMouseMove>k__BackingField; //Field offset: 0x0
	private bool <wantsMouseEnterLeaveWindow>k__BackingField; //Field offset: 0x1
	private bool <wantsLessLayoutEvents>k__BackingField; //Field offset: 0x2

	public bool wantsLessLayoutEvents
	{
		 get { } //Length: 8
	}

	public bool wantsMouseEnterLeaveWindow
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool wantsMouseMove
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool get_wantsLessLayoutEvents() { }

	public bool get_wantsMouseEnterLeaveWindow() { }

	public bool get_wantsMouseMove() { }

	public void set_wantsMouseEnterLeaveWindow(bool value) { }

	public void set_wantsMouseMove(bool value) { }

	public bool WantsEvent(EventType type) { }

	public bool WantsLayoutPass(EventType type) { }

}

