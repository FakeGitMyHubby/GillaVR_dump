namespace UnityEngine;

public class Time
{

	public static float deltaTime
	{
		 get { } //Length: 40
	}

	public static float fixedDeltaTime
	{
		 get { } //Length: 40
		 set { } //Length: 56
	}

	public static float fixedUnscaledTime
	{
		 get { } //Length: 40
	}

	public static int frameCount
	{
		 get { } //Length: 40
	}

	public static float realtimeSinceStartup
	{
		 get { } //Length: 40
	}

	public static double realtimeSinceStartupAsDouble
	{
		 get { } //Length: 40
	}

	public static int renderedFrameCount
	{
		 get { } //Length: 40
	}

	public static float smoothDeltaTime
	{
		 get { } //Length: 40
	}

	public static float time
	{
		 get { } //Length: 40
	}

	public static double timeAsDouble
	{
		 get { } //Length: 40
	}

	public static RationalTime timeAsRational
	{
		 get { } //Length: 68
	}

	public static float timeSinceLevelLoad
	{
		 get { } //Length: 40
	}

	public static float unscaledDeltaTime
	{
		 get { } //Length: 40
	}

	public static float unscaledTime
	{
		 get { } //Length: 40
	}

	public static float get_deltaTime() { }

	public static float get_fixedDeltaTime() { }

	public static float get_fixedUnscaledTime() { }

	public static int get_frameCount() { }

	public static float get_realtimeSinceStartup() { }

	public static double get_realtimeSinceStartupAsDouble() { }

	public static int get_renderedFrameCount() { }

	public static float get_smoothDeltaTime() { }

	public static float get_time() { }

	public static double get_timeAsDouble() { }

	public static RationalTime get_timeAsRational() { }

	private static void get_timeAsRational_Injected(out RationalTime ret) { }

	public static float get_timeSinceLevelLoad() { }

	public static float get_unscaledDeltaTime() { }

	public static float get_unscaledTime() { }

	public static void set_fixedDeltaTime(float value) { }

}

