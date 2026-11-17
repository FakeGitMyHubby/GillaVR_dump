namespace Fusion;

[IsReadOnly]
public struct NetworkLoadSceneParameters : Action<UpdateUserDataResult>
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_LOAD_ID = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_LOAD_ID = null; //Field offset: 0x0
	internal const int BYTE_OF__FLAGS = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF__FLAGS = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public readonly NetworkSceneLoadId LoadId; //Field offset: 0x0
	private readonly NetworkLoadSceneParametersFlags _flags; //Field offset: 0x1

	internal NetworkLoadSceneParametersFlags Flags
	{
		 get { } //Length: 8
	}

	public bool IsActiveOnLoad
	{
		 get { } //Length: 12
	}

	public bool IsLocalPhysics2D
	{
		 get { } //Length: 12
	}

	public bool IsLocalPhysics3D
	{
		 get { } //Length: 12
	}

	public bool IsSingleLoad
	{
		 get { } //Length: 12
	}

	public LoadSceneMode LoadSceneMode
	{
		 get { } //Length: 16
	}

	public LoadSceneParameters LoadSceneParameters
	{
		 get { } //Length: 44
	}

	public LocalPhysicsMode LocalPhysicsMode
	{
		 get { } //Length: 12
	}

	internal NetworkLoadSceneParameters(NetworkSceneLoadId loadId, NetworkLoadSceneParametersFlags flags) { }

	public bool Equals(NetworkLoadSceneParameters other) { }

	public override bool Equals(object obj) { }

	internal NetworkLoadSceneParametersFlags get_Flags() { }

	public bool get_IsActiveOnLoad() { }

	public bool get_IsLocalPhysics2D() { }

	public bool get_IsLocalPhysics3D() { }

	public bool get_IsSingleLoad() { }

	public LoadSceneMode get_LoadSceneMode() { }

	public LoadSceneParameters get_LoadSceneParameters() { }

	public LocalPhysicsMode get_LocalPhysicsMode() { }

	public override int GetHashCode() { }

	public static bool op_Equality(NetworkLoadSceneParameters left, NetworkLoadSceneParameters right) { }

	public static bool op_Inequality(NetworkLoadSceneParameters left, NetworkLoadSceneParameters right) { }

	public override string ToString() { }

}

