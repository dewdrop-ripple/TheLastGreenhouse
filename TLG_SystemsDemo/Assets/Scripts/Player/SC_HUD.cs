using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Player mPlayer;

    [SerializeField] private Slider mStaminaBar;

    [SerializeField] private GameObject mMapCompass;
    [SerializeField] private GameObject mMapNorth;

    [SerializeField] private Image mItemCurrent;
    [SerializeField] private Image mItemNext;
    [SerializeField] private Image mItemPrevious;

    [SerializeField] private GameObject mCrosshairLeft;
    [SerializeField] private GameObject mCrosshairRight;


    void Update()
    {
        mStaminaBar.value = mPlayer.GetStamina() / mPlayer.GetMaxStamina();

        mMapCompass.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -mPlayer.GetGroundPlaneRotation()));
        mMapNorth.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, mPlayer.GetGroundPlaneRotation()));

        mItemCurrent.sprite = mPlayer.GetSelectedItem().GetIcon();
        mItemNext.sprite = mPlayer.GetNextItem().GetIcon();
        mItemPrevious.sprite = mPlayer.GetPreviousItem().GetIcon();

        if (mPlayer.IsTargetting())
        {
            mCrosshairLeft.transform.localPosition = new Vector3(-10, 0, 0);
            mCrosshairRight.transform.localPosition = new Vector3(10, 0, 0);
        }
        else
        {
            mCrosshairLeft.transform.localPosition = new Vector3(-15, 0, 0);
            mCrosshairRight.transform.localPosition = new Vector3(15, 0, 0);
        }
    }
}
