namespace System;

[ClassInterface(2)]
[ComVisible(True)]
public class object
{

	[ReliabilityContract(3, 1)]
	public object() { }

	public virtual bool Equals(object obj) { }

	public static bool Equals(object objA, object objB) { }

	private void FieldGetter(string typeName, string fieldName, ref object val) { }

	private void FieldSetter(string typeName, string fieldName, object val) { }

	[ReliabilityContract(3, 2)]
	protected virtual void Finalize() { }

	public virtual int GetHashCode() { }

	public Type GetType() { }

	internal static int InternalGetHashCode(object o) { }

	protected object MemberwiseClone() { }

	[ReliabilityContract(3, 2)]
	public static bool ReferenceEquals(object objA, object objB) { }

	public virtual string ToString() { }

}

