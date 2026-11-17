namespace UnityEngine.Rendering;

[DebuggerDisplay("{m_Value} ({m_OverrideState})")]
public class ObjectParameter`1
{
	public enum DisplayType : int
	{
		Checkbox = null,
		EnumPopup = null,
	}

	[CompilerGenerated]
	private ReadOnlyCollection<VolumeParameter> <parameters>k__BackingField; //Field offset: 0x0

	public sealed override bool overrideState
	{
		 get { } //Length: 8
		 set { } //Length: 12
	}

	internal ReadOnlyCollection<VolumeParameter> parameters
	{
		[CompilerGenerated]
		 get { } //Length: 36
		[CompilerGenerated]
		private set { } //Length: 28
	}

	public sealed override T value
	{
		 get { } //Length: 60
		 set { } //Length: 1096
	}

	public ObjectParameter`1(T value) { }

	[CompilerGenerated]
	private VolumeParameter <set_value>b__9_2(FieldInfo t) { }

	public sealed override bool get_overrideState() { }

	[CompilerGenerated]
	internal ReadOnlyCollection<VolumeParameter> get_parameters() { }

	public sealed override T get_value() { }

	internal override void Interp(VolumeParameter from, VolumeParameter to, float t) { }

	public sealed override void set_overrideState(bool value) { }

	[CompilerGenerated]
	private void set_parameters(ReadOnlyCollection<VolumeParameter> value) { }

	public sealed override void set_value(T value) { }

}

