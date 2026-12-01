namespace UnityEngine.UIElements;

internal struct StyleValueHandle : T
{
	private StyleValueType m_ValueType; //Field offset: 0x0
	internal int valueIndex; //Field offset: 0x4

	public StyleValueType valueType
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal StyleValueHandle(int valueIndex, StyleValueType valueType) { }

	public bool Equals(StyleValueHandle other) { }

	public override bool Equals(object obj) { }

	public StyleValueType get_valueType() { }

	public override int GetHashCode() { }

	public bool IsVarFunction() { }

	internal void set_valueType(StyleValueType value) { }

}

