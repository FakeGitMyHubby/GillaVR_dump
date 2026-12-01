namespace Fusion;

internal struct IntrusiveLinkedListNode`1 : ObjectPool<List<T>>
{
	public T Next; //Field offset: 0x0
	public T Prev; //Field offset: 0x0

	public bool Equals(IntrusiveLinkedListNode<T> other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

	public static bool op_Equality(IntrusiveLinkedListNode<T> a, IntrusiveLinkedListNode<T> b) { }

	public static bool op_Inequality(IntrusiveLinkedListNode<T> a, IntrusiveLinkedListNode<T> b) { }

	public override string ToString() { }

}

