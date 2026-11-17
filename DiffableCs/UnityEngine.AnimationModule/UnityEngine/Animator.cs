namespace UnityEngine;

[NativeHeader("Modules/Animation/Animator.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animator.bindings.h")]
[UsedByNativeCode]
public class Animator : Behaviour
{

	public AnimatorCullingMode cullingMode
	{
		 set { } //Length: 128
	}

	public bool fireEvents
	{
		 get { } //Length: 120
		 set { } //Length: 128
	}

	public bool hasBoundPlayables
	{
		[NativeMethod("HasBoundPlayables")]
		 get { } //Length: 120
	}

	public bool isInitialized
	{
		[NativeMethod("IsInitialized")]
		 get { } //Length: 120
	}

	public int layerCount
	{
		 get { } //Length: 120
	}

	public int parameterCount
	{
		 get { } //Length: 120
	}

	public AnimatorControllerParameter[] parameters
	{
		[FreeFunction(Name = "AnimatorBindings::GetParameters", HasExplicitThis = True)]
		 get { } //Length: 120
	}

	public RuntimeAnimatorController runtimeAnimatorController
	{
		 get { } //Length: 148
	}

	public float speed
	{
		 get { } //Length: 120
		 set { } //Length: 136
	}

	public Animator() { }

	public bool get_fireEvents() { }

	private static bool get_fireEvents_Injected(nint _unity_self) { }

	[NativeMethod("HasBoundPlayables")]
	public bool get_hasBoundPlayables() { }

	private static bool get_hasBoundPlayables_Injected(nint _unity_self) { }

	[NativeMethod("IsInitialized")]
	public bool get_isInitialized() { }

	private static bool get_isInitialized_Injected(nint _unity_self) { }

	public int get_layerCount() { }

	private static int get_layerCount_Injected(nint _unity_self) { }

	public int get_parameterCount() { }

	private static int get_parameterCount_Injected(nint _unity_self) { }

	[FreeFunction(Name = "AnimatorBindings::GetParameters", HasExplicitThis = True)]
	public AnimatorControllerParameter[] get_parameters() { }

	private static AnimatorControllerParameter[] get_parameters_Injected(nint _unity_self) { }

	public RuntimeAnimatorController get_runtimeAnimatorController() { }

	private static nint get_runtimeAnimatorController_Injected(nint _unity_self) { }

	public float get_speed() { }

	private static float get_speed_Injected(nint _unity_self) { }

	private void GetAnimatorStateInfo(int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info) { }

	private static void GetAnimatorStateInfo_Injected(nint _unity_self, int layerIndex, StateInfoIndex stateInfoIndex, out AnimatorStateInfo info) { }

	public bool GetBool(int id) { }

	[FreeFunction(Name = "AnimatorBindings::GetBoolID", HasExplicitThis = True)]
	private bool GetBoolID(int id) { }

	private static bool GetBoolID_Injected(nint _unity_self, int id) { }

	public AnimatorStateInfo GetCurrentAnimatorStateInfo(int layerIndex) { }

	public float GetFloat(int id) { }

	[FreeFunction(Name = "AnimatorBindings::GetFloatID", HasExplicitThis = True)]
	private float GetFloatID(int id) { }

	private static float GetFloatID_Injected(nint _unity_self, int id) { }

	public int GetInteger(int id) { }

	[FreeFunction(Name = "AnimatorBindings::GetIntegerID", HasExplicitThis = True)]
	private int GetIntegerID(int id) { }

	private static int GetIntegerID_Injected(nint _unity_self, int id) { }

	public int GetLayerIndex(string layerName) { }

	private static int GetLayerIndex_Injected(nint _unity_self, ref ManagedSpanWrapper layerName) { }

	public float GetLayerWeight(int layerIndex) { }

	private static float GetLayerWeight_Injected(nint _unity_self, int layerIndex) { }

	public bool IsInTransition(int layerIndex) { }

