namespace Fusion;

public struct SerializableType : ObjectPool<GetPropertyVisitor>
{
	public struct <values>e__FixedBuffer
	{
		public long FixedElementField; //Field offset: 0x0

	}

	private static readonly Regex s_shortNameRegex; //Field offset: 0x0
	public string AssemblyQualifiedName; //Field offset: 0x0

	public bool IsValid
	{
		 get { } //Length: 32
	}

	public Type Value
	{
		 get { } //Length: 1064
	}

	private static SerializableType() { }

	public SerializableType(Type type) { }

	public SerializableType(string type) { }

	public SerializableType AsShort() { }

	public bool Equals(SerializableType other) { }

	public override bool Equals(object obj) { }

	public bool get_IsValid() { }

	public Type get_Value() { }

	public override int GetHashCode() { }

	public static string GetShortAssemblyQualifiedName(Type type) { }

	internal static string GetShortAssemblyQualifiedName(string assemblyQualifiedName) { }

	public static SerializableType op_Implicit(Type type) { }

	public static Type op_Implicit(SerializableType serializableType) { }

}

