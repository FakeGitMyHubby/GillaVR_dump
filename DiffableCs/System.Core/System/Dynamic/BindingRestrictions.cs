namespace System.Dynamic;

[DebuggerDisplay("{DebugView}")]
[DebuggerTypeProxy(typeof(BindingRestrictionsProxy))]
public abstract class BindingRestrictions
{
	private struct AndNode
	{
		internal int Depth; //Field offset: 0x0
		internal Expression Node; //Field offset: 0x8

	}

	private sealed class CustomRestriction : BindingRestrictions
	{
		private readonly Expression _expression; //Field offset: 0x10

		internal CustomRestriction(Expression expression) { }

		public override bool Equals(object obj) { }

		internal override Expression GetExpression() { }

		public override int GetHashCode() { }

	}

	private sealed class InstanceRestriction : BindingRestrictions
	{
		private readonly Expression _expression; //Field offset: 0x10
		private readonly object _instance; //Field offset: 0x18

		internal InstanceRestriction(Expression parameter, object instance) { }

		public override bool Equals(object obj) { }

		internal override Expression GetExpression() { }

		public override int GetHashCode() { }

	}

	private sealed class MergedRestriction : BindingRestrictions
	{
		internal readonly BindingRestrictions Left; //Field offset: 0x10
		internal readonly BindingRestrictions Right; //Field offset: 0x18

		internal MergedRestriction(BindingRestrictions left, BindingRestrictions right) { }

		internal override Expression GetExpression() { }

	}

	private sealed class TestBuilder
	{
		private class Enumerator : T, IComparable<T>, T
		{
			private readonly ReadOnlyCollectionBuilder<T> _builder; //Field offset: 0x0
			private readonly int _version; //Field offset: 0x0
			private int _index; //Field offset: 0x0
			private T _current; //Field offset: 0x0

			public T Current
			{
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				 get { } //Length: 68
			}

			internal Enumerator(ReadOnlyCollectionBuilder<T> builder) { }

			public void Dispose() { }

			public T get_Current() { }

			public bool MoveNext() { }

			private object System.Collections.IEnumerator.get_Current() { }

			private void System.Collections.IEnumerator.Reset() { }

		}

		private readonly HashSet<BindingRestrictions> _unique; //Field offset: 0x10
		private readonly Stack<AndNode> _tests; //Field offset: 0x18

		public TestBuilder() { }

		internal void Append(BindingRestrictions restrictions) { }

		private void Push(Expression node, int depth) { }

		internal Expression ToExpression() { }

	}

	private sealed class TypeRestriction : BindingRestrictions
	{
		private readonly Expression _expression; //Field offset: 0x10
		private readonly Type _type; //Field offset: 0x18

		internal TypeRestriction(Expression parameter, Type type) { }

		public override bool Equals(object obj) { }

		internal override Expression GetExpression() { }

		public override int GetHashCode() { }

	}

	public static readonly BindingRestrictions Empty; //Field offset: 0x0

	private static BindingRestrictions() { }

	private BindingRestrictions() { }

	internal abstract Expression GetExpression() { }

	public static BindingRestrictions GetInstanceRestriction(Expression expression, object instance) { }

	public static BindingRestrictions GetTypeRestriction(Expression expression, Type type) { }

	internal static BindingRestrictions GetTypeRestriction(DynamicMetaObject obj) { }

	public BindingRestrictions Merge(BindingRestrictions restrictions) { }

	public Expression ToExpression() { }

}

