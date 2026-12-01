namespace UnityEngine.InputSystem.LowLevel;

public struct TouchState : IIndexable<Key>
{
	internal const int kSizeInBytes = null; //Field offset: 0x0
	public int touchId; //Field offset: 0x0
	public Vector2 position; //Field offset: 0x4
	public Vector2 delta; //Field offset: 0xC
	public float pressure; //Field offset: 0x14
	public Vector2 radius; //Field offset: 0x18
	public byte phaseId; //Field offset: 0x20
	public byte tapCount; //Field offset: 0x21
	public byte displayIndex; //Field offset: 0x22
	public byte flags; //Field offset: 0x23
	internal uint updateStepCount; //Field offset: 0x24
	public double startTime; //Field offset: 0x28
	public Vector2 startPosition; //Field offset: 0x30

	internal bool beganInSameFrame
	{
		 get { } //Length: 12
		 set { } //Length: 28
	}

	public FourCC format
	{
		 get { } //Length: 48
	}

	public static FourCC Format
	{
		 get { } //Length: 48
	}

	public bool isIndirectTouch
	{
		 get { } //Length: 12
		 set { } //Length: 20
	}

	public bool isInProgress
	{
		 get { } //Length: 28
	}

	public bool isNoneEndedOrCanceled
	{
		 get { } //Length: 28
	}

	internal bool isOrphanedPrimaryTouch
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool isPrimaryTouch
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public bool isTap
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isTapPress
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	internal bool isTapRelease
	{
		 get { } //Length: 12
		 set { } //Length: 32
	}

	public TouchPhase phase
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool get_beganInSameFrame() { }

	public FourCC get_format() { }

	public static FourCC get_Format() { }

	public bool get_isIndirectTouch() { }

	public bool get_isInProgress() { }

	public bool get_isNoneEndedOrCanceled() { }

	internal bool get_isOrphanedPrimaryTouch() { }

	public bool get_isPrimaryTouch() { }

	public bool get_isTap() { }

	internal bool get_isTapPress() { }

	internal bool get_isTapRelease() { }

	public TouchPhase get_phase() { }

	internal void set_beganInSameFrame(bool value) { }

	public void set_isIndirectTouch(bool value) { }

	internal void set_isOrphanedPrimaryTouch(bool value) { }

	public void set_isPrimaryTouch(bool value) { }

	public void set_isTap(bool value) { }

	internal void set_isTapPress(bool value) { }

	internal void set_isTapRelease(bool value) { }

	public void set_phase(TouchPhase value) { }

	public override string ToString() { }

}

