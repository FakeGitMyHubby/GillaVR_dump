namespace System.Threading;

internal sealed class InternalThread : CriticalFinalizerObject
{
	private int lock_thread_id; //Field offset: 0x10
	private nint handle; //Field offset: 0x18
	private nint native_handle; //Field offset: 0x20
	private nint name_chars; //Field offset: 0x28
	private int name_free; //Field offset: 0x30
	private int name_length; //Field offset: 0x34
	private ThreadState state; //Field offset: 0x38
	private object abort_exc; //Field offset: 0x40
	private int abort_state_handle; //Field offset: 0x48
	internal long thread_id; //Field offset: 0x50
	private nint debugger_thread; //Field offset: 0x58
	private nuint static_data; //Field offset: 0x60
	private nint runtime_thread_info; //Field offset: 0x68
	private object current_appcontext; //Field offset: 0x70
	private object root_domain_thread; //Field offset: 0x78
	internal byte[] _serialized_principal; //Field offset: 0x80
	internal int _serialized_principal_version; //Field offset: 0x88
	private nint appdomain_refs; //Field offset: 0x90
	private int interruption_requested; //Field offset: 0x98
	private nint longlived; //Field offset: 0xA0
	internal bool threadpool_thread; //Field offset: 0xA8
	private bool thread_interrupt_requested; //Field offset: 0xA9
	internal int stack_size; //Field offset: 0xAC
	internal byte apartment_state; //Field offset: 0xB0
	internal int critical_region_level; //Field offset: 0xB4
	internal int managed_id; //Field offset: 0xB8
	private int small_id; //Field offset: 0xBC
	private nint manage_callback; //Field offset: 0xC0
	private nint flags; //Field offset: 0xC8
	private nint thread_pinning_ref; //Field offset: 0xD0
	private nint abort_protected_block_count; //Field offset: 0xD8
	private int priority; //Field offset: 0xE0
	private nint owned_mutex; //Field offset: 0xE8
	private nint suspended_event; //Field offset: 0xF0
	private int self_suspended; //Field offset: 0xF8
	private nint thread_state; //Field offset: 0x100
	private nint netcore0; //Field offset: 0x108
	private nint netcore1; //Field offset: 0x110
	private nint netcore2; //Field offset: 0x118
	private nint last; //Field offset: 0x120

	public InternalThread() { }

	[ReliabilityContract(3, 2)]
	protected override void Finalize() { }

	private void Thread_free_internal() { }

}

