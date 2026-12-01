namespace Fusion.LagCompensation;

public class BVHDraw : T, IntrusiveLinkedListNode<__Canon>
{
	private sealed class <GetEnumerator>d__2 : T, InputStateHistory<TouchState>, T
	{
		private int <>1__state; //Field offset: 0x10
		private ColliderDrawInfo <>2__current; //Field offset: 0x18
		public HitboxColliderContainerDraw <>4__this; //Field offset: 0x20
		private int <i>5__1; //Field offset: 0x28

		private ColliderDrawInfo System.Collections.Generic.IEnumerator<Fusion.LagCompensation.ColliderDrawInfo>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <GetEnumerator>d__2(int <>1__state) { }

		private bool MoveNext() { }

		private ColliderDrawInfo System.Collections.Generic.IEnumerator<Fusion.LagCompensation.ColliderDrawInfo>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	internal HitboxBuffer _buffer; //Field offset: 0x10
	private BVHNodeDrawInfo _drawInfo; //Field offset: 0x18
	private Stack<BVHNode> _reusableStack; //Field offset: 0x20

	internal BVHDraw(HitboxBuffer buffer) { }

	public IEnumerator<BVHNodeDrawInfo> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

