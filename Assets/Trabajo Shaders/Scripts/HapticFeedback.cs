using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Hands;

public static class HapticFeedback
{
    /// <param name="amplitude">0 a 1</param>
    /// <param name="duration">segundos</param>
    public static void Send(VRHand hand, float amplitude = 0.5f, float duration = 0.1f)
    {
        var node = hand == VRHand.Left ? XRNode.LeftHand : XRNode.RightHand;
        InputDevice device = InputDevices.GetDeviceAtXRNode(node);

        if (!device.isValid)
            return;

        if (device.TryGetHapticCapabilities(out HapticCapabilities caps) && caps.supportsImpulse)
            device.SendHapticImpulse(0, Mathf.Clamp01(amplitude), duration);
    }

    public static void SendBoth(float amplitude = 0.5f, float duration = 0.1f)
    {
        Send(VRHand.Left, amplitude, duration);
        Send(VRHand.Right, amplitude, duration);
    }
}