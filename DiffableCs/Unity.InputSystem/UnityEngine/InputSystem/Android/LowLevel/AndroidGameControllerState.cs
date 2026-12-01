namespace UnityEngine.InputSystem.Android.LowLevel;

public struct AndroidGameControllerState : T
{
	public struct <axis>e__FixedBuffer
	{
		public float FixedElementField; //Field offset: 0x0

	}

	private class Enumerator : IEquatable<EventCallbackWrapper>, T, IEquatable<TextureIdentifier>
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
	public <buttons>e__FixedBuffer buttons; //Field offset: 0x0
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

