namespace UnityEngine.Rendering.Universal;

internal class XRPassUniversal : XRPass
{
	[CompilerGenerated]
	private bool <isLateLatchEnabled>k__BackingField; //Field offset: 0x764
	[CompilerGenerated]
	private bool <canMarkLateLatch>k__BackingField; //Field offset: 0x765
	[CompilerGenerated]
	private bool <hasMarkedLateLatch>k__BackingField; //Field offset: 0x766
	[CompilerGenerated]
	private bool <canFoveateIntermediatePasses>k__BackingField; //Field offset: 0x767

	internal bool canFoveateIntermediatePasses
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool canMarkLateLatch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool hasMarkedLateLatch
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal bool isLateLatchEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public XRPassUniversal() { }

	public static XRPass Create(XRPassCreateInfo createInfo) { }

	[CompilerGenerated]
	internal bool get_canFoveateIntermediatePasses() { }

	[CompilerGenerated]
	internal bool get_canMarkLateLatch() { }

	[CompilerGenerated]
	internal bool get_hasMarkedLateLatch() { }

	[CompilerGenerated]
	internal bool get_isLateLatchEnabled() { }

	public override void Release() { }

	[CompilerGenerated]
	internal void set_canFoveateIntermediatePasses(bool value) { }

	[CompilerGenerated]
	internal void set_canMarkLateLatch(bool value) { }

	[CompilerGenerated]
	internal void set_hasMarkedLateLatch(bool value) { }

	[CompilerGenerated]
	internal void set_isLateLatchEnabled(bool value) { }

}

