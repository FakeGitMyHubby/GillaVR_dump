namespace Liv.Lck.Core.FFI;

internal struct GameInfo
{
	public nint GameName; //Field offset: 0x0
	public nint GameVersion; //Field offset: 0x8
	public nint ProjectName; //Field offset: 0x10
	public nint CompanyName; //Field offset: 0x18
	public nint EngineVersion; //Field offset: 0x20
	public nint RenderPipeline; //Field offset: 0x28
	public nint GraphicsAPI; //Field offset: 0x30
	public nint Platform; //Field offset: 0x38
	public nint PersistentDataPath; //Field offset: 0x40
	public nint InteractionSystems; //Field offset: 0x48

	private GameInfo(GameInfo gameInfo) { }

	public static GameInfo AllocateFromGameInfo(GameInfo gameInfo) { }

	public void Free() { }

}

