using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Player mPlayer;

    [SerializeField] private Slider mStaminaBar;
    [SerializeField] private GameObject mMapCompass;
    [SerializeField] private GameObject mMapNorth;


    void Update()
    {
        mStaminaBar.value = mPlayer.GetStamina() / mPlayer.GetMaxStamina();

        mMapCompass.transform.rotation = Quaternion.Euler(new Vector3(0, 0, -mPlayer.GetGroundPlaneRotation()));
        mMapNorth.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, mPlayer.GetGroundPlaneRotation()));
    }
}
