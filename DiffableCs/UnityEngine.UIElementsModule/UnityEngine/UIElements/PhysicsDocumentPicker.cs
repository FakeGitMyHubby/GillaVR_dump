namespace UnityEngine.UIElements;

internal static class PhysicsDocumentPicker
{

	private static bool GetCapturingDocument(int pointerId, out IPanelComponent capturingComponent) { }

	private static void Pick(Ray worldRay, float maxDistance, int layerMask, out Collider collider, out IPanelComponent panelComponent, out IEventHandler pickedElement, out float distance) { }

	public static bool TryPickWithCapture(int pointerId, Ray worldRay, float maxDistance, int layerMask, out Collider collider, out IPanelComponent panelComponent, out IEventHandler elementUnderPointer, out float distance, out bool captured) { }

}

