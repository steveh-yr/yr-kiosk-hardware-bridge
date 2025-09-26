namespace Yr.Receipt.Api.dto;

public class HotFolderOrderJob
{
    public Guid DeviceId { get; set; }
    public HotFolderOrder HotFolderOrder { get; set; } = new HotFolderOrder();
}

public class HotFolderOrder
{
    public string OrderId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public HotFolderItem[] Items { get; set; } = [];
}

public class HotFolderItem
{
    public string ItemId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Gender { get; set; } = string.Empty;
    public ItemColour Colour { get; set; } = new();
    public string Size { get; set; } = string.Empty;
    public string Price { get; set; } = string.Empty;
    public string Upc { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public HotFolderEmbellishmentArea[] EmbellishmentAreas { get; set; } = [];
}

public class HotFolderEmbellishmentArea
{
    public string Position { get; set; } = "";
    public string PrintImageUrl { get; set; } = "";
    public string ProductRefImageUrl { get; set; } = "";
    public HotFolderEmbellishment[] Embellishments { get; set; } = [];
}

public class HotFolderEmbellishment
{
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Text { get; set; } = "";
    public string TextFont { get; set; } = "";
    public ItemColour TextColour { get; set; } = new(); 
}

public class ItemColour
{
    public string Name { get; set; } = "";
    public string Hex { get; set; } = "";
}