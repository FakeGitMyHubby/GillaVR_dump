namespace Unity.U2D.Physics;

[IsReadOnly]
[MovedFrom(True, "UnityEngine.LowLevelPhysics2D", "UnityEngine.Physics2DModule", null)]
public struct PhysicsCallbacks
{
	[IsReadOnly]
	public struct BodyUpdateCallbackTargets : T
	{
		public struct SetBitIterator : IEquatable<T>, T, IEquatable<T>, T, IEquatable<T>
		{
			private int m_BitIndex; //Field offset: 0x0
			private ulong bitMask; //Field offset: 0x8

			private int System.Collections.Generic.IEnumerator<System.Int32>.Current
			{
				[IsReadOnly]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[IsReadOnly]
				 get { } //Length: 40
			}

			public SetBitIterator(PhysicsMask bitMask) { }

			public IEnumerator<int> GetEnumerator() { }

			[IsReadOnly]
			private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current() { }

			private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

			[IsReadOnly]
			private object System.Collections.IEnumerator.get_Current() { }

			private bool System.Collections.IEnumerator.MoveNext() { }

			private void System.Collections.IEnumerator.Reset() { }

			[IsReadOnly]
			private void System.IDisposable.Dispose() { }

		}

		private readonly PhysicsBuffer m_BodyUpdateCallbackTargets; //Field offset: 0x0

		public ReadOnlySpan<BodyUpdateTarget> bodyUpdateCallbackTargets
		{
			 get { } //Length: 72
		}

		public void Dispose() { }

		public ReadOnlySpan<BodyUpdateTarget> get_bodyUpdateCallbackTargets() { }

	}

	[IsReadOnly]
	public struct ContactCallbackTargets : T
	{
		[IsReadOnly]
		public struct ContactBeginTarget
		{
			private readonly ContactBeginEvent m_BeginEvent; //Field offset: 0x0

			public ContactBeginEvent beginEvent
			{
				 get { } //Length: 20
			}

			public IContactCallback shapeTargetA
			{
				 get { } //Length: 180
			}

			public IContactCallback shapeTargetB
			{
				 get { } //Length: 180
			}

			public ContactBeginEvent get_beginEvent() { }

			public IContactCallback get_shapeTargetA() { }

			public IContactCallback get_shapeTargetB() { }

		}

		[IsReadOnly]
		public struct TriggerEndTarget
		{
			private readonly TriggerEndEvent m_EndEvent; //Field offset: 0x0

			public TriggerEndEvent endEvent
			{
				 get { } //Length: 12
			}

			public ITriggerCallback triggerShapeTarget
			{
				 get { } //Length: 180
			}

			public ITriggerCallback visitorShapeTarget
			{
				 get { } //Length: 180
			}

			public TriggerEndEvent get_endEvent() { }

			public ITriggerCallback get_triggerShapeTarget() { }

			public ITriggerCallback get_visitorShapeTarget() { }

		}

		private readonly PhysicsBuffer m_BeginCallbackTargets; //Field offset: 0x0
		private readonly PhysicsBuffer m_EndCallbackTargets; //Field offset: 0x10

		public ReadOnlySpan<ContactBeginTarget> BeginCallbackTargets
		{
			 get { } //Length: 72
		}

		public ReadOnlySpan<ContactEndTarget> EndCallbackTargets
		{
			 get { } //Length: 72
		}

		public void Dispose() { }

		public ReadOnlySpan<ContactBeginTarget> get_BeginCallbackTargets() { }

		public ReadOnlySpan<ContactEndTarget> get_EndCallbackTargets() { }

	}

	public interface IBodyUpdateCallback
	{

		public void OnBodyUpdate2D(BodyUpdateEvent bodyUpdateEvent) { }

	}

	public interface IContactCallback
	{

		public void OnContactBegin2D(ContactBeginEvent beginEvent) { }

		public void OnContactEnd2D(ContactEndEvent endEvent) { }

	}

	public interface IContactFilterCallback
	{

		public bool OnContactFilter2D(ContactFilterEvent contactFilterEvent) { }

	}

	public interface IJointThresholdCallback
	{

		public void OnJointThreshold2D(JointThresholdEvent thresholdEvent) { }

	}

	public interface IPreSolveCallback
	{

		public bool OnPreSolve2D(PreSolveEvent preSolveEvent) { }

	}

	public interface ITransformChangedCallback
	{

		public void OnTransformChanged(TransformChangeEvent transformChangeEvent) { }

	}

	public interface ITransformWriteCallback
	{

		public void OnTransformTweenWrite(TransformTweenWriteEvent transformTweenWriteEvent) { }

		public void OnTransformWrite(TransformWriteEvent transformWriteEvent) { }

	}

	public interface ITriggerCallback
	{

		public void OnTriggerBegin2D(TriggerBeginEvent beginEvent) { }

		public void OnTriggerEnd2D(TriggerEndEvent endEvent) { }

	}

	[IsReadOnly]
	public struct JointThresholdTarget
	{
		private readonly JointThresholdEvent m_JointThresholdEvent; //Field offset: 0x0

		public IJointThresholdCallback jointTarget
		{
			 get { } //Length: 180
		}

		public JointThresholdEvent jointThresholdEvent
		{
			 get { } //Length: 12
		}

		public IJointThresholdCallback get_jointTarget() { }

		public JointThresholdEvent get_jointThresholdEvent() { }

	}

	[IsReadOnly]
	public struct TriggerCallbackTargets : IEquatable<T>
	{
		[IsReadOnly]
		public struct BodyUpdateTarget
		{
			private readonly BodyUpdateEvent m_BodyUpdateEvent; //Field offset: 0x0

			public IBodyUpdateCallback bodyTarget
			{
				 get { } //Length: 180
			}

			public BodyUpdateEvent bodyUpdateEvent
			{
				 get { } //Length: 20
			}

			public IBodyUpdateCallback get_bodyTarget() { }

			public BodyUpdateEvent get_bodyUpdateEvent() { }

		}

		[IsReadOnly]
		public struct TriggerBeginTarget
		{
			private readonly TriggerBeginEvent m_BeginEvent; //Field offset: 0x0

			public TriggerBeginEvent beginEvent
			{
				 get { } //Length: 12
			}

			public ITriggerCallback triggerShapeTarget
			{
				 get { } //Length: 180
			}

			public ITriggerCallback visitorShapeTarget
			{
				 get { } //Length: 180
			}

			public TriggerBeginEvent get_beginEvent() { }

			public ITriggerCallback get_triggerShapeTarget() { }

			public ITriggerCallback get_visitorShapeTarget() { }

		}

		private readonly PhysicsBuffer m_BeginCallbackTargets; //Field offset: 0x0
		private readonly PhysicsBuffer m_EndCallbackTargets; //Field offset: 0x10

		public ReadOnlySpan<TriggerBeginTarget> BeginCallbackTargets
		{
			 get { } //Length: 72
		}

		public ReadOnlySpan<TriggerEndTarget> EndCallbackTargets
		{
			 get { } //Length: 72
		}

		public void Dispose() { }

		public ReadOnlySpan<TriggerBeginTarget> get_BeginCallbackTargets() { }

		public ReadOnlySpan<TriggerEndTarget> get_EndCallbackTargets() { }

	}


}

