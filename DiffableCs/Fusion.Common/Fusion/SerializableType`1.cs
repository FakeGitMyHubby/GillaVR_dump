namespace Fusion;

public struct SerializableType`1 : IEnumerator<TResult>
{
	public string AssemblyQualifiedName; //Field offset: 0x0

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public Type Value
	{
		[IsReadOnly]
		 get { } //Length: 400
	}

	public SerializableType`1(Type type) { }

	[IsReadOnly]
	public SerializableType<BaseType> AsShort() { }

	[IsReadOnly]
	public bool Equals(SerializableType<BaseType> other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public Type get_Value() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static SerializableType<BaseType> op_Implicit(Type type) { }

	public static Type op_Implicit(SerializableType<BaseType> serializableType) { }

}

