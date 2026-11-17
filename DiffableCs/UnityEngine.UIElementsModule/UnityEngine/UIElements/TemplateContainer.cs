namespace UnityEngine.UIElements;

[HideInInspector]
[UxmlElement("Instance")]
public class TemplateContainer : BindableElement
{
	internal static readonly BindingId templateIdProperty; //Field offset: 0x0
	internal static readonly BindingId templateSourceProperty; //Field offset: 0x98
	[CompilerGenerated]
	private string <templateId>k__BackingField; //Field offset: 0x1C0
	private VisualElement m_ContentContainer; //Field offset: 0x1C8
	private VisualTreeAsset m_TemplateSource; //Field offset: 0x1D0

	public override VisualElement contentContainer
	{
		 get { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	public string templateId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	[CreateProperty(ReadOnly = True)]
	public VisualTreeAsset templateSource
	{
		 get { } //Length: 8
		internal set { } //Length: 16
	}

	private static TemplateContainer() { }

	public TemplateContainer() { }

	public TemplateContainer(string templateId) { }

	internal TemplateContainer(string templateId, VisualTreeAsset templateSource) { }

	public override VisualElement get_contentContainer() { }

	[CompilerGenerated]
	public string get_templateId() { }

	public VisualTreeAsset get_templateSource() { }

	[CompilerGenerated]
	private void set_templateId(string value) { }

	internal void set_templateSource(VisualTreeAsset value) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SetContentContainer(VisualElement content) { }

}

