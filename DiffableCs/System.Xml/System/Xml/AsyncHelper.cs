namespace System.Xml;

[Extension]
internal static class AsyncHelper
{
	public static readonly Task DoneTask; //Field offset: 0x0
	public static readonly Task<bool> DoneTaskTrue; //Field offset: 0x8
	public static readonly Task<bool> DoneTaskFalse; //Field offset: 0x10
	public static readonly Task<int> DoneTaskZero; //Field offset: 0x18

	private static AsyncHelper() { }

}

