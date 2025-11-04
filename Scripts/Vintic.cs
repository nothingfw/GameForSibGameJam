using Godot;
using System;

public partial class Vintic : Node
{
	public static bool Vintic5 = false;
	public static bool Vintic7 = false;
	public static bool Vintic8 = false;
	public static bool Vintic11 = false;
	public static bool Vintic12 = false;
	public static bool Vintic14 = false;


	public static bool IsVinticCollected(string vinticName)
	{
		return vinticName switch
		{
			"Vintic5" => Vintic5,
			"Vintic7" => Vintic7,
			"Vintic8" => Vintic8,
			"Vintic11" => Vintic11,
			"Vintic12" => Vintic12,
			"Vintic14" => Vintic14,
			_ => false
		};
	}
	
	public static void SetVinticCollected(string vinticName, bool collected = true)
	{
		switch (vinticName)
		{
			case "Vintic5": Vintic5 = collected; break;
			case "Vintic7": Vintic7 = collected; break;
			case "Vintic8": Vintic8 = collected; break;
			case "Vintic11": Vintic11 = collected; break;
			case "Vintic12": Vintic12 = collected; break;
			case "Vintic14": Vintic14 = collected; break;
		}
	}
}
