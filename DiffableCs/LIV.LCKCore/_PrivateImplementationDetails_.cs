//Type is in global namespace

[CompilerGenerated]
internal sealed class <PrivateImplementationDetails>
{
	internal struct __StaticArrayInitTypeSize=806
	{

	}

	[UnmanagedFunctionPointer(2)]
	internal delegate start_login_attempt_callback_delegate
	{

		public start_login_attempt_callback_delegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ReturnCode return_code, nint login_code, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(ReturnCode return_code, nint login_code) { }

	}

	internal static readonly __StaticArrayInitTypeSize=1263 3E14B39E9966C717F7CEA035BCC1F7DE9D45B7A3E4A2A869DAED7132B6681535; //Field offset: 0x0 || Has Field RVA (address hidden for diffability)
	internal static readonly __StaticArrayInitTypeSize=806 E72DCA0D34BE1DA3BE43B504BB0FE507EBE54BAE1BD04697F6AC504C1E35CEA0; //Field offset: 0x4EF || Has Field RVA (address hidden for diffability)

}

