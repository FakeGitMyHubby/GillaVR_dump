namespace UnityEngine;

internal struct IntegrationLimits
{
	public delegate ContactEventDelegate
	{

		public ContactEventDelegate(object object, nint method) { }

		public virtual void Invoke(PhysicsScene scene, ReadOnly<ContactPairHeader> headerArray) { }

	}

	[FixedBuffer(typeof(float), 14)]
	private <m_Joints>e__FixedBuffer m_Joints; //Field offset: 0x0

}

