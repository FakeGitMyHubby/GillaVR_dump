namespace UnityEngine.U2D;

[NativeHeader("Runtime/Graphics/SpriteFrame.h")]
[NativeHeader("Runtime/2D/SpriteAtlas/SpriteAtlas.h")]
public class SpriteAtlas : Object
{

	public bool CanBindTo(Sprite sprite) { }

	private static bool CanBindTo_Injected(nint _unity_self, nint sprite) { }

}

