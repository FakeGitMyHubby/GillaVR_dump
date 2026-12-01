namespace Photon.Voice;

public struct DeviceInfo
{
	public static readonly DeviceInfo Default; //Field offset: 0x0
	private bool <IsDefault>k__BackingField; //Field offset: 0x0
	private int <IDInt>k__BackingField; //Field offset: 0x4
	private string <IDString>k__BackingField; //Field offset: 0x8
	private string <Name>k__BackingField; //Field offset: 0x10
	private DeviceFeatures features; //Field offset: 0x18
	private bool useStringID; //Field offset: 0x20

	public DeviceFeatures Features
	{
		 get { } //Length: 100
	}

	public int IDInt
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string IDString
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool IsDefault
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static DeviceInfo() { }

	public DeviceInfo(string name, DeviceFeatures features = null) { }

	private DeviceInfo(bool isDefault, int idInt, string idString, string name, DeviceFeatures features = null) { }

	public DeviceInfo(int id, string name, DeviceFeatures features = null) { }

	public DeviceInfo(string id, string name, DeviceFeatures features = null) { }

	public override bool Equals(object obj) { }

	public DeviceFeatures get_Features() { }

	public int get_IDInt() { }

	public string get_IDString() { }

	public bool get_IsDefault() { }

	public string get_Name() { }

	public override int GetHashCode() { }

	public static bool op_Equality(DeviceInfo d1, DeviceInfo d2) { }

	public static bool op_Inequality(DeviceInfo d1, DeviceInfo d2) { }

	private void set_IDInt(int value) { }

	private void set_IDString(string value) { }

	private void set_IsDefault(bool value) { }

	private void set_Name(string value) { }

	public override string ToString() { }

}

