namespace System.Collections.Generic;

internal delegate TreeWalkPredicate`1
{

	public TreeWalkPredicate`1(object object, nint method) { }

	public virtual bool Invoke(Node<T> node) { }

}

