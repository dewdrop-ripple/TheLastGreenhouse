using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private string mName;
    [SerializeField] private Sprite mIcon;


    // UTILITY FUNCTIONS

    public string GetGame() {  return mName; }
    public Sprite GetIcon() { return mIcon; }
}
