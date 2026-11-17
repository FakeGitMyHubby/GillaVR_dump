namespace UnityEngine.Rendering;

public class DebugDisplaySettingsUI : T8
{
	[DisplayInfo(name = "Display Stats", order = -2147483648)]
	private class StatsPanel : DebugDisplaySettingsPanel
	{
		private readonly DebugDisplaySettingsStats<TProfileId> m_Data; //Field offset: 0x0

		public override Flags Flags
		{
			 get { } //Length: 8
		}

		public StatsPanel(DebugDisplaySettingsStats<TProfileId> displaySettingsStats) { }

		public override void Dispose() { }

		public override Flags get_Flags() { }

	}

	private IEnumerable<IDebugDisplaySettingsPanelDisposable> m_DisposablePanels; //Field offset: 0x10
	private IDebugDisplaySettings m_Settings; //Field offset: 0x18

	public DebugDisplaySettingsUI() { }

	private void DebugUIOpened(UIMode uiMode, bool isOpen) { }

	public Action GetReset() { }

	internal void InitializeDebugUI() { }

	public void RegisterDebug(IDebugDisplaySettings settings) { }

	private void Reset() { }

	public void UnregisterDebug() { }

}

