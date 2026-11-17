namespace UnityEngine.UIElements;

[EventCategory(12)]
public abstract class PanelChangedEventBase`1
{
	[CompilerGenerated]
	private IPanel <originPanel>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private IPanel <destinationPanel>k__BackingField; //Field offset: 0x0

	public IPanel destinationPanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public IPanel originPanel
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected PanelChangedEventBase`1() { }

	[CompilerGenerated]
	public IPanel get_destinationPanel() { }

	[CompilerGenerated]
	public IPanel get_originPanel() { }

	public static T GetPooled(IPanel originPanel, IPanel destinationPanel) { }

	protected override void Init() { }

	private void LocalInit() { }

	[CompilerGenerated]
	private void set_destinationPanel(IPanel value) { }

	[CompilerGenerated]
	private void set_originPanel(IPanel value) { }

}

