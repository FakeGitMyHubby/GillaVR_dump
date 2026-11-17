namespace UnityEngine.InputSystem.LowLevel;

internal struct JoystickState : T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <idBuffer>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	[InputControl(name = "trigger", displayName = "Trigger", layout = "Button", usages = new IL2CPP_TYPE_STRING[] {"PrimaryTrigger", "PrimaryAction", "Submit"}, bit = 4)]
	public int buttons; //Field offset: 0x0
	[InputControl(displayName = "Stick", layout = "Stick", usage = "Primary2DMotion", processors = "stickDeadzone")]
	public Vector2 stick; //Field offset: 0x4

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC kFormat
	{
		 get { } //Length: 48
	}

	public FourCC get_format() { }

	public static FourCC get_kFormat() { }

}

