namespace Fusion;

internal struct IntrusiveLinkedListNode`1 : T
{
	public T Next; //Field offset: 0x0
	public T Prev; //Field offset: 0x0

	[IsReadOnly]
	public bool Equals(IntrusiveLinkedListNode<T> other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(IntrusiveLinkedListNode<T> a, IntrusiveLinkedListNode<T> b) { }

	public static bool op_Inequality(IntrusiveLinkedListNode<T> a, IntrusiveLinkedListNode<T> b) { }

	[IsReadOnly]
	public override string ToString() { }

}

