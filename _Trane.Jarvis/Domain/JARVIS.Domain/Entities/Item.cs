namespace JARVIS.Domain.Entities;

public class Item
{
	public int ItemId { get; set; }
	public string Name { get; set; } = null!;
	public string AssetId { get; set; } = null!;
	public int InventoryId { get; set; }
	public int TypeItemId { get; set; }
	public int StatusItemId { get; set; }
}
