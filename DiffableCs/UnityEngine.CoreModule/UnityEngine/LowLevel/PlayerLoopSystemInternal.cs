namespace UnityEngine.LowLevel;

[MovedFrom("UnityEngine.Experimental.LowLevel")]
[NativeHeader("Runtime/Misc/PlayerLoop.h")]
[RequiredByNativeCode]
internal struct PlayerLoopSystemInternal
{
	public Type type; //Field offset: 0x0
	public UpdateFunction updateDelegate; //Field offset: 0x8
	public nint updateFunction; //Field offset: 0x10
	public nint loopConditionFunction; //Field offset: 0x18
	public int numSubSystems; //Field offset: 0x20

}

