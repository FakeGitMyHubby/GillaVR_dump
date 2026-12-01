namespace Fusion;

public class ReadOnlyAttribute : DecoratingPropertyAttribute
{
	private bool <InPlayMode>k__BackingField; //Field offset: 0x16
	private bool <InEditMode>k__BackingField; //Field offset: 0x17

	public bool InEditMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool InPlayMode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ReadOnlyAttribute() { }

	public bool get_InEditMode() { }

	public bool get_InPlayMode() { }

	public void set_InEditMode(bool value) { }

	public void set_InPlayMode(bool value) { }

}

