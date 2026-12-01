namespace UnityEngine.Rendering;

public struct ShaderTagId : KeyValuePair<ValueTuple<__Canon, __Il2CppInt32Enum>, __Canon>
{
	public static readonly ShaderTagId none; //Field offset: 0x0
	private int m_Id; //Field offset: 0x0

	internal int id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ShaderTagId(string name) { }

	public override bool Equals(object obj) { }

	public bool Equals(ShaderTagId other) { }

	internal int get_id() { }

	public override int GetHashCode() { }

	public static bool op_Equality(ShaderTagId tag1, ShaderTagId tag2) { }

	public static bool op_Inequality(ShaderTagId tag1, ShaderTagId tag2) { }

	internal void set_id(int value) { }

}

