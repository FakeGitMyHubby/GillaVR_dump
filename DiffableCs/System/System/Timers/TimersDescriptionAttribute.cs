namespace System.Timers;

public class TimersDescriptionAttribute : DescriptionAttribute
{
	private bool replaced; //Field offset: 0x18

	public override string Description
	{
		 get { } //Length: 76
	}

	public TimersDescriptionAttribute(string description) { }

	public override string get_Description() { }

}