	private static bool IsInTransition_Injected(nint _unity_self, int layerIndex) { }

	public bool IsParameterControlledByCurve(int id) { }

	[FreeFunction(Name = "AnimatorBindings::IsParameterControlledByCurveID", HasExplicitThis = True)]
	private bool IsParameterControlledByCurveID(int id) { }

	private static bool IsParameterControlledByCurveID_Injected(nint _unity_self, int id) { }

	[FreeFunction(Name = "AnimatorBindings::Play", HasExplicitThis = True)]
	public void Play(int stateNameHash, int layer, float normalizedTime) { }

	private static void Play_Injected(nint _unity_self, int stateNameHash, int layer, float normalizedTime) { }

	public void Rebind() { }

	private void Rebind(bool writeDefaultValues) { }

	private static void Rebind_Injected(nint _unity_self, bool writeDefaultValues) { }

	public void ResetTrigger(string name) { }

	[FreeFunction(Name = "AnimatorBindings::ResetTriggerString", HasExplicitThis = True)]
	private void ResetTriggerString(string name) { }

	private static void ResetTriggerString_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	public void set_cullingMode(AnimatorCullingMode value) { }

	private static void set_cullingMode_Injected(nint _unity_self, AnimatorCullingMode value) { }

	public void set_fireEvents(bool value) { }

	private static void set_fireEvents_Injected(nint _unity_self, bool value) { }

	public void set_speed(float value) { }

	private static void set_speed_Injected(nint _unity_self, float value) { }

	public void SetBool(int id, bool value) { }

	[FreeFunction(Name = "AnimatorBindings::SetBoolID", HasExplicitThis = True)]
	private void SetBoolID(int id, bool value) { }

	private static void SetBoolID_Injected(nint _unity_self, int id, bool value) { }

	public void SetFloat(int id, float value, float dampTime, float deltaTime) { }

	public void SetFloat(int id, float value) { }

	[FreeFunction(Name = "AnimatorBindings::SetFloatID", HasExplicitThis = True)]
	private void SetFloatID(int id, float value) { }

	private static void SetFloatID_Injected(nint _unity_self, int id, float value) { }

	[FreeFunction(Name = "AnimatorBindings::SetFloatIDDamp", HasExplicitThis = True)]
	private void SetFloatIDDamp(int id, float value, float dampTime, float deltaTime) { }

	private static void SetFloatIDDamp_Injected(nint _unity_self, int id, float value, float dampTime, float deltaTime) { }

	public void SetInteger(int id, int value) { }

	[FreeFunction(Name = "AnimatorBindings::SetIntegerID", HasExplicitThis = True)]
	private void SetIntegerID(int id, int value) { }

	private static void SetIntegerID_Injected(nint _unity_self, int id, int value) { }

	public void SetLayerWeight(int layerIndex, float weight) { }

	private static void SetLayerWeight_Injected(nint _unity_self, int layerIndex, float weight) { }

	public void SetTrigger(int id) { }

	public void SetTrigger(string name) { }

	[FreeFunction(Name = "AnimatorBindings::SetTriggerID", HasExplicitThis = True)]
	private void SetTriggerID(int id) { }

	private static void SetTriggerID_Injected(nint _unity_self, int id) { }

	[FreeFunction(Name = "AnimatorBindings::SetTriggerString", HasExplicitThis = True)]
	private void SetTriggerString(string name) { }

	private static void SetTriggerString_Injected(nint _unity_self, ref ManagedSpanWrapper name) { }

	[NativeMethod(Name = "ScriptingStringToCRC32", IsThreadSafe = True)]
	public static int StringToHash(string name) { }

	private static int StringToHash_Injected(ref ManagedSpanWrapper name) { }

	[NativeMethod("UpdateWithDelta")]
	public void Update(float deltaTime) { }

	private static void Update_Injected(nint _unity_self, float deltaTime) { }

}

