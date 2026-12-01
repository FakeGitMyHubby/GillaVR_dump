namespace UnityEngine;

public sealed class SpriteRenderer : Renderer
{
	private UnityEvent<SpriteRenderer> m_SpriteChangeEvent; //Field offset: 0x18

	private void InvokeSpriteChanged() { }

}

