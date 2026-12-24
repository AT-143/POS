namespace RestaurantPOS.Printing.Rendering;

/// <summary>Magic lines in thermal markup; interpreted by ESC/POS renderer, not printed literally.</summary>
public static class ThermalEscPosMarkers
{
  public const string PaperCut = "__CUT__";
}