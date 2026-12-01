namespace UnityEngine.InputSystem.LowLevel;

public struct IMECompositionEvent : T
{
	internal const int kIMECharBufferSize = null; //Field offset: 0x0
	public const int Type = null; //Field offset: 0x0
	public InputEvent baseEvent; //Field offset: 0x0
	public IMECompositionString compositionString; //Field offset: 0x14

	public FourCC typeStatic
	{
		 get { } //Length: 12
	}

	public static IMECompositionEvent Create(int deviceId, string compositionString, double time) { }

	public FourCC get_typeStatic() { }

}

