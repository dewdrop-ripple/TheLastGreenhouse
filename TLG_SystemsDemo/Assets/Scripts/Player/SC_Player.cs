using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;

public class Player : MonoBehaviour
{
    // Prefab Data
    [Header("Prefab Objects")]
    [SerializeField] private PlayerCamera mPlayerCamera;
    [SerializeField] private GameObject mPlayerBody;
    private CharacterController mCharacterController;

    // Movement settings
    public enum PlayerMovementSetting { WALK, RUN, CROUCH }

    [Header("Movement Settings")]
    [SerializeField] private PlayerMovementSetting mMovementSetting = PlayerMovementSetting.WALK;

    [SerializeField] private float mWalkSpeed = 4.0f;
    [SerializeField] private float mRunSpeed = 7.0f;
    [SerializeField] private float mCrouchSpeed = 2.0f;

    private float mCrouchDelay = 0;

    private Vector3 mKinematicMotion = Vector3.zero;

    [SerializeField] private float mGravityForce = 10;
    [SerializeField] private float mTerminalVelocity = 100;
    private float mYVelocity = 0;

    private float mJumpDelay = 0;

    [SerializeField] private float mJumpForce = 10;

    [Range(0f, 1f)][SerializeField] private float mLookSensitivity = .05f;
    [Range(0f, 90f)][SerializeField] private float mPitchLimit = 88f;

    [SerializeField] private float mGamepadExtraSens = 15;

    private float mPitch = 90;

    private Vector3 mLastPos;

    // Input Actions
    private InputAction mMoveAction;
    private InputAction mLookAction;
    private InputAction mInteractAction;
    private InputAction mCrouchAction;
    private InputAction mSprintAction;
    private InputAction mJumpAction;
    private InputAction mCycleWeaponAction;
    private InputAction mPauseAction;

    // Stamina data
    [Header("Stamina")]
    [SerializeField] private float mSprintStaminaDrain;
    [SerializeField] private float mStaminaRegen;
    [SerializeField] private float mMaxStamina;
    [SerializeField] private float mStamina;

    // UI
    public enum PlayerMenuSetting { NONE, PAUSED, PLANTING }

    private PlayerMenuSetting mMenuSetting = PlayerMenuSetting.NONE;


    [Header("HUD")]
    [SerializeField] private Canvas mHUD;

    // Pausing
    [SerializeField] private Canvas mPauseMenu;
    [SerializeField] private GameObject mPauseMenuFirstButton;
    private float mPauseDelay = 0;

    // Planting
    [SerializeField] private Canvas mPlantMenu;
    [SerializeField] private GameObject mPlantMenuFirstButton;

    // Crouching
    private Vector3 mBaseBodySize;
    private Vector3 mCrouchedBodySize;
    private Vector3 mBaseBodyPosition;
    private Vector3 mCrouchedBodyPosition;

    private Vector3 mBaseCameraPosition;
    private Vector3 mCrouchedCameraPosition;

    // Items
    [SerializeField] private List<Item> mEquipedItems;
    [SerializeField] private int mSelectedItemIndex;

    // Interaction
    [SerializeField] private GameObject mTargetObject;
    [SerializeField] private float mInteractDistance;


    // STARTING DATA

