namespace System.Linq.Expressions;

internal class BlockExpressionList : T, List<PlayerStatisticVersion>, T, List<PointerEventData>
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

	public bool IsReadOnly
	{
		 get { } //Length: 40
	}

	public Expression Item
	{
		 get { } //Length: 40
		 set { } //Length: 40
	}

	internal BlockExpressionList(BlockExpression provider, Expression arg0) { }

	public void Add(Expression item) { }

	public void Clear() { }

	public bool Contains(Expression item) { }

	public void CopyTo(Expression[] array, int index) { }

	public int get_Count() { }

	public bool get_IsReadOnly() { }

	public Expression get_Item(int index) { }

	public IEnumerator<Expression> GetEnumerator() { }

	public int IndexOf(Expression item) { }

	public void Insert(int index, Expression item) { }

	public bool Remove(Expression item) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, Expression value) { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

