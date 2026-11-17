namespace UnityEngine.InputSystem.Android.LowLevel;

internal struct AndroidDeviceCapabilities
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <buttons>e__FixedBuffer
	{
		public uint FixedElementField; //Field offset: 0x0

	}

	public string deviceDescriptor; //Field offset: 0x0
	public int productId; //Field offset: 0x8
	public int vendorId; //Field offset: 0xC
	public bool isVirtual; //Field offset: 0x10
	public AndroidAxis[] motionAxes; //Field offset: 0x18
	public AndroidInputSource inputSources; //Field offset: 0x20

	public static AndroidDeviceCapabilities FromJson(string json) { }

	public string ToJson() { }

	public override string ToString() { }

}

