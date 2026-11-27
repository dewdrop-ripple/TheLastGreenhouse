using UnityEngine;
using UnityEngine.UI;

public class HUD : MonoBehaviour
{
    [SerializeField] private Player mPlayer;

    [SerializeField] private Slider mStaminaBar;

    void Update()
    {
        mStaminaBar.value = mPlayer.GetStamina() / mPlayer.GetMaxStamina();
    }
}
