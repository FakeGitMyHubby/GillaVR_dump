namespace System.Runtime.Remoting.Lifetime;

internal class Lease : MarshalByRefObject, IDictionary<TKey, TValue>
{
	private class TypeInfo
	{
		public Hashtable Attributes; //Field offset: 0x10
		public Hashtable Elements; //Field offset: 0x18

		public TypeInfo() { }

	}

	private DateTime _leaseExpireTime; //Field offset: 0x18
	private LeaseState _currentState; //Field offset: 0x20
	private TimeSpan _initialLeaseTime; //Field offset: 0x28
	private TimeSpan _renewOnCallTime; //Field offset: 0x30
	private TimeSpan _sponsorshipTimeout; //Field offset: 0x38
	private ArrayList _sponsors; //Field offset: 0x40
	private Queue _renewingSponsors; //Field offset: 0x48
	private RenewalDelegate _renewalDelegate; //Field offset: 0x50

	public TimeSpan CurrentLeaseTime
	{
		 get { } //Length: 104
	}

	public LeaseState CurrentState
	{
		 get { } //Length: 8
	}

	public TimeSpan RenewOnCallTime
	{
		 get { } //Length: 8
	}

	public Lease() { }

	public void Activate() { }

	private void CheckNextSponsor() { }

	public TimeSpan get_CurrentLeaseTime() { }

	public LeaseState get_CurrentState() { }

	public TimeSpan get_RenewOnCallTime() { }

	private void ProcessSponsorResponse(object state, bool timedOut) { }

	public TimeSpan Renew(TimeSpan renewalTime) { }

	public void Unregister(ISponsor obj) { }

	internal void UpdateState() { }

}