    private void Start()
    {
        Time.timeScale = 1.0f;

        // Find relevant data in object
        mCharacterController = GetComponent<CharacterController>();

        // Crouching Data
        mBaseBodySize = mPlayerBody.transform.localScale;
        mCrouchedBodySize = new Vector3(mBaseBodySize.x, mBaseBodySize.y / 2, mBaseBodySize.z);

        mBaseBodyPosition = mPlayerBody.transform.localPosition;
        mCrouchedBodyPosition = new Vector3(mBaseBodyPosition.x, mBaseBodyPosition.y - ((mBaseBodySize.y - mCrouchedBodySize.y) / 2), mBaseBodyPosition.z);

        mBaseCameraPosition = mPlayerCamera.transform.localPosition;
        mCrouchedCameraPosition = new Vector3(mBaseCameraPosition.x, mBaseCameraPosition.y - 1, mBaseCameraPosition.z);

        // Input Actions
        mMoveAction = InputSystem.actions.FindAction("Move", throwIfNotFound: true);
        mLookAction = InputSystem.actions.FindAction("Look", throwIfNotFound: true);
        mInteractAction = InputSystem.actions.FindAction("Interact", throwIfNotFound: true);
        mCrouchAction = InputSystem.actions.FindAction("Crouch", throwIfNotFound: true);
        mSprintAction = InputSystem.actions.FindAction("Sprint", throwIfNotFound: true);
        mJumpAction = InputSystem.actions.FindAction("Jump", throwIfNotFound: true);
        mCycleWeaponAction = InputSystem.actions.FindAction("CycleWeapon", throwIfNotFound: true);
        mPauseAction = InputSystem.actions.FindAction("Pause", throwIfNotFound: true);

        // For checks
        mLastPos = transform.position;
    }


    // MOVEMENT AND CHARACTER DATA

    // For Pausing
    private void Update()
    {
        if (mPauseAction.WasPressedThisFrame() && mPauseDelay <= 0)
        {
            if (mMenuSetting == PlayerMenuSetting.PAUSED) { SetMenuSetting(PlayerMenuSetting.NONE); }
            else { SetMenuSetting(PlayerMenuSetting.PAUSED); }
        }

        // UI
        switch (mMenuSetting)
        {
            case PlayerMenuSetting.PAUSED:
                SetCursorLocked(false);
                if (mHUD.enabled) mHUD.enabled = false;
                if (mPlantMenu.enabled) mPlantMenu.enabled = false;
                if (!mPauseMenu.enabled) mPauseMenu.enabled = true;
                break;

            case PlayerMenuSetting.PLANTING:
                SetCursorLocked(false);
                if (mHUD.enabled) mHUD.enabled = false;
                if (!mPlantMenu.enabled) mPlantMenu.enabled = true;
                if (mPauseMenu.enabled) mPauseMenu.enabled = false;
                break;

            case PlayerMenuSetting.NONE:
            default:
                SetCursorLocked(true);
                if (!mHUD.enabled) mHUD.enabled = true;
                if (mPlantMenu.enabled) mPlantMenu.enabled = false;
                if (mPauseMenu.enabled) mPauseMenu.enabled = false;
                break;
        }

        if (mPauseDelay > 0) { mPauseDelay -= Time.unscaledDeltaTime; }
    }

    // Update stamina
    private void UpdateCharacterData()
    {
        // If sprinting, drain stamina. If not, don't
        if (mMovementSetting == PlayerMovementSetting.RUN) { mStamina -= mSprintStaminaDrain * Time.deltaTime; }
        else if (mStamina < mMaxStamina) { mStamina += mStaminaRegen * Time.deltaTime; }

        if (mCrouchDelay > 0) { mCrouchDelay -= Time.deltaTime; }

        if (mJumpDelay > 0) { mJumpDelay -= Time.deltaTime; }

        if (mCharacterController.isGrounded) { mYVelocity = 0; }
    }

    // Apply player input and move character
    private void FixedUpdate()
    {
        if (mPauseAction.WasPressedThisFrame() && mPauseDelay <= 0)
        {
            if (mMenuSetting == PlayerMenuSetting.PAUSED) { SetMenuSetting(PlayerMenuSetting.NONE); }
            else { SetMenuSetting(PlayerMenuSetting.PAUSED); }
        }

        // Update stamina
        UpdateCharacterData();

        // Move
        SetLookRotation();
        ApplyPlayerInput();
        ApplyGravity();
        CheckLookTarget();

        mLastPos = transform.position;

        mCharacterController.Move(mKinematicMotion * Time.deltaTime); // Velocity is in m/s, so account for framerate
    }

    // Look around
    private void SetLookRotation()
    {
        Vector2 lookInput = mLookAction.ReadValue<Vector2>();

        if (Gamepad.current != null) { lookInput *= mGamepadExtraSens; }

        mPitch += lookInput.y * mLookSensitivity * -1;
        mPitch = Mathf.Clamp(mPitch, -mPitchLimit, mPitchLimit);

        mPlayerCamera.SetRotationInstant(Quaternion.Euler(mPitch, 0, 0));
        transform.Rotate(0, lookInput.x * mLookSensitivity, 0);
    }

