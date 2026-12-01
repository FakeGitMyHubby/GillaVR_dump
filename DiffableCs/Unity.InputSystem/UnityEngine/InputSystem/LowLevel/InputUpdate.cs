namespace UnityEngine.InputSystem.LowLevel;

internal static class InputUpdate
{
	public struct <stateData>e__FixedBuffer
	{
		public byte FixedElementField; //Field offset: 0x0

	}

	public struct UpdateStepCount
	{
		private bool m_WasUpdated; //Field offset: 0x0
		private uint <value>k__BackingField; //Field offset: 0x4

		public uint value
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		public uint get_value() { }

		public void OnBeforeUpdate() { }

		public void OnUpdate() { }

		private void set_value(uint value) { }

	}

	public static uint s_UpdateStepCount; //Field offset: 0x0
	public static InputUpdateType s_LatestUpdateType; //Field offset: 0x4
	public static UpdateStepCount s_PlayerUpdateStepCount; //Field offset: 0x8

	public static InputUpdateType GetUpdateTypeForPlayer(InputUpdateType mask) { }

	public static bool IsPlayerUpdate(InputUpdateType updateType) { }

	internal static void OnBeforeUpdate(InputUpdateType type) { }

	internal static void OnUpdate(InputUpdateType type) { }

	public static void Restore(SerializedState state) { }

	public static SerializedState Save() { }

}

