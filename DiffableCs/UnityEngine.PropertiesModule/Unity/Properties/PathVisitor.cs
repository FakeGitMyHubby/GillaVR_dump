namespace Unity.Properties;

public abstract class PathVisitor : IEquatable<TKey>, T
{
	[CompilerGenerated]
	private sealed class <GetPropertiesEnumerable>d__4 : IEqualityComparer<TypeHandleRef>, T, IEqualityComparer<Ptr>, T, IEqualityComparer<TransformPath>
	{
		private int <>1__state; //Field offset: 0x0
		private IProperty<TSet> <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private TSet container; //Field offset: 0x0
		public TSet <>3__container; //Field offset: 0x0
		public SetPropertyBagBase<TSet, TElement> <>4__this; //Field offset: 0x0
		private IEnumerator<TElement> <>7__wrap1; //Field offset: 0x0

		private IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 40
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 40
		}

		[DebuggerHidden]
		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<IProperty<TSet>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TSet>>.GetEnumerator() { }

		[DebuggerHidden]
		private IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	private int m_PathIndex; //Field offset: 0x10
	[CompilerGenerated]
	private PropertyPath <Path>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private IProperty <Property>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <ReadonlyVisit>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private VisitReturnCode <ReturnCode>k__BackingField; //Field offset: 0xB4

	public PropertyPath Path
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 36
	}

	private IProperty Property
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool ReadonlyVisit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public VisitReturnCode ReturnCode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	protected PathVisitor() { }

	[CompilerGenerated]
	public PropertyPath get_Path() { }

	[CompilerGenerated]
	private IProperty get_Property() { }

	[CompilerGenerated]
	public bool get_ReadonlyVisit() { }

	[CompilerGenerated]
	public VisitReturnCode get_ReturnCode() { }

	public virtual void Reset() { }

	[CompilerGenerated]
	public void set_Path(PropertyPath value) { }

	[CompilerGenerated]
	private void set_Property(IProperty value) { }

	[CompilerGenerated]
	public void set_ReadonlyVisit(bool value) { }

	[CompilerGenerated]
	protected void set_ReturnCode(VisitReturnCode value) { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TContainer> properties, ref TContainer container) { }

	private void Unity.Properties.IPropertyVisitor.Visit(Property<TContainer, TValue> property, ref TContainer container) { }

	protected virtual void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

}

