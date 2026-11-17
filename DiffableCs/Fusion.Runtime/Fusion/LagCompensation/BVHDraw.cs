namespace Fusion.LagCompensation;

public class BVHDraw : Action<T, object>, T
{
	[CompilerGenerated]
	private sealed class <GetEnumerator>d__2 : Action<Outcome>, T, Action<GlyphsEnumerable>
	{
		private int <>1__state; //Field offset: 0x10
		private ColliderDrawInfo <>2__current; //Field offset: 0x18
		public HitboxColliderContainerDraw <>4__this; //Field offset: 0x20
		private int <i>5__1; //Field offset: 0x28

		private ColliderDrawInfo System.Collections.Generic.IEnumerator<Fusion.LagCompensation.ColliderDrawInfo>.Current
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
		public <GetEnumerator>d__2(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private ColliderDrawInfo System.Collections.Generic.IEnumerator<Fusion.LagCompensation.ColliderDrawInfo>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	internal HitboxBuffer _buffer; //Field offset: 0x10
	private BVHNodeDrawInfo _drawInfo; //Field offset: 0x18
	private Stack<BVHNode> _reusableStack; //Field offset: 0x20

	internal BVHDraw(HitboxBuffer buffer) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__4))]
	public IEnumerator<BVHNodeDrawInfo> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

