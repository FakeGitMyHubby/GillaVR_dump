namespace Unity.Burst.CompilerServices;

[AttributeUsage(64, AllowMultiple = True)]
public class IgnoreWarningAttribute : Attribute
{

	public IgnoreWarningAttribute(int warning) { }

}

