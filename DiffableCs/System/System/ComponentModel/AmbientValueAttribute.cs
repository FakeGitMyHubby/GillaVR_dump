namespace System.ComponentModel;

public sealed class AmbientValueAttribute : Attribute
{
	private readonly object <Value>k__BackingField; //Field offset: 0x10

	public object Value
	{
		 get { } //Length: 8
	}

	public AmbientValueAttribute(Type type, string value) { }

	public AmbientValueAttribute(char value) { }

	public AmbientValueAttribute(byte value) { }

	public AmbientValueAttribute(short value) { }

	public AmbientValueAttribute(int value) { }

	public AmbientValueAttribute(long value) { }

	public AmbientValueAttribute(float value) { }

	public AmbientValueAttribute(double value) { }

	public AmbientValueAttribute(bool value) { }

	public AmbientValueAttribute(string value) { }

	public AmbientValueAttribute(object value) { }

	public override bool Equals(object obj) { }

	public object get_Value() { }

	public override int GetHashCode() { }

}

