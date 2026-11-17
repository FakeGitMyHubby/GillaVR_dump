namespace System;

[AttributeUsage(32767)]
internal class SRDescriptionAttribute : DescriptionAttribute
{
	private bool isReplaced; //Field offset: 0x18

	public override string Description
	{
		 get { } //Length: 76
	}

	public SRDescriptionAttribute(string description) { }

	public override string get_Description() { }

}

