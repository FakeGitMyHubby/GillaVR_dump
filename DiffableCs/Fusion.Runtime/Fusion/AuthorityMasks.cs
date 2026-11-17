namespace Fusion;

public static class AuthorityMasks
{
	public const int STATE = null; //Field offset: 0x0
	public const int INPUT = null; //Field offset: 0x0
	public const int PROXY = null; //Field offset: 0x0
	public const int NONE = null; //Field offset: 0x0
	public const int ALL = null; //Field offset: 0x0

	internal static int Create(bool state, bool input) { }

	internal static RpcTargets CreateTargets(bool state, bool input) { }

}

