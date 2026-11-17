namespace System.Runtime.Serialization;

[AttributeUsage(256, Inherited = False, AllowMultiple = False)]
public sealed class EnumMemberAttribute : Attribute
{
	private string value; //Field offset: 0x10
	private bool isValueSetExplicitly; //Field offset: 0x18

	public bool IsValueSetExplicitly
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 8
	}

	public bool get_IsValueSetExplicitly() { }

	public string get_Value() { }

}

