namespace UnityEngine.InputSystem.LowLevel;

internal struct InputStateBuffers
{
	private class StateChangeMonitorDelegate : <Gen>d__9<bool>
	{
		public Action<InputControl, double, InputEventPtr, long> valueChangeCallback; //Field offset: 0x10
		public Action<InputControl, double, long, int> timerExpiredCallback; //Field offset: 0x18

		public StateChangeMonitorDelegate() { }

		public void NotifyControlStateChanged(InputControl control, double time, InputEventPtr eventPtr, long monitorIndex) { }

		public void NotifyTimerExpired(InputControl control, double time, long monitorIndex, int timerIndex) { }

	}

	internal static void* s_DefaultStateBuffer; //Field offset: 0x0
	internal static void* s_NoiseMaskBuffer; //Field offset: 0x8
	internal static void* s_ResetMaskBuffer; //Field offset: 0x10
	internal static DoubleBuffers s_CurrentBuffers; //Field offset: 0x18
	public uint sizePerBuffer; //Field offset: 0x0
	public uint totalSize; //Field offset: 0x4
	public void* defaultStateBuffer; //Field offset: 0x8
	public void* noiseMaskBuffer; //Field offset: 0x10
	public void* resetMaskBuffer; //Field offset: 0x18
	private void* m_AllBuffers; //Field offset: 0x20
	internal DoubleBuffers m_PlayerStateBuffers; //Field offset: 0x28

	public void AllocateAll(InputDevice[] devices, int deviceCount) { }

	private static uint ComputeSizeOfSingleStateBuffer(InputDevice[] devices, int deviceCount) { }

	public void FreeAll() { }

	public static void* GetBackBufferForDevice(int deviceIndex) { }

	public DoubleBuffers GetDoubleBuffersFor(InputUpdateType updateType) { }

	public static void* GetFrontBufferForDevice(int deviceIndex) { }

	public void MigrateAll(InputDevice[] devices, int deviceCount, InputStateBuffers oldBuffers) { }

	private static void MigrateDoubleBuffer(DoubleBuffers newBuffer, InputDevice[] devices, int deviceCount, DoubleBuffers oldBuffer) { }

	private static void MigrateSingleBuffer(void* newBuffer, InputDevice[] devices, int deviceCount, void* oldBuffer) { }

	private static uint NextDeviceOffset(uint currentOffset, InputDevice device) { }

	private static DoubleBuffers SetUpDeviceToBufferMappings(int deviceCount, ref byte* bufferPtr, uint sizePerBuffer, uint mappingTableSizePerBuffer) { }

	public static void SwitchTo(InputStateBuffers buffers, InputUpdateType update) { }

}

