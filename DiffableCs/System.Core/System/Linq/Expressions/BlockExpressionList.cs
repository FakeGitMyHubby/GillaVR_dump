namespace System.Linq.Expressions;

[DefaultMember("Item")]
internal class BlockExpressionList : ICollection<TValue>, T, ICollection<TValue>, T
{
	private class ExtensionInfo
	{
		internal readonly ExpressionType NodeType; //Field offset: 0x10
		internal readonly Type Type; //Field offset: 0x18

	}

	private readonly BlockExpression _block; //Field offset: 0x10
	private readonly Expression _arg0; //Field offset: 0x18

	public int Count
	{
		 get { } //Length: 28
	}

	[ExcludeFromCodeCoverage]
	public bool IsReadOnly
	{
		 get { } //Length: 40
	}

	public Expression Item
	{
		 get { } //Length: 40
		[ExcludeFromCodeCoverage]
		 set { } //Length: 40
	}

	internal BlockExpressionList(BlockExpression provider, Expression arg0) { }

	[ExcludeFromCodeCoverage]
	public void Add(Expression item) { }

	[ExcludeFromCodeCoverage]
	public void Clear() { }

	public bool Contains(Expression item) { }

	public void CopyTo(Expression[] array, int index) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public Expression get_Item(int index) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__18))]
	public IEnumerator<Expression> GetEnumerator() { }

	public int IndexOf(Expression item) { }

	[ExcludeFromCodeCoverage]
	public void Insert(int index, Expression item) { }

	[ExcludeFromCodeCoverage]
	public bool Remove(Expression item) { }

	[ExcludeFromCodeCoverage]
	public void RemoveAt(int index) { }

	[ExcludeFromCodeCoverage]
	public void set_Item(int index, Expression value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

