namespace UnityEngine.InputSystem.LowLevel;

public struct EnableIMECompositionCommand : IIndexable<U>
{
	internal const int kSize = null; //Field offset: 0x0
	public InputDeviceCommand baseCommand; //Field offset: 0x0
	private byte m_ImeEnabled; //Field offset: 0x8

	public bool imeEnabled
	{
		 get { } //Length: 16
	}

	public static FourCC Type
	{
		 get { } //Length: 48
	}

	public FourCC typeStatic
	{
		 get { } //Length: 48
	}

	public static EnableIMECompositionCommand Create(bool enabled) { }

	public bool get_imeEnabled() { }

	public static FourCC get_Type() { }

	public FourCC get_typeStatic() { }

}

