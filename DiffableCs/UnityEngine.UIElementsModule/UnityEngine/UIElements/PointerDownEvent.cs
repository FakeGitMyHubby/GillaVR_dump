namespace UnityEngine.UIElements;

[EventCategory(3)]
public sealed class PointerDownEvent
{
	public class TrackedPointerState : RuntimePointerState
	{
		public Vector3 worldPosition; //Field offset: 0x34
		public Quaternion worldOrientation; //Field offset: 0x40
		public float maxDistance; //Field offset: 0x50

		public Ray worldRay
		{
			 get { } //Length: 300
		}

		public TrackedPointerState() { }

		public Ray get_worldRay() { }

		public override void Reset() { }

	}


	private static PointerDownEvent() { }

	public PointerDownEvent() { }

	internal override void Dispatch(BaseVisualElementPanel panel) { }

	internal override IMouseEvent GetPooledCompatibilityMouseEvent() { }

	protected override void Init() { }

	private void LocalInit() { }

	protected internal override void PostDispatch(IPanel panel) { }

	protected internal override void PreDispatch(IPanel panel) { }

}

