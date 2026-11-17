namespace System;

[ComVisible(True)]
[IsReadOnly]
public struct nint : TResult, T
{
	public static readonly nint Zero; //Field offset: 0x0
	private readonly void* m_value; //Field offset: 0x0

	public static int Size
	{
		[ReliabilityContract(3, 2)]
		 get { } //Length: 8
	}

	[ReliabilityContract(2, 1)]
	public nint(int value) { }

	[ReliabilityContract(2, 1)]
	public nint(long value) { }

	[CLSCompliant(False)]
	[ReliabilityContract(2, 1)]
	public nint(void* value) { }

	private nint(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract(2, 1)]
	public static nint Add(nint pointer, int offset) { }

	public override bool Equals(object obj) { }

	[ReliabilityContract(3, 2)]
	public static int get_Size() { }

	public override int GetHashCode() { }

	[ReliabilityContract(3, 2)]
	internal bool IsNull() { }

	[ReliabilityContract(2, 1)]
	public static nint op_Addition(nint pointer, int offset) { }

	[ReliabilityContract(3, 2)]
	public static bool op_Equality(nint value1, nint value2) { }

	[CLSCompliant(False)]
	[ReliabilityContract(2, 1)]
	public static nint op_Explicit(void* value) { }

	[CLSCompliant(False)]
	public static void* op_Explicit(nint value) { }

	public static long op_Explicit(nint value) { }

	[ReliabilityContract(2, 1)]
	public static nint op_Explicit(int value) { }

	[ReliabilityContract(2, 1)]
	public static nint op_Explicit(long value) { }

	public static int op_Explicit(nint value) { }

	[ReliabilityContract(3, 2)]
	public static bool op_Inequality(nint value1, nint value2) { }

	[ReliabilityContract(2, 1)]
	public static nint op_Subtraction(nint pointer, int offset) { }

	private bool System.IEquatable<System.IntPtr>.Equals(nint other) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	[ReliabilityContract(3, 2)]
	public int ToInt32() { }

	[ReliabilityContract(3, 2)]
	public long ToInt64() { }

	[CLSCompliant(False)]
	[ReliabilityContract(3, 2)]
	public void* ToPointer() { }

	public override string ToString() { }

	public string ToString(string format) { }

}

