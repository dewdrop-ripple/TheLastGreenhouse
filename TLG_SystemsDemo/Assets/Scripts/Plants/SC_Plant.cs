using System.Collections.Generic;
using UnityEngine;

public class Plant : Interactable
{
    [Header("Editable Plant Data")]
    [SerializeField] private float mTimeBetweenStages;
    [SerializeField] private float mRandomShift;
    [SerializeField] private List<GameObject> mStages;
    [SerializeField] private bool mRegrows;
    [SerializeField] private int mLastUngrownStage;

    [Header("Prefab Info")]
    [SerializeField] private Transform mAttachPoint;
    [SerializeField] private GameObject mModel;

    private int mStage = -1;
    private float mTimeElapsed = 0;
    private float mGoalTime;


    private void Start()
    {
        SetGoalTime();
        NextStage();
    }

    private new void Update()
    {
        base.Update();

        mTimeElapsed += Time.deltaTime;

        if (mTimeElapsed >= mGoalTime)
        {
            SetGoalTime();
            NextStage();
        }
    }

    private void SetGoalTime() { mGoalTime = mTimeElapsed + mTimeBetweenStages + Random.Range(-mRandomShift, mRandomShift); }

    private void NextStage()
    {
        Destroy(mModel);
        mStage = Mathf.Min(mStage + 1, mStages.Count - 1);
        mModel = Instantiate(mStages[mStage], mAttachPoint);
        mModel.transform.localPosition = Vector3.zero;
    }

    private bool IsGrown() { return mStage == mStages.Count - 1; }

    public override void Interact(Player player) 
    {
        if (player.GetEquipedItem().GetToolType() != Item.ToolType.HAND) return;

        if (mRegrows)
        {
            mStage = mLastUngrownStage - 1;
            NextStage();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public override bool IsInteractable() { return IsGrown(); }
}
