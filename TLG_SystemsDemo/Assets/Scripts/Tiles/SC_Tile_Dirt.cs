using UnityEngine;

public class DirtTile : Tile
{
    public override void Interact(Player player)
    {
        player.SetMenuSetting(Player.PlayerMenuSetting.PLANTING);
    }
}
