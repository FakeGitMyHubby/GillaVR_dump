namespace UnityEngine.Rendering;

public interface IDebugDisplaySettingsData : T
{

	public IDebugDisplaySettingsPanelDisposable CreatePanel() { }

	public void Reset() { }

}

