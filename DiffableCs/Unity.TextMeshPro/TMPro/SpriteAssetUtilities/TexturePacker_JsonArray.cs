namespace TMPro.SpriteAssetUtilities;

public class TexturePacker_JsonArray
{
	[CompilerGenerated]
	private sealed class <DelayedMaterialRebuild>d__19 : T, Func<Ratio, Ratio, bool>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public TextMeshProUGUI <>4__this; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <DelayedMaterialRebuild>d__19(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	public struct Frame
	{
		public string filename; //Field offset: 0x0
		public SpriteFrame frame; //Field offset: 0x8
		public bool rotated; //Field offset: 0x18
		public bool trimmed; //Field offset: 0x19
		public SpriteFrame spriteSourceSize; //Field offset: 0x1C
		public SpriteSize sourceSize; //Field offset: 0x2C
		public Vector2 pivot; //Field offset: 0x34

	}

	public struct Meta
	{
		public string app; //Field offset: 0x0
		public string version; //Field offset: 0x8
		public string image; //Field offset: 0x10
		public string format; //Field offset: 0x18
		public SpriteSize size; //Field offset: 0x20
		public float scale; //Field offset: 0x28
		public string smartupdate; //Field offset: 0x30

	}

	public struct SpriteFrame
	{
		public float x; //Field offset: 0x0
		public float y; //Field offset: 0x4
		public float w; //Field offset: 0x8
		public float h; //Field offset: 0xC

		public override string ToString() { }

	}

	public struct SpriteSize
	{
		public float w; //Field offset: 0x0
		public float h; //Field offset: 0x4

		public override string ToString() { }

	}


	public TexturePacker_JsonArray() { }

}

