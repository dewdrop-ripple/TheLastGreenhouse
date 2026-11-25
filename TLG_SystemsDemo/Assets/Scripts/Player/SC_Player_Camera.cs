using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private float mMaxMoveSpeed;
    [SerializeField] private float mMaxRotationSpeed;

    [Header("Debug")]
    [SerializeField] private Vector3 mTargetPosition;
    [SerializeField] private Quaternion mTargetRotation;


    /* Initial Position Data */
    private void Start()
    {
        mTargetPosition = transform.localPosition;
        mTargetRotation = transform.localRotation;
    }


    /* Slowly Move Camera */
    private void Update()
    {
        if (mTargetPosition != transform.localPosition) { transform.localPosition = Vector3.MoveTowards(transform.localPosition, mTargetPosition, mMaxMoveSpeed * Time.deltaTime); }
        if (mTargetRotation != transform.rotation) { transform.localRotation = Quaternion.RotateTowards(transform.localRotation, mTargetRotation, mMaxRotationSpeed * Time.deltaTime); }
    }


    // UTLITY FUNCTIONS

    public void SetTargetPosition(Vector3 targetPosition) { mTargetPosition = targetPosition; }
    public void SetTargetRotation(Quaternion targetRotation) { mTargetRotation = targetRotation; }

    public void SetPositionInstant(Vector3 targetPosition)
    {
        transform.localPosition = targetPosition;
        mTargetPosition = targetPosition;
    }

    public void SetRotationInstant(Quaternion targetRotation)
    {
        transform.localRotation = targetRotation;
        mTargetRotation = targetRotation;
    }

    public void SetWorldRotationInstant(Quaternion targetRotation)
    {
        transform.rotation = targetRotation;
        mTargetRotation = targetRotation;
    }
}
