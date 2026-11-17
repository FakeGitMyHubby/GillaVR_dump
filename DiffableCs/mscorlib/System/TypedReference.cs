namespace System;

[CLSCompliant(False)]
[ComVisible(True)]
[IsByRefLike]
[NonVersionable]
public struct TypedReference
{
	private RuntimeTypeHandle type; //Field offset: 0x0
	private nint Value; //Field offset: 0x8
	private nint Type; //Field offset: 0x10

	internal bool IsNull
	{
		 get { } //Length: 32
	}

	public override bool Equals(object o) { }

	internal bool get_IsNull() { }

	public override int GetHashCode() { }

	private static void InternalMakeTypedReference(void* result, object target, nint[] flds, RuntimeType lastFieldType) { }

	[CLSCompliant(False)]
	public static TypedReference MakeTypedReference(object target, FieldInfo[] flds) { }

	[CLSCompliant(False)]
	public static void SetTypedReference(TypedReference target, object value) { }

}

