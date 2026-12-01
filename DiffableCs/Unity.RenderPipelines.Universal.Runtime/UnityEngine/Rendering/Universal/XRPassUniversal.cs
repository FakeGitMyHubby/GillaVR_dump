namespace UnityEngine.Rendering.Universal;

internal class XRPassUniversal : XRPass
{
	private bool <isLateLatchEnabled>k__BackingField; //Field offset: 0x764
	private bool <canMarkLateLatch>k__BackingField; //Field offset: 0x765
	private bool <hasMarkedLateLatch>k__BackingField; //Field offset: 0x766
	private bool <canFoveateIntermediatePasses>k__BackingField; //Field offset: 0x767

	internal bool canFoveateIntermediatePasses
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool canMarkLateLatch
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool hasMarkedLateLatch
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool isLateLatchEnabled
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XRPassUniversal() { }

	public static XRPass Create(XRPassCreateInfo createInfo) { }

	internal bool get_canFoveateIntermediatePasses() { }

	internal bool get_canMarkLateLatch() { }

	internal bool get_hasMarkedLateLatch() { }

	internal bool get_isLateLatchEnabled() { }

	public override void Release() { }

	internal void set_canFoveateIntermediatePasses(bool value) { }

	internal void set_canMarkLateLatch(bool value) { }

	internal void set_hasMarkedLateLatch(bool value) { }

	internal void set_isLateLatchEnabled(bool value) { }

}

