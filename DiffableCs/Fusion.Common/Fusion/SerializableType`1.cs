namespace Fusion;

public struct SerializableType`1 : T
{
	public string AssemblyQualifiedName; //Field offset: 0x0

	public bool IsValid
	{
		 get { } //Length: 32
	}

	public Type Value
	{
		 get { } //Length: 400
	}

	public SerializableType`1(Type type) { }

	public SerializableType<T> AsShort() { }

	public bool Equals(SerializableType<T> other) { }

	public override bool Equals(object obj) { }

	public bool get_IsValid() { }

	public Type get_Value() { }

	public override int GetHashCode() { }

	public static SerializableType<T> op_Implicit(Type type) { }

	public static Type op_Implicit(SerializableType<T> serializableType) { }

}

