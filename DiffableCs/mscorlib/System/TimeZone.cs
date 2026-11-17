namespace System;

[Obsolete("System.TimeZone has been deprecated.  Please investigate the use of System.TimeZoneInfo instead.")]
public abstract class TimeZone
{
	private static TimeZone currentTimeZone; //Field offset: 0x0
	private static object s_InternalSyncObject; //Field offset: 0x8

	public static TimeZone CurrentTimeZone
	{
		 get { } //Length: 416
	}

	private static object InternalSyncObject
	{
		 get { } //Length: 152
	}

	protected TimeZone() { }

	public static TimeZone get_CurrentTimeZone() { }

	private static object get_InternalSyncObject() { }

	public abstract DaylightTime GetDaylightChanges(int year) { }

	public virtual DateTime ToLocalTime(DateTime time) { }

}

