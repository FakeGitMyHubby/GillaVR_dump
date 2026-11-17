namespace UnityEngine.UIElements;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal class TemplateAsset : VisualElementAsset
{
	public struct AttributeOverride
	{
		public string m_ElementName; //Field offset: 0x0
		public string[] m_NamesPath; //Field offset: 0x8
		public string m_AttributeName; //Field offset: 0x10
		public string m_Value; //Field offset: 0x18

	}

	public struct Enumerator : T, ResType, T
	{
		private List<VisualElement> iterationList; //Field offset: 0x0
		private int currentIndex; //Field offset: 0x0

		public T Current
		{
			 get { } //Length: 192
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 56
		}

		internal Enumerator(UQueryState<T> queryState) { }

		public void Dispose() { }

		public T get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public static readonly string UxmlInstanceTypeName; //Field offset: 0x0
	[SerializeField]
	private string m_TemplateAlias; //Field offset: 0x88
	[SerializeField]
	private List<SlotUsageEntry> m_SlotUsages; //Field offset: 0x90

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<SlotUsageEntry> slotUsages
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 8
	}

	public string templateAlias
	{
		 get { } //Length: 8
	}

	private static TemplateAsset() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal List<SlotUsageEntry> get_slotUsages() { }

	public string get_templateAlias() { }

}

