namespace System;

[CLSCompliant(False)]
[ComVisible(True)]
[IsReadOnly]
public struct nuint : T, T
{
	public static readonly nuint Zero; //Field offset: 0x0
	private readonly void* _pointer; //Field offset: 0x0

	public static int Size
	{
		 get { } //Length: 8
	}

	private static nuint() { }

	[CLSCompliant(False)]
	public nuint(void* value) { }

	public nuint(ulong value) { }

	public nuint(uint value) { }

	public override bool Equals(object obj) { }

	public static int get_Size() { }

	public override int GetHashCode() { }

	public static bool op_Equality(nuint value1, nuint value2) { }

	public static nuint op_Explicit(ulong value) { }

	[CLSCompliant(False)]
	public static void* op_Explicit(nuint value) { }

	public static nuint op_Explicit(uint value) { }

	public static bool op_Inequality(nuint value1, nuint value2) { }

	private bool System.IEquatable<System.UIntPtr>.Equals(nuint other) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[CLSCompliant(False)]
	public void* ToPointer() { }

	public override string ToString() { }

	public uint ToUInt32() { }

	public ulong ToUInt64() { }

}

