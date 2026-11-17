namespace UnityEngine.Rendering;

public abstract class RenderPipelineGlobalSettings : ScriptableObject, T
{
	[CompilerGenerated]
	private readonly Dictionary<Type, int> <settingsMap>k__BackingField; //Field offset: 0x18

	protected virtual List<IRenderPipelineGraphicsSettings> settingsList
	{
		 get { } //Length: 556
	}

	private Dictionary<Type, int> settingsMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected RenderPipelineGlobalSettings() { }

	protected internal bool Contains(Type type) { }

	protected virtual List<IRenderPipelineGraphicsSettings> get_settingsList() { }

	[CompilerGenerated]
	private Dictionary<Type, int> get_settingsMap() { }

	protected internal bool GetSettingsImplementingInterface(out List<TSettingsInterfaceType> settings) { }

	public virtual void OnAfterDeserialize() { }

	public virtual void OnBeforeSerialize() { }

	private void RecreateSettingsMap() { }

	protected internal bool TryGet(Type type, out IRenderPipelineGraphicsSettings settings) { }

	protected internal bool TryGetFirstSettingsImplementingInterface(out TSettingsInterfaceType settings) { }

}

