namespace UnityEngine.U2D;

public class SpriteAtlasManager
{
	private static class <>O
	{
		public static Comparison<ShaderKeyword> <0>__ShaderKeywordComparer; //Field offset: 0x0

	}

	private static Action<string, Action<SpriteAtlas>> atlasRequested; //Field offset: 0x0
	private static Action<SpriteAtlas> atlasRegistered; //Field offset: 0x8

	public static event Action<SpriteAtlas> atlasRegistered
	{
		 add { } //Length: 208
		 remove { } //Length: 208
	}

	public static void add_atlasRegistered(Action<SpriteAtlas> value) { }

	private static void PostRegisteredAtlas(SpriteAtlas spriteAtlas) { }

	internal static void Register(SpriteAtlas spriteAtlas) { }

	private static void Register_Injected(nint spriteAtlas) { }

	public static void remove_atlasRegistered(Action<SpriteAtlas> value) { }

	private static bool RequestAtlas(string tag) { }

}

