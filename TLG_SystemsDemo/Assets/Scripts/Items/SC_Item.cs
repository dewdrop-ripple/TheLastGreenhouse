using UnityEngine;

public class Item : MonoBehaviour
{
    [SerializeField] private string mName;
    [SerializeField] private Sprite mIcon;
    [SerializeField] private bool mIsTool;

    public enum ToolType { HAND, AXE, HAMMER, HOE, PICK, SHOVEL, NONE }
    [SerializeField] private ToolType mToolType;


    // UTILITY FUNCTIONS

    public string GetGame() {  return mName; }
    public Sprite GetIcon() { return mIcon; }
    public bool IsTool() { return mIsTool; }
    public ToolType GetToolType() { return mToolType; }
}
