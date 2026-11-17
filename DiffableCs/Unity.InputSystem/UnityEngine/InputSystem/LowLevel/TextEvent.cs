namespace UnityEngine.InputSystem.LowLevel;

public struct TextEvent : <>c__DisplayClass4_1<T>
{
	public const int Type = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public int character; //Field offset: 0x14

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static TextEvent Create(int deviceId, char character, double time = null) { }

	public static TextEvent Create(int deviceId, int character, double time = null) { }

	public static TextEvent* From(InputEventPtr eventPtr) { }

	public FourCC get_typeStatic() { }

}

