using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace FurnaceSmokeStack.Data
{

    public class ContentModel
    {
        public string Format { get; set; }
        public List<ChangeItem> Changes { get; set; }
    }

    public class ChangeItem
    {
        public string Action { get; set; }
        public string Target { get; set; }
        public string FromFile { get; set; }
        public string LogName { get; set; }
        public Dictionary<string, BuildingData> Entries { get; set; }
    }

    public class BuildingData
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string Texture { get; set; }
        public Vector2Data Size { get; set; }
        public RectangleData SourceRect { get; set; }
        public int BuildCost { get; set; }
        public int BuildDays { get; set; }
        public List<MaterialItem> BuildMaterials { get; set; }
        public Vector2Data BuildMenuDrawOffset { get; set; }
        public string CollisionMap { get; set; }
        public bool DrawShadow { get; set; }
        public List<DrawLayerItem> DrawLayers { get; set; }
        public List<ActionTileItem> ActionTiles { get; set; }
        public List<ChestItem> Chests { get; set; }
        public List<ItemConversionItem> ItemConversions { get; set; }
        public List<AdditionalConsumedItem> AdditionalConsumedItems { get; set; }
    }

    public class Vector2Data
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class RectangleData
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class MaterialItem
    {
        public int ItemID { get; set; }
        public int Amount { get; set; }
    }

    public class DrawLayerItem
    {
        public string ID { get; set; }
        public RectangleData SourceRect { get; set; }
        public string DrawPosition { get; set; }
        public int FrameCount { get; set; }
        public int FrameDuration { get; set; }
        public int FramesPerRow { get; set; }
        public string OnlyDrawIfChestHasContents { get; set; }
    }

    public class ActionTileItem
    {
        public Vector2Data Tile { get; set; }
        public string Action { get; set; }
    }

    public class ChestItem
    {
        public string ID { get; set; }
        public string Type { get; set; }
        public string InvalidItemMessage { get; set; }
        public string Sound { get; set; }
        public string ChestFullMessage { get; set; }
        public string DisplayTile { get; set; }
        public double? DisplayHeight { get; set; }
        public string InvalidCountMessage { get; set; }
    }

    public class ItemConversionItem
    {
        public List<string> RequiredTags { get; set; }
        public string SourceChest { get; set; }
        public string DestinationChest { get; set; }
        public List<ProducedItem> ProducedItems { get; set; }
        public int RequiredCount { get; set; }
        public int MaxDailyConversions { get; set; }
        public Dictionary<string, string> When { get; set; }
    }

    public class ProducedItem
    {
        public string ItemID { get; set; }
        public int? MinCount { get; set; }
        public int? MaxCount { get; set; }
        public int? MinStack { get; set; }
        public int? MaxStack { get; set; }
        public int? Quality { get; set; }
    }

    public class AdditionalConsumedItem
    {
        public string ItemId { get; set; }
        public int RequiredCount { get; set; }
        public string InvalidCountMessage { get; set; }
    }
}
