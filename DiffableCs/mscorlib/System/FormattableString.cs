namespace System;

public abstract class FormattableString : T
{

	public abstract int ArgumentCount
	{
		 get { } //Length: 0
	}

	public abstract string Format
	{
		 get { } //Length: 0
	}

	protected FormattableString() { }

	public abstract int get_ArgumentCount() { }

	public abstract string get_Format() { }

	public abstract object GetArgument(int index) { }

	public abstract object[] GetArguments() { }

	public static string Invariant(FormattableString formattable) { }

	private string System.IFormattable.ToString(string ignored, IFormatProvider formatProvider) { }

	public abstract string ToString(IFormatProvider formatProvider) { }

	public override string ToString() { }

}

