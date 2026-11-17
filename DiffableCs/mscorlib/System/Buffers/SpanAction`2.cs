namespace System.Buffers;

public delegate SpanAction`2
{

	public SpanAction`2(object object, nint method) { }

	public virtual void Invoke(Span<T> span, TArg arg) { }

}

