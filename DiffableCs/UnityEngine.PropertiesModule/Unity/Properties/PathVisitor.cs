namespace Unity.Properties;

public abstract class PathVisitor : T, PlayFabRequestEvent<GetMultiplayerSessionLogsBySessionIdRequest>
{
	private sealed class <GetPropertiesEnumerable>d__4 : T, PlayFabRequestEvent<GetItemModerationStateRequest>, T, PlayFabRequestEvent<GetItemPublishStatusRequest>, T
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
			 get { } //Length: 40
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 40
		}

		public <GetPropertiesEnumerable>d__4(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<IProperty<TSet>> System.Collections.Generic.IEnumerable<Unity.Properties.IProperty<TSet>>.GetEnumerator() { }

		private IProperty<TSet> System.Collections.Generic.IEnumerator<Unity.Properties.IProperty<TSet>>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private int m_PathIndex; //Field offset: 0x10
	private PropertyPath <Path>k__BackingField; //Field offset: 0x18
	private IProperty <Property>k__BackingField; //Field offset: 0xA8
	private bool <ReadonlyVisit>k__BackingField; //Field offset: 0xB0
	private VisitReturnCode <ReturnCode>k__BackingField; //Field offset: 0xB4

	public PropertyPath Path
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	private IProperty Property
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool ReadonlyVisit
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public VisitReturnCode ReturnCode
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	protected PathVisitor() { }

	public PropertyPath get_Path() { }

	private IProperty get_Property() { }

	public bool get_ReadonlyVisit() { }

	public VisitReturnCode get_ReturnCode() { }

	public virtual void Reset() { }

	public void set_Path(PropertyPath value) { }

	private void set_Property(IProperty value) { }

	public void set_ReadonlyVisit(bool value) { }

	protected void set_ReturnCode(VisitReturnCode value) { }

	private void Unity.Properties.IPropertyBagVisitor.Visit(IPropertyBag<TList> properties, ref TList container) { }

	private void Unity.Properties.IPropertyVisitor.Visit(Property<TElement, TContainer> property, ref TElement container) { }

	protected virtual void VisitPath(Property<TContainer, TValue> property, ref TContainer container, ref TValue value) { }

}