    // Player movement other than looking
    private void ApplyPlayerInput()
    {
        Vector2 movement = mMoveAction.ReadValue<Vector2>();

        // Process input based on current movement setting and update movement setting accordingly
        mKinematicMotion = new Vector3(movement.x, 0, movement.y);

        bool sprintKey = mSprintAction.IsPressed();
        bool crouchKey = mCrouchAction.WasPressedThisFrame() && mCrouchDelay <= 0;

        if (crouchKey)
        {
            if (mMovementSetting == PlayerMovementSetting.CROUCH) { mMovementSetting = PlayerMovementSetting.WALK; }
            else { mMovementSetting = PlayerMovementSetting.CROUCH; }

            mCrouchDelay = 0.2f;
        }

        if (mMovementSetting == PlayerMovementSetting.RUN)
        {
            if (mKinematicMotion == Vector3.zero || !sprintKey || mStamina <= 0)
            {
                mMovementSetting = PlayerMovementSetting.WALK;
            }
        }
        else if (sprintKey && mStamina > 2 && mKinematicMotion != Vector3.zero)
        {
            mMovementSetting = PlayerMovementSetting.RUN;
        }

        // Move based on new movement setting
        switch (mMovementSetting)
        {
            case PlayerMovementSetting.CROUCH:
                mKinematicMotion *= mCrouchSpeed;

                mPlayerBody.transform.localScale = mCrouchedBodySize;
                mPlayerBody.transform.localPosition = mCrouchedBodyPosition;
                mPlayerCamera.SetTargetPosition(mCrouchedCameraPosition);
                break;

            case PlayerMovementSetting.RUN:
                mKinematicMotion *= mRunSpeed;

                mPlayerBody.transform.localScale = mBaseBodySize;
                mPlayerBody.transform.localPosition = mBaseBodyPosition;
                mPlayerCamera.SetTargetPosition(mBaseCameraPosition);
                break;

            case PlayerMovementSetting.WALK:
            default:
                mKinematicMotion *= mWalkSpeed;

                mPlayerBody.transform.localScale = mBaseBodySize;
                mPlayerBody.transform.localPosition = mBaseBodyPosition;
                mPlayerCamera.SetTargetPosition(mBaseCameraPosition);
                break;
        }

        // Movement
        mKinematicMotion = transform.TransformDirection(mKinematicMotion);

        // Jumping
        if (mJumpAction.WasPressedThisFrame() && mCharacterController.isGrounded && mJumpDelay <= 0)
        {
            mYVelocity = mJumpForce;
            mJumpDelay = 0.2f;
        }

        // Items
        if (mCycleWeaponAction.WasPerformedThisFrame())
        {
            float cycle = mCycleWeaponAction.ReadValue<float>();
            if (cycle < 0) { PreviousItem(); }
            else if (cycle > 0) { NextItem(); }
        }

        if (mInteractAction.WasPressedThisFrame() && mMenuSetting == PlayerMenuSetting.NONE && mTargetObject != null)
        {
            mTargetObject.GetComponent<Interactable>().Interact(this);
        }
    }

