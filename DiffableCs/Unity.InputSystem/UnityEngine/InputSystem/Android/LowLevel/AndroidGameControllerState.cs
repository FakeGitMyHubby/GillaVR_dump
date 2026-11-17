namespace UnityEngine.InputSystem.Android.LowLevel;

public struct AndroidGameControllerState : T14
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <axis>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	private class Enumerator : T, T13, T
	{
		private readonly TouchHistory m_Owner; //Field offset: 0x10
		private int m_Index; //Field offset: 0x30

		public Touch Current
		{
			 get { } //Length: 64
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 124
		}

		internal Enumerator(TouchHistory owner) { }

		public void Dispose() { }

		public Touch get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public class Variants
	{
		public const string Gamepad = null; //Field offset: 0x0
		public const string Joystick = null; //Field offset: 0x0
		public const string DPadAxes = null; //Field offset: 0x0
		public const string DPadButtons = null; //Field offset: 0x0

		public Variants() { }

	}

	public const int MaxAxes = null; //Field offset: 0x0
	public const int MaxButtons = null; //Field offset: 0x0
	internal const uint kAxisOffset = null; //Field offset: 0x0
	public static FourCC kFormat; //Field offset: 0x0
	[FixedBuffer(typeof(uint), 7)]
	[InputControl(name = "dpad", layout = "Dpad", bit = 19, sizeInBits = 4, variants = "DpadButtons")]
	[InputControl(name = "dpad/up", bit = 19, variants = "DpadButtons")]
	[InputControl(name = "dpad/down", bit = 20, variants = "DpadButtons")]
	[InputControl(name = "dpad/left", bit = 21, variants = "DpadButtons")]
	[InputControl(name = "dpad/right", bit = 22, variants = "DpadButtons")]
	[InputControl(name = "buttonSouth", bit = 96, variants = "Gamepad")]
	[InputControl(name = "buttonWest", bit = 99, variants = "Gamepad")]
	[InputControl(name = "buttonNorth", bit = 100, variants = "Gamepad")]
	[InputControl(name = "buttonEast", bit = 97, variants = "Gamepad")]
	[InputControl(name = "leftStickPress", bit = 106, variants = "Gamepad")]
	[InputControl(name = "rightStickPress", bit = 107, variants = "Gamepad")]
	[InputControl(name = "leftShoulder", bit = 102, variants = "Gamepad")]
	[InputControl(name = "rightShoulder", bit = 103, variants = "Gamepad")]
	[InputControl(name = "start", bit = 108, variants = "Gamepad")]
	[InputControl(name = "select", bit = 109, variants = "Gamepad")]
	public <buttons>e__FixedBuffer buttons; //Field offset: 0x0
	[FixedBuffer(typeof(float), 48)]
	[InputControl(name = "rightStick/y", offset = 12, variants = "Gamepad", parameters = "invert")]
	[InputControl(name = "rightStick/x", variants = "Gamepad")]
	[InputControl(name = "rightStick", offset = 72, sizeInBits = 128, variants = "Gamepad")]
	[InputControl(name = "leftStick/down", variants = "Gamepad", parameters = "invert=false,clamp=1,clampMin=0,clampMax=1.0")]
	[InputControl(name = "leftStick/up", variants = "Gamepad", parameters = "invert,clamp=1,clampMin=-1.0,clampMax=0.0")]
	[InputControl(name = "leftStick/y", variants = "Gamepad", parameters = "invert")]
	[InputControl(name = "rightStick/up", offset = 12, variants = "Gamepad", parameters = "invert,clamp=1,clampMin=-1.0,clampMax=0.0")]
	[InputControl(name = "leftStick", variants = "Gamepad")]
	[InputControl(name = "leftTrigger", offset = 120, parameters = "clamp=1,clampMin=0,clampMax=1.0", variants = "Gamepad")]
	[InputControl(name = "dpad/up", offset = 4, bit = 0, sizeInBits = 32, format = "FLT", parameters = "clamp=3,clampConstant=0,clampMin=-1,clampMax=0,invert", variants = "DpadAxes")]
	[InputControl(name = "dpad/down", offset = 4, bit = 0, sizeInBits = 32, format = "FLT", parameters = "clamp=3,clampConstant=0,clampMin=0,clampMax=1", variants = "DpadAxes")]
	[InputControl(name = "dpad/left", offset = 0, bit = 0, sizeInBits = 32, format = "FLT", parameters = "clamp=3,clampConstant=0,clampMin=-1,clampMax=0,invert", variants = "DpadAxes")]
	[InputControl(name = "dpad/right", offset = 0, bit = 0, sizeInBits = 32, format = "FLT", parameters = "clamp=3,clampConstant=0,clampMin=0,clampMax=1", variants = "DpadAxes")]
	[InputControl(name = "dpad", layout = "Dpad", offset = 88, format = "VEC2", sizeInBits = 64, variants = "DpadAxes")]
	[InputControl(name = "rightTrigger", offset = 116, parameters = "clamp=1,clampMin=0,clampMax=1.0", variants = "Gamepad")]
	[InputControl(name = "rightStick/down", offset = 12, variants = "Gamepad", parameters = "invert=false,clamp=1,clampMin=0,clampMax=1.0")]
	public <axis>e__FixedBuffer axis; //Field offset: 0x1C

	public FourCC format
	{
		 get { } //Length: 88
	}

	private static AndroidGameControllerState() { }

	public FourCC get_format() { }

	public AndroidGameControllerState WithAxis(AndroidAxis axis, float value) { }

	public AndroidGameControllerState WithButton(AndroidKeyCode code, bool value = null) { }

}

