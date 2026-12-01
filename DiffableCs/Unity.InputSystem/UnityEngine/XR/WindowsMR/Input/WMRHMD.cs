namespace UnityEngine.XR.WindowsMR.Input;

public class WMRHMD : XRHMD
{
	private ButtonControl <userPresence>k__BackingField; //Field offset: 0x1D8

	public ButtonControl userPresence
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public WMRHMD() { }

	protected override void FinishSetup() { }

	public ButtonControl get_userPresence() { }

	protected void set_userPresence(ButtonControl value) { }

}

