namespace System.Diagnostics;

public class SourceSwitch : Switch
{

	public SourceLevels Level
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public SourceSwitch(string displayName, string defaultSwitchValue) { }

	public SourceLevels get_Level() { }

	protected override void OnValueChanged() { }

	public void set_Level(SourceLevels value) { }

}

