namespace Liv.Lck.Core;

internal static class LckCoreCosmeticsNative
{
	[CompilerGenerated]
	private struct <StartLoginAttemptAsync>d__11 : IEquatable<BatchID>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<Result<string>> <>t__builder; //Field offset: 0x8
		private TaskAwaiter <>u__1; //Field offset: 0x20

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate announce_player_presence_for_session_on_presence_expiry_received_delegate
	{

		public announce_player_presence_for_session_on_presence_expiry_received_delegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ulong time_until_expiration_seconds, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(ulong time_until_expiration_seconds) { }

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate get_local_user_cosmetics_on_cosmetic_available_delegate
	{

		public get_local_user_cosmetics_on_cosmetic_available_delegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint serialized_cosmetic_data_ptr, nuint serialized_data_length, SerializationType serialization_type, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint serialized_cosmetic_data_ptr, nuint serialized_data_length, SerializationType serialization_type) { }

	}

	private const string __DllName = null; //Field offset: 0x0

	internal static CosmeticsReturnCode announce_player_presence_for_session(nint player_id, nint session_id, announce_player_presence_for_session_on_presence_expiry_received_delegate on_presence_expiry_received) { }

	internal static CosmeticsReturnCode get_local_user_cosmetics(get_local_user_cosmetics_on_cosmetic_available_delegate on_cosmetic_available) { }

	internal static CosmeticsReturnCode get_user_cosmetics_for_session(nint player_ids_array_ptr, nuint player_ids_len, nint session_id, get_user_cosmetics_for_session_on_cosmetic_available_delegate on_cosmetic_available) { }

}