    // Gravity and Sliding
    private void ApplyGravity()
    {
        // Move down based on gravity
        mYVelocity -= mGravityForce * Time.deltaTime;
        Mathf.Clamp(mYVelocity, -mTerminalVelocity, mTerminalVelocity);

        // If ground is nearby
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hitInfo, 7))
        {
            float groundAngle = Vector3.Angle(hitInfo.normal, Vector3.up);
            
            // Slide
            if (groundAngle > mCharacterController.slopeLimit)
            {
                float highestPointIncrease = 6.5f * Mathf.Pow(10, -8) * Mathf.Pow(groundAngle, 4);
                float actualGroundDistance = hitInfo.distance - highestPointIncrease;

                if (actualGroundDistance < 1)
                {
                    Vector3 slide = Vector3.Cross(hitInfo.normal, Vector3.Cross(hitInfo.normal, Vector3.up)) * 0.75f * mGravityForce;
                    mKinematicMotion += slide;

                    float sqrMag = mKinematicMotion.sqrMagnitude;
                    if (sqrMag > mTerminalVelocity * mTerminalVelocity) { mKinematicMotion *= mTerminalVelocity / (Mathf.Sqrt(sqrMag)); }

                    mKinematicMotion = Vector3.ProjectOnPlane(mKinematicMotion, hitInfo.normal);
                }
            }
        }

        mKinematicMotion.y += mYVelocity;
    }

    private void CheckLookTarget()
    {
        if (Physics.Raycast(mPlayerCamera.transform.position + mPlayerCamera.transform.forward, mPlayerCamera.transform.forward, out RaycastHit hitInfo, mInteractDistance))
        {
            if (hitInfo.collider.tag == "Interactable") 
            { 
                mTargetObject = hitInfo.collider.gameObject;
                return;
            }
        }

        mTargetObject = null;
    }

    // Lock/Unlock cursor for UI vs game
    public void SetCursorLocked(bool isLocked)
    {
        if (isLocked)
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }
        else
        {
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }
    }

    // Pause/Planting
    public void SetMenuSetting(PlayerMenuSetting setting)
    {
        mPauseDelay = 0.2f;

        mMenuSetting = setting;

        switch (mMenuSetting)
        {
            case PlayerMenuSetting.PAUSED:
                InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
                Time.timeScale = 0.0f;
                FindAnyObjectByType<EventSystem>().SetSelectedGameObject(mPauseMenuFirstButton);
                break;

            case PlayerMenuSetting.PLANTING:
                InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInDynamicUpdate;
                Time.timeScale = 0.0f;
                FindAnyObjectByType<EventSystem>().SetSelectedGameObject(mPlantMenuFirstButton);
                break;

            case PlayerMenuSetting.NONE:
            default:
                InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsInFixedUpdate;
                Time.timeScale = 1.0f;
                FindAnyObjectByType<EventSystem>().SetSelectedGameObject(null);
                break;
        }
    }

    public void CloseMenu() { SetMenuSetting(PlayerMenuSetting.NONE); }


    // UTILITY FUNCTIONS

    public float GetStamina() { return mStamina; }
    public float GetMaxStamina() { return mMaxStamina; }

    public PlayerMovementSetting GetMovementState() { return mMovementSetting; }

    public bool IsMoving() { return mKinematicMotion != Vector3.zero; }

    // This is the angle of the player on a map viewed from above
    public float GetGroundPlaneRotation() { return transform.eulerAngles.y; }

    public Item GetSelectedItem()
    {
        if (mEquipedItems.Count == 0) { return null; }
        return mEquipedItems[mSelectedItemIndex];
    }

    public Item GetNextItem()
    {
        if (mEquipedItems.Count == 0) { return null; }
        if (mEquipedItems.Count == 1) { return mEquipedItems[mSelectedItemIndex]; }
        return mEquipedItems[(mSelectedItemIndex + 1) % mEquipedItems.Count];
    }

    public Item GetPreviousItem()
    {
        if (mEquipedItems.Count == 0) { return null; }
        if (mEquipedItems.Count == 1) { return mEquipedItems[mSelectedItemIndex]; }

        int prevIndex = mSelectedItemIndex - 1;
        if (prevIndex == -1) { prevIndex = mEquipedItems.Count - 1; }

        return mEquipedItems[prevIndex];
    }

    public void NextItem() 
    {
        if (mEquipedItems.Count <= 1) { return; }
        mSelectedItemIndex = (mSelectedItemIndex + 1) % mEquipedItems.Count; 
    }

    public void PreviousItem() 
    {
        if (mEquipedItems.Count <= 1) { return; }

        mSelectedItemIndex--;
        if (mSelectedItemIndex == -1) { mSelectedItemIndex = mEquipedItems.Count - 1; }
    }

    public bool IsTargetting() { return mTargetObject != null; }
    public GameObject GetTargetObject() { return mTargetObject; }
}
