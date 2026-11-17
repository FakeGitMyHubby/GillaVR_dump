namespace Fusion;

public struct SerializableType : T
{
	[CompilerGenerated]
	[UnsafeValueType]
	public struct <values>e__FixedBuffer
	{
		public long FixedElementField; //Field offset: 0x0

	}

	private static readonly Regex s_shortNameRegex; //Field offset: 0x0
	public string AssemblyQualifiedName; //Field offset: 0x0

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 32
	}

	public Type Value
	{
		[IsReadOnly]
		 get { } //Length: 1064
	}

	private static SerializableType() { }

	public SerializableType(Type type) { }

	public SerializableType(string type) { }

	[IsReadOnly]
	public SerializableType AsShort() { }

	[IsReadOnly]
	public bool Equals(SerializableType other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public Type get_Value() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static string GetShortAssemblyQualifiedName(Type type) { }

	internal static string GetShortAssemblyQualifiedName(string assemblyQualifiedName) { }

	public static SerializableType op_Implicit(Type type) { }

	public static Type op_Implicit(SerializableType serializableType) { }

}

