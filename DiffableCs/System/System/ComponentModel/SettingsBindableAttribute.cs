namespace System.ComponentModel;

public sealed class SettingsBindableAttribute : Attribute
{
	public static readonly SettingsBindableAttribute Yes; //Field offset: 0x0
	public static readonly SettingsBindableAttribute No; //Field offset: 0x8
	private readonly bool <Bindable>k__BackingField; //Field offset: 0x10

	public bool Bindable
	{
		 get { } //Length: 8
	}

	private static SettingsBindableAttribute() { }

	public SettingsBindableAttribute(bool bindable) { }

	public override bool Equals(object obj) { }

	public bool get_Bindable() { }

	public override int GetHashCode() { }

}

