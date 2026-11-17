namespace Liv.Lck.Core.FFI;

internal static class LckCoreNative
{
	[UnmanagedFunctionPointer(2)]
	internal delegate get_user_cosmetics_for_session_on_cosmetic_available_delegate
	{

		public get_user_cosmetics_for_session_on_cosmetic_available_delegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(nint serialized_cosmetic_data_ptr, nuint serialized_data_length, SerializationType serialization_type, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(nint serialized_cosmetic_data_ptr, nuint serialized_data_length, SerializationType serialization_type) { }

	}

	private const string __DllName = null; //Field offset: 0x0

	internal static ReturnCode check_login_attempt_completed(nint complete) { }

	internal static ReturnCode dispose() { }

	internal static int get_last_streaming_error(nint out_buf, nuint buf_len) { }

	internal static ReturnCode get_remaining_backoff_time_seconds(nint remaining) { }

	internal static ReturnCode has_user_configured_streaming(nint configured) { }

	internal static ReturnCode initialize(nint tracking_id, GameInfo game_info, LckInfo lck_info) { }

	internal static ReturnCode initialize_android(nint context) { }

	internal static ReturnCode is_user_subscribed(nint subscribed) { }

	internal static void log(LogType level, nint message, nint member_name, nint file_path, int line_number) { }

	internal static void set_max_log_level(LevelFilter level) { }

	internal static ReturnCode start_login_attempt(start_login_attempt_callback_delegate callback) { }

}

