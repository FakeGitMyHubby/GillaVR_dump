namespace Fusion.LagCompensation;

public class SnapshotHistoryDraw : Action<ExtraDataActionInput>, T
{
	public struct ContactData
	{
		public Vector3 Point; //Field offset: 0x0
		public Vector3 Normal; //Field offset: 0xC
		public float Penetration; //Field offset: 0x18

	}

	private HitboxBuffer _buffer; //Field offset: 0x10
	private HitboxColliderContainerDraw _containerDraw; //Field offset: 0x18

	internal SnapshotHistoryDraw(HitboxBuffer buffer) { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__3))]
	public IEnumerator<HitboxColliderContainerDraw> GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}

