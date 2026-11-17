namespace System.Diagnostics;

[SwitchLevel(typeof(TraceLevel))]
public class TraceSwitch : Switch
{

	public TraceSwitch(string displayName, string description) { }

	protected override void OnSwitchSettingChanged() { }

	protected override void OnValueChanged() { }

}

