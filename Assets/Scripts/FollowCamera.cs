using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    private Transform _target;

    [Header("Offsets")] 
    [Tooltip("Camera position relative to target")]
    public Vector3 offset = new (0f, 5f, -10f);

    [Tooltip("Look offset based on target origin")]
    public Vector3 lookOffset = new (0f, 2f, 0f);

    [Header("Smoothing")] 
    [Range(0f, 20f)] public float positionSmooth = 5f;
    [Range(0f, 20f)] public float rotationSmooth = 5f;

    public void SetTarget(Transform target)
    {
        _target = target;
    }

    void LateUpdate()
    {
        if (!_target) return;

        Vector3 desiredPosition = _target.position + _target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, Time.deltaTime * positionSmooth);
        Vector3 lookTarget = _target.position + lookOffset;
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, Time.deltaTime * rotationSmooth);
    }
}