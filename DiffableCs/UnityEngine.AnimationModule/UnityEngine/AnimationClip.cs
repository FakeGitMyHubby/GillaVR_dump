namespace UnityEngine;

public sealed class AnimationClip : Motion
{

	public AnimationEvent[] events
	{
		 get { } //Length: 76
	}

	public float length
	{
		 get { } //Length: 120
	}

	public AnimationClip() { }

	public AnimationEvent[] get_events() { }

	public float get_length() { }

	private static float get_length_Injected(nint _unity_self) { }

	private void GetEventsInternal(out nint values, out int size) { }

	private static void GetEventsInternal_Injected(nint _unity_self, out nint values, out int size) { }

	private static void Internal_CreateAnimationClip(AnimationClip self) { }

}

