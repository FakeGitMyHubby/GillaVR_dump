namespace UnityEngine.Rendering;

public class VolumeComponent : ScriptableObject
{
	private struct ActiveComparer : T9
	{

		public int Compare(Vector2 a, Vector2 b) { }

	}

	public sealed class Indent : PropertyAttribute
	{
		public readonly int relativeAmount; //Field offset: 0x18

		public Indent(int relativeAmount = null) { }

	}

	public bool active; //Field offset: 0x18
	[CompilerGenerated]
	private string <displayName>k__BackingField; //Field offset: 0x20
	internal VolumeParameter[] parameterList; //Field offset: 0x28
	private ReadOnlyCollection<VolumeParameter> m_ParameterReadOnlyCollection; //Field offset: 0x30

	[Obsolete("Use DisplayInfo attribute to define a display name instead. #from(6000.3)", False)]
	public string displayName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public ReadOnlyCollection<VolumeParameter> parameters
	{
		 get { } //Length: 152
	}

	public VolumeComponent() { }

	public bool AnyPropertiesIsOverridden() { }

	internal static void FindParameters(object o, List<VolumeParameter> parameters, Func<FieldInfo, bool> filter = null) { }

	[CompilerGenerated]
	public string get_displayName() { }

	public ReadOnlyCollection<VolumeParameter> get_parameters() { }

	public int GetStateHash() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Override(VolumeComponent state, float interpFactor) { }

	public void Release() { }

	[CompilerGenerated]
	protected void set_displayName(string value) { }

	public void SetAllOverridesTo(bool state) { }

	internal void SetOverridesTo(IEnumerable<VolumeParameter> enumerable, bool state) { }

}

