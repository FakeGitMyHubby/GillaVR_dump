namespace UnityEngine.UIElements;

public abstract class PanelChangedEventBase`1
{
	private IPanel <originPanel>k__BackingField; //Field offset: 0x0
	private IPanel <destinationPanel>k__BackingField; //Field offset: 0x0

	public IPanel destinationPanel
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public IPanel originPanel
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected PanelChangedEventBase`1() { }

	public IPanel get_destinationPanel() { }

	public IPanel get_originPanel() { }

	public static TEnterEvent GetPooled(IPanel originPanel, IPanel destinationPanel) { }

	protected override void Init() { }

	private void LocalInit() { }

	private void set_destinationPanel(IPanel value) { }

	private void set_originPanel(IPanel value) { }

}

