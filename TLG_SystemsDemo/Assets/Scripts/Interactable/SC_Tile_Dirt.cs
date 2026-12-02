
public class DirtTile : Tile
{
    public override void Interact(Player player)
    {
        if (!IsEmpty()) return;
        if (player.GetEquipedItem().GetToolType() != Item.ToolType.HOE) return;

        player.SetMenuSetting(Player.PlayerMenuSetting.PLANTING);
    }

    public override bool IsInteractable()
    {
        return IsEmpty();
    }
}
