namespace System.Diagnostics;

public abstract class Switch
{
	private static List<WeakReference> switches; //Field offset: 0x0
	private static int s_LastCollectionCount; //Field offset: 0x8
	private object switchSettings; //Field offset: 0x10
	private readonly string description; //Field offset: 0x18
	private readonly string displayName; //Field offset: 0x20
	private int switchSetting; //Field offset: 0x28
	private bool initialized; //Field offset: 0x2C
	private bool initializing; //Field offset: 0x2D
	private string switchValueString; //Field offset: 0x30
	private string defaultValue; //Field offset: 0x38
	private object m_intializedLock; //Field offset: 0x40

	private object IntializedLock
	{
		 get { } //Length: 112
	}

	protected int SwitchSetting
	{
		 get { } //Length: 68
		 set { } //Length: 320
	}

	protected string Value
	{
		 get { } //Length: 32
	}

	private static void _pruneCachedSwitches() { }

	private static Switch() { }

	protected Switch(string displayName, string description) { }

	protected Switch(string displayName, string description, string defaultSwitchValue) { }

	private object get_IntializedLock() { }

	protected int get_SwitchSetting() { }

	protected string get_Value() { }

	private void Initialize() { }

	private bool InitializeConfigSettings() { }

	private bool InitializeWithStatus() { }

	protected virtual void OnSwitchSettingChanged() { }

	protected virtual void OnValueChanged() { }

	protected void set_SwitchSetting(int value) { }

}

