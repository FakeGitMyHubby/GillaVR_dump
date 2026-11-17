namespace UnityEngine.InputSystem.Utilities;

public struct FourCC : Action<T>
{
	private int m_Code; //Field offset: 0x0

	public FourCC(int code) { }

	public FourCC(char a, char b = null, char c = null, char d = null) { }

	public FourCC(string str) { }

	public bool Equals(FourCC other) { }

	public override bool Equals(object obj) { }

	public static FourCC FromInt32(int i) { }

	public override int GetHashCode() { }

	public static bool op_Equality(FourCC left, FourCC right) { }

	public static int op_Implicit(FourCC fourCC) { }

	public static FourCC op_Implicit(int i) { }

	public static bool op_Inequality(FourCC left, FourCC right) { }

	public static int ToInt32(FourCC fourCC) { }

	public override string ToString() { }

}

