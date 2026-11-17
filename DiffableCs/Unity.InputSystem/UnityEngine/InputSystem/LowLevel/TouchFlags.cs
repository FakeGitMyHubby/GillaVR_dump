namespace UnityEngine.InputSystem.LowLevel;

[Flags]
internal enum TouchFlags : byte
{
	IndirectTouch = null,
	PrimaryTouch = null,
	TapPress = null,
	TapRelease = null,
	OrphanedPrimaryTouch = null,
	BeganInSameFrame = null,
}

