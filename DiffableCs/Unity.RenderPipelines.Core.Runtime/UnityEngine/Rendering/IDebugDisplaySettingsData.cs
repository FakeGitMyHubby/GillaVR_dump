namespace UnityEngine.Rendering;

public interface IDebugDisplaySettingsData : IEquatable<U>
{

	public IDebugDisplaySettingsPanelDisposable CreatePanel() { }

	public void Reset() { }

}

