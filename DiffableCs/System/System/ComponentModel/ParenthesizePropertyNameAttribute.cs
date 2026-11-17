namespace System.ComponentModel;

[AttributeUsage(32767)]
public sealed class ParenthesizePropertyNameAttribute : Attribute
{
	public static readonly ParenthesizePropertyNameAttribute Default; //Field offset: 0x0
	private bool needParenthesis; //Field offset: 0x10

	public bool NeedParenthesis
	{
		 get { } //Length: 8
	}

	private static ParenthesizePropertyNameAttribute() { }

	public ParenthesizePropertyNameAttribute() { }

	public ParenthesizePropertyNameAttribute(bool needParenthesis) { }

	public override bool Equals(object o) { }

	public bool get_NeedParenthesis() { }

	public override int GetHashCode() { }

	public override bool IsDefaultAttribute() { }

}

