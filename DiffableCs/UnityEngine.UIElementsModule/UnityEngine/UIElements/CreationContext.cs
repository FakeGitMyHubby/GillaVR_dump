namespace UnityEngine.UIElements;

public struct CreationContext : T
{
	[CompilerGenerated]
	private sealed class <get_templateDependencies>d__34 : U, T, U, T, T2
	{
		private int <>1__state; //Field offset: 0x10
		private VisualTreeAsset <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public VisualTreeAsset <>4__this; //Field offset: 0x28
		private HashSet<VisualTreeAsset> <sent>5__2; //Field offset: 0x30
		private Enumerator<UsingEntry> <>7__wrap2; //Field offset: 0x38

		private VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <get_templateDependencies>d__34(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<VisualTreeAsset> System.Collections.Generic.IEnumerable<UnityEngine.UIElements.VisualTreeAsset>.GetEnumerator() { }

		[DebuggerHidden]
		private VisualTreeAsset System.Collections.Generic.IEnumerator<UnityEngine.UIElements.VisualTreeAsset>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal struct AttributeOverrideRange
	{
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		internal readonly List<AttributeOverride> attributeOverrides; //Field offset: 0x8

	}

	[CompilerGenerated]
	private VisualElement <target>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private List<int> <veaIdsPath>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private TemplateAsset <templateAsset>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private VisualTreeAsset <visualTreeAsset>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Dictionary<string, VisualElement> <slotInsertionPoints>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private List<AttributeOverrideRange> <attributeOverrides>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private List<SerializedDataOverrideRange> <serializedDataOverrides>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private List<string> <namesPath>k__BackingField; //Field offset: 0x38

	internal List<AttributeOverrideRange> attributeOverrides
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal bool hasOverrides
	{
		 get { } //Length: 124
	}

	private List<string> namesPath
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal List<SerializedDataOverrideRange> serializedDataOverrides
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Dictionary<string, VisualElement> slotInsertionPoints
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public VisualElement target
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal TemplateAsset templateAsset
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<int> veaIdsPath
	{
		[CompilerGenerated]
		[IsReadOnly]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public VisualTreeAsset visualTreeAsset
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, List<SerializedDataOverrideRange> serializedDataOverrides, VisualTreeAsset vta, VisualElement target, List<int> veaIdsPath, List<string> namesPath, TemplateAsset ta) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, List<AttributeOverrideRange> attributeOverrides, VisualTreeAsset vta, VisualElement target) { }

	internal CreationContext(Dictionary<string, VisualElement> slotInsertionPoints, VisualTreeAsset vta, VisualElement target) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal CreationContext(VisualTreeAsset vta) { }

	public override bool Equals(object obj) { }

	public bool Equals(CreationContext other) { }

	[CompilerGenerated]
	[IsReadOnly]
	internal List<AttributeOverrideRange> get_attributeOverrides() { }

	internal bool get_hasOverrides() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal List<SerializedDataOverrideRange> get_serializedDataOverrides() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Dictionary<string, VisualElement> get_slotInsertionPoints() { }

	[CompilerGenerated]
	[IsReadOnly]
	public VisualElement get_target() { }

	[CompilerGenerated]
	[IsReadOnly]
	internal TemplateAsset get_templateAsset() { }

	[CompilerGenerated]
	[IsReadOnly]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<int> get_veaIdsPath() { }

	[CompilerGenerated]
	[IsReadOnly]
	public VisualTreeAsset get_visualTreeAsset() { }

	public override int GetHashCode() { }

	[CompilerGenerated]
	private void set_attributeOverrides(List<AttributeOverrideRange> value) { }

	[CompilerGenerated]
	private void set_namesPath(List<string> value) { }

	[CompilerGenerated]
	private void set_serializedDataOverrides(List<SerializedDataOverrideRange> value) { }

	[CompilerGenerated]
	private void set_slotInsertionPoints(Dictionary<string, VisualElement> value) { }

	[CompilerGenerated]
	private void set_target(VisualElement value) { }

	[CompilerGenerated]
	private void set_templateAsset(TemplateAsset value) { }

	[CompilerGenerated]
	private void set_veaIdsPath(List<int> value) { }

	[CompilerGenerated]
	private void set_visualTreeAsset(VisualTreeAsset value) { }

}

