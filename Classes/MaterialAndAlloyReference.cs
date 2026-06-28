using System;
using System.Collections.Generic;
using System.Text;

namespace Classes
{
    public enum TFGMaterial
    {
        Copper,
        Tin,
        Gold,
        Silver,
        Zinc,
        Nickel,
        Lead,
        Bismuth,
        CastIron,
        WroughtIron,
        PigIron,
        Steel,
        SteelWeak,
        BlackSteel,
        RedSteel,
        RedSteelWeak,
        BlueSteel,
        BlueSteelWeak,
        Bronze,
        BlackBronze,
        BismuthBronze,
        RoseGold,
        Brass,
        SterlingSilver
    }
    public static class MaterialDatabase
    {
        public static Dictionary<TFGMaterial, Material> materialsAndAlloys = new Dictionary<TFGMaterial, Material>()
        {
            {
                TFGMaterial.Copper,
                new Material("Copper",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 4),
                    TFGMaterial.Copper)
            },
            {
                TFGMaterial.Tin,
                new Material("Tin",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 0),
                    TFGMaterial.Tin)
            },
            {
                TFGMaterial.Gold,
                new Material("Gold",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 3),
                    TFGMaterial.Gold)
            },
            {
                TFGMaterial.Silver,
                new Material("Silver",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterial.Silver)
            },
            {
                TFGMaterial.Zinc,
                new Material("Zinc",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 3),
                    TFGMaterial.Zinc)
            },
            {
                TFGMaterial.Nickel,
                new Material("Nickel",
                    new TFGTemperature(TFGTemperatureEnum.White, 2),
                    TFGMaterial.Nickel)
            },
            {
                TFGMaterial.Lead,
                new Material("Lead",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 2),
                    TFGMaterial.Lead)
            },
            {
                TFGMaterial.Bismuth,
                new Material("Bismuth",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 1),
                    TFGMaterial.Bismuth)
            },
            {
                TFGMaterial.CastIron,
                new Material("Cast Iron",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.CastIron)
            },
            {
                TFGMaterial.WroughtIron,
                new Material("Wrought Iron",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.WroughtIron)
            },
            {
                TFGMaterial.PigIron,
                new Material("Pig Iron",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.PigIron)
            },
            {
                TFGMaterial.Steel,
                new Material("Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.Steel)
            },
            {
                TFGMaterial.SteelWeak,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Steel, (0.5f, 0.7f) },
                        { TFGMaterial.Nickel, (0.15f, 0.25f) },
                        { TFGMaterial.BlackBronze, (0.15f, 0.25f)}
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Steel, 0.5f },
                        { TFGMaterial.Nickel, 0.25f },
                        { TFGMaterial.BlackBronze, 0.25f }
                    }),
                    "Weak Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.SteelWeak)
            },
            {
                TFGMaterial.BlackSteel,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.SteelWeak, (0.5f, 0.5f) },
                        { TFGMaterial.PigIron, (0.5f, 0.5f) }
                    }, isSmithing: true),
                    "Black Steel",
                    new TFGTemperature(TFGTemperatureEnum.White, 4),
                    TFGMaterial.BlackSteel)
            },
            {
                TFGMaterial.RedSteel,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.RedSteelWeak, (0.5f, 0.5f) },
                        { TFGMaterial.BlackSteel, (0.5f, 0.5f) }
                    }, isSmithing: true),
                    "Red Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.RedSteel)
            },
            {
                TFGMaterial.RedSteelWeak,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.BlackSteel, (0.5f, 0.55f) },
                        { TFGMaterial.Steel, (0.2f, 0.25f) },
                        { TFGMaterial.Brass, (0.1f, 0.15f) },
                        { TFGMaterial.RoseGold, (0.1f, 0.15f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.BlackSteel, 0.5f },
                        { TFGMaterial.Steel, 0.2f },
                        { TFGMaterial.Brass, 0.15f },
                        { TFGMaterial.RoseGold, 0.15f }
                    }),
                    "Weak Red Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.RedSteelWeak)
            },
            {
                TFGMaterial.BlueSteel,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.BlueSteelWeak, (0.5f, 0.5f) },
                        { TFGMaterial.BlackSteel, (0.5f, 0.5f) }
                    }, isSmithing: true),
                    "Blue Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.BlueSteel)
            },
            {
                TFGMaterial.BlueSteelWeak,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.BlackSteel, (0.5f, 0.55f) },
                        { TFGMaterial.Steel, (0.2f, 0.25f) },
                        { TFGMaterial.SterlingSilver, (0.1f, 0.15f) },
                        { TFGMaterial.BismuthBronze, (0.1f, 0.15f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.BlackSteel, 0.5f },
                        { TFGMaterial.Steel, 0.2f },
                        { TFGMaterial.SterlingSilver, 0.15f },
                        { TFGMaterial.BismuthBronze, 0.15f }
                    }),
                    "Weak Blue Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterial.RedSteelWeak)
            },
            {
                TFGMaterial.Bronze,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Copper, (0.7f, 0.8f) },
                        { TFGMaterial.Tin, (0.2f, 0.3f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Copper, 0.75f },
                        { TFGMaterial.Tin, 0.25f }
                    }),
                    "Bronze",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterial.Bronze)
            },
            {
                TFGMaterial.BlackBronze, 
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Copper, (0.5f, 0.7f) },
                        { TFGMaterial.Silver, (0.1f, 0.25f) },
                        { TFGMaterial.Gold, (0.1f, 0.25f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Copper, 0.5f },
                        { TFGMaterial.Silver, 0.25f },
                        { TFGMaterial.Gold, 0.25f }
                    }),
                    "Black Bronze",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 4),
                    TFGMaterial.BlackBronze)
            },
            {
                TFGMaterial.BismuthBronze,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Copper, (0.5f, 0.65f) },
                        { TFGMaterial.Zinc, (0.20f, 0.30f) },
                        { TFGMaterial.Bismuth, (0.1f, 0.2f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Copper, 0.5f },
                        { TFGMaterial.Zinc, 0.30f },
                        { TFGMaterial.Bismuth, 0.2f }
                    }),
                    "Bismuth Bronze",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 1),
                    TFGMaterial.BismuthBronze)
            },
            {
                TFGMaterial.RoseGold,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Gold, (0.7f, 0.85f) },
                        { TFGMaterial.Copper, (0.15f, 0.3f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Gold, 0.7f },
                        { TFGMaterial.Copper, 0.3f }
                    }),
                    "Rose Gold",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterial.RoseGold)
            },
            {
                TFGMaterial.Brass,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Copper, (0.7f, 0.8f) },
                        { TFGMaterial.Zinc, (0.2f, 0.3f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Copper, 0.75f },
                        { TFGMaterial.Zinc, 0.25f }
                    }),
                    "Brass",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterial.Brass)
            },
            {
                TFGMaterial.SterlingSilver,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterial, (float, float)>()
                    {
                        { TFGMaterial.Silver, (0.6f, 0.8f) },
                        { TFGMaterial.Copper, (0.2f, 0.4f) }
                    },
                    new Dictionary<TFGMaterial, float>()
                    {
                        { TFGMaterial.Silver, 0.8f },
                        { TFGMaterial.Copper, 0.2f }
                    }),
                    "Sterling Silver",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterial.SterlingSilver)
            }
        };
    }
}
