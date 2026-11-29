using UnityEngine;

public class PlantMenu : MonoBehaviour
{
    [SerializeField] private Player mPlayer;

    [SerializeField] private GameObject mCarrotPrefab;


    public void PlantCarrot()
    {
        Tile tile = mPlayer.GetTargetObject().GetComponent<Tile>();

        if (tile != null && tile.IsEmpty()) { tile.AttachObject(mCarrotPrefab); }
    }
}
