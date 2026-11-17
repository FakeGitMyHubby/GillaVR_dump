namespace UnityEngine.InputSystem.Layouts;

public struct InputDeviceDescription : T
{
	internal struct RefInstance : T
	{

		public void Dispose() { }

	}

	[SerializeField]
	private string m_InterfaceName; //Field offset: 0x0
	[SerializeField]
	private string m_DeviceClass; //Field offset: 0x8
	[SerializeField]
	private string m_Manufacturer; //Field offset: 0x10
	[SerializeField]
	private string m_Product; //Field offset: 0x18
	[SerializeField]
	private string m_Serial; //Field offset: 0x20
	[SerializeField]
	private string m_Version; //Field offset: 0x28
	[SerializeField]
	private string m_Capabilities; //Field offset: 0x30

	public string capabilities
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string deviceClass
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool empty
	{
		 get { } //Length: 132
	}

	public string interfaceName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string manufacturer
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string product
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string serial
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string version
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal static bool ComparePropertyToDeviceDescriptor(string propertyName, JsonString propertyValue, string deviceDescriptor) { }

	public override bool Equals(object obj) { }

	public bool Equals(InputDeviceDescription other) { }

	public static InputDeviceDescription FromJson(string json) { }

	public string get_capabilities() { }

	public string get_deviceClass() { }

	public bool get_empty() { }

	public string get_interfaceName() { }

	public string get_manufacturer() { }

	public string get_product() { }

	public string get_serial() { }

	public string get_version() { }

	public override int GetHashCode() { }

	public static bool op_Equality(InputDeviceDescription left, InputDeviceDescription right) { }

	public static bool op_Inequality(InputDeviceDescription left, InputDeviceDescription right) { }

	public void set_capabilities(string value) { }

	public void set_deviceClass(string value) { }

	public void set_interfaceName(string value) { }

	public void set_manufacturer(string value) { }

	public void set_product(string value) { }

	public void set_serial(string value) { }

	public void set_version(string value) { }

	public string ToJson() { }

	public override string ToString() { }

}

