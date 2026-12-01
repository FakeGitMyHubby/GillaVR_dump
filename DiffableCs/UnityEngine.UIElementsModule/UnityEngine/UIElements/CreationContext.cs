namespace UnityEngine.UIElements;

public struct CreationContext : T
{
	private sealed class <get_templateDependencies>d__34 : IEnumerator<KdTreeNode<TKey, TValue>>, T, IEnumerator<KeyValuePair<TKey, TValue>>, T, IEnumerator<KeyValuePair<TKey, TValue>>
	{
		private int <>1__state; //Field offset: 0x10
		private VisualTreeAsset <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public VisualTreeAsset <>4__this; //Field offset: 0x28
		private HashSet<VisualTreeAsset> <sent>5__2; //Field offset: 0x30
		private Enumerator<UsingEntry> <>7__wrap2; //Field offset: 0x38

		private VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <get_templateDependencies>d__34(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private IEnumerator<VisualTreeAsset> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.VisualTreeAsset>.GetEnumerator() { }

		private VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal struct AttributeOverrideRange
	{
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		internal readonly List<AttributeOverride> attributeOverrides; //Field offset: 0x8

	}

	private VisualElement <target>k__BackingField; //Field offset: 0x0
	private List<int> <veaIdsPath>k__BackingField; //Field offset: 0x8
	private TemplateAsset <templateAsset>k__BackingField; //Field offset: 0x10
	private VisualTreeAsset <visualTreeAsset>k__BackingField; //Field offset: 0x18
	private Dictionary<string, VisualElement> <slotInsertionPoints>k__BackingField; //Field offset: 0x20
	private List<AttributeOverrideRange> <attributeOverrides>k__BackingField; //Field offset: 0x28
	private List<SerializedDataOverrideRange> <serializedDataOverrides>k__BackingField; //Field offset: 0x30
	private List<string> <namesPath>k__BackingField; //Field offset: 0x38

	internal List<AttributeOverrideRange> attributeOverrides
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal bool hasOverrides
	{
		 get { } //Length: 124
	}

	private List<string> namesPath
	{
		 set { } //Length: 8
	}

	internal List<SerializedDataOverrideRange> serializedDataOverrides
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Dictionary<string, VisualElement> slotInsertionPoints
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public VisualElement target
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal TemplateAsset templateAsset
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal List<int> veaIdsPath
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public VisualTreeAsset visualTreeAsset
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, List<SerializedDataOverrideRange> serializedDataOverrides, VisualTreeAsset vta, VisualElement target, List<int> veaIdsPath, List<string> namesPath, TemplateAsset ta) { }

	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, VisualTreeAsset vta, VisualElement target) { }

	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, VisualTreeAsset vta, VisualElement target) { }

	internal CreationContext(VisualTreeAsset vta) { }

	public override bool Equals(object obj) { }

	public bool Equals(CreationContext other) { }

	internal List<AttributeOverrideRange> get_attributeOverrides() { }

	internal bool get_hasOverrides() { }

	internal List<SerializedDataOverrideRange> get_serializedDataOverrides() { }

	public Dictionary<string, VisualElement> get_slotInsertionPoints() { }

	public VisualElement get_target() { }

	internal TemplateAsset get_templateAsset() { }

	internal List<int> get_veaIdsPath() { }

	public VisualTreeAsset get_visualTreeAsset() { }

	public override int GetHashCode() { }

	private void set_attributeOverrides(List<AttributeOverrideRange> value) { }

	private void set_namesPath(List<string> value) { }

	private void set_serializedDataOverrides(List<SerializedDataOverrideRange> value) { }

	private void set_slotInsertionPoints(Dictionary<string, VisualElement> value) { }

	private void set_target(VisualElement value) { }

	private void set_templateAsset(TemplateAsset value) { }

	private void set_veaIdsPath(List<int> value) { }

	private void set_visualTreeAsset(VisualTreeAsset value) { }

}

