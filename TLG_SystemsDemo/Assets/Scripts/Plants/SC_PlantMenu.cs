using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlantMenu : MonoBehaviour
{
    [SerializeField] private Player mPlayer;

    public enum SeedMenuNumber { CARROT, CORN, LETTUCE, RADISH, TOMATO, WHEAT, LAST_SEED_NUMBER }
    private List<bool> mSeedButtonsEnabled = new List<bool>();
    [SerializeField] private List<GameObject> mPlants;


    private void Start()
    {
        for (int i = 0; i < (int) SeedMenuNumber.LAST_SEED_NUMBER; i++) { mSeedButtonsEnabled.Add(true); }
    }

    public void Plant(SeedMenuNumber seed)
    {
        Tile tile = mPlayer.GetTargetObject().GetComponent<Tile>();

        if (tile != null && tile.IsEmpty()) { tile.AttachObject(mPlants[(int)seed]); }
    }

    public void PlantCarrot() { Plant(SeedMenuNumber.CARROT); }
    public void PlantCorn() { Plant(SeedMenuNumber.CORN); }
    public void PlantLettuce() { Plant(SeedMenuNumber.LETTUCE); }
    public void PlantRadish() { Plant(SeedMenuNumber.RADISH); }
    public void PlantTomato() { Plant(SeedMenuNumber.TOMATO); }
    public void PlantWheat() { Plant(SeedMenuNumber.WHEAT); }

    public void SetSeedEnabled(SeedMenuNumber seed, bool enabled) { mSeedButtonsEnabled[(int)seed] = enabled; }
}
