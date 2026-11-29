using UnityEngine;

public class DirtTile : Tile
{
    public override void Interact(Player player)
    {
        if (!IsEmpty()) return;
        player.SetMenuSetting(Player.PlayerMenuSetting.PLANTING);
    }

    public override bool IsInteractable()
    {
        return IsEmpty();
    }
}
