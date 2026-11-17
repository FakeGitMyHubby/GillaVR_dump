namespace UnityEngine.InputSystem.Users;

public struct InputUserAccountHandle : TRet
{
	private string m_ApiName; //Field offset: 0x0
	private ulong m_Handle; //Field offset: 0x8

	public string apiName
	{
		 get { } //Length: 8
	}

	public ulong handle
	{
		 get { } //Length: 8
	}

	public InputUserAccountHandle(string apiName, ulong handle) { }

	public bool Equals(InputUserAccountHandle other) { }

	public override bool Equals(object obj) { }

	public string get_apiName() { }

	public ulong get_handle() { }

	public override int GetHashCode() { }

	public static bool op_Equality(InputUserAccountHandle left, InputUserAccountHandle right) { }

	public static bool op_Inequality(InputUserAccountHandle left, InputUserAccountHandle right) { }

	public override string ToString() { }

}

