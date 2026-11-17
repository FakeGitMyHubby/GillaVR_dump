namespace UnityEngine.InputForUI;

internal struct EventSanitizer
{
	private class Time : IEquatable<TKey>
	{

		public RationalTime timeAsRational
		{
			 get { } //Length: 8
		}

		public Time() { }

		public RationalTime get_timeAsRational() { }

	}

	private IEventSanitizer[] _sanitizers; //Field offset: 0x0

	public void AfterProviderUpdate() { }

	public void BeforeProviderUpdate() { }

	public void Inspect(in Event ev) { }

	public void Reset() { }

}

