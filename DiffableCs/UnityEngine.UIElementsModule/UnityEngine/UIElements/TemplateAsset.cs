namespace UnityEngine.UIElements;

internal class TemplateAsset : VisualElementAsset
{
	public struct AttributeOverride
	{
		public string m_ElementName; //Field offset: 0x0
		public string[] m_NamesPath; //Field offset: 0x8
		public string m_AttributeName; //Field offset: 0x10
		public string m_Value; //Field offset: 0x18

	}

	public struct Enumerator : T, IEnumerator<TValue>, T
	{
		private List<VisualElement> iterationList; //Field offset: 0x0
		private int currentIndex; //Field offset: 0x0

		public TElement Current
		{
			 get { } //Length: 192
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 56
		}

		internal Enumerator(UQueryState<TElement> queryState) { }

		public void Dispose() { }

		public TElement get_Current() { }

		public bool MoveNext() { }

		public void Reset() { }

		private object System.Collections.IEnumerator.get_Current() { }

	}

	public static readonly string UxmlInstanceTypeName; //Field offset: 0x0
	private string m_TemplateAlias; //Field offset: 0x88
	private List<SlotUsageEntry> m_SlotUsages; //Field offset: 0x90

	internal List<SlotUsageEntry> slotUsages
	{
		 get { } //Length: 8
	}

	public string templateAlias
	{
		 get { } //Length: 8
	}

	private static TemplateAsset() { }

	internal List<SlotUsageEntry> get_slotUsages() { }

	public string get_templateAlias() { }

}

