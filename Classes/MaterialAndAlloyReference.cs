using System;
using System.Collections.Generic;
using System.Text;

namespace Classes
{
    public enum TFGMaterialEnum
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
    public static class TFGMaterialDatabase
    {
        public static Dictionary<TFGMaterialEnum, TFGMaterial> materialsAndAlloys = new Dictionary<TFGMaterialEnum, TFGMaterial>()
        {
            {
                TFGMaterialEnum.Copper,
                new TFGMaterial("Copper",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 4),
                    TFGMaterialEnum.Copper)
            },
            {
                TFGMaterialEnum.Tin,
                new TFGMaterial("Tin",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 0),
                    TFGMaterialEnum.Tin)
            },
            {
                TFGMaterialEnum.Gold,
                new TFGMaterial("Gold",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 3),
                    TFGMaterialEnum.Gold)
            },
            {
                TFGMaterialEnum.Silver,
                new TFGMaterial("Silver",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterialEnum.Silver)
            },
            {
                TFGMaterialEnum.Zinc,
                new TFGMaterial("Zinc",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 3),
                    TFGMaterialEnum.Zinc)
            },
            {
                TFGMaterialEnum.Nickel,
                new TFGMaterial("Nickel",
                    new TFGTemperature(TFGTemperatureEnum.White, 2),
                    TFGMaterialEnum.Nickel)
            },
            {
                TFGMaterialEnum.Lead,
                new TFGMaterial("Lead",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 2),
                    TFGMaterialEnum.Lead)
            },
            {
                TFGMaterialEnum.Bismuth,
                new TFGMaterial("Bismuth",
                    new TFGTemperature(TFGTemperatureEnum.VeryHot, 1),
                    TFGMaterialEnum.Bismuth)
            },
            {
                TFGMaterialEnum.CastIron,
                new TFGMaterial("Cast Iron",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.CastIron)
            },
            {
                TFGMaterialEnum.WroughtIron,
                new TFGMaterial("Wrought Iron",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.WroughtIron)
            },
            {
                TFGMaterialEnum.PigIron,
                new TFGMaterial("Pig Iron",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.PigIron)
            },
            {
                TFGMaterialEnum.Steel,
                new TFGMaterial("Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.Steel)
            },
            {
                TFGMaterialEnum.SteelWeak,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Steel, (0.5f, 0.7f) },
                        { TFGMaterialEnum.Nickel, (0.15f, 0.25f) },
                        { TFGMaterialEnum.BlackBronze, (0.15f, 0.25f)}
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Steel, 0.5f },
                        { TFGMaterialEnum.Nickel, 0.25f },
                        { TFGMaterialEnum.BlackBronze, 0.25f }
                    }),
                    "Weak Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.SteelWeak)
            },
            {
                TFGMaterialEnum.BlackSteel,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.SteelWeak, (0.5f, 0.5f) },
                        { TFGMaterialEnum.PigIron, (0.5f, 0.5f) }
                    }, isSmithing: true),
                    "Black Steel",
                    new TFGTemperature(TFGTemperatureEnum.White, 4),
                    TFGMaterialEnum.BlackSteel)
            },
            {
                TFGMaterialEnum.RedSteel,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.RedSteelWeak, (0.5f, 0.5f) },
                        { TFGMaterialEnum.BlackSteel, (0.5f, 0.5f) }
                    }, isSmithing: true),
                    "Red Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.RedSteel)
            },
            {
                TFGMaterialEnum.RedSteelWeak,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.BlackSteel, (0.5f, 0.55f) },
                        { TFGMaterialEnum.Steel, (0.2f, 0.25f) },
                        { TFGMaterialEnum.Brass, (0.1f, 0.15f) },
                        { TFGMaterialEnum.RoseGold, (0.1f, 0.15f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.BlackSteel, 0.5f },
                        { TFGMaterialEnum.Steel, 0.2f },
                        { TFGMaterialEnum.Brass, 0.15f },
                        { TFGMaterialEnum.RoseGold, 0.15f }
                    }),
                    "Weak Red Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.RedSteelWeak)
            },
            {
                TFGMaterialEnum.BlueSteel,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.BlueSteelWeak, (0.5f, 0.5f) },
                        { TFGMaterialEnum.BlackSteel, (0.5f, 0.5f) }
                    }, isSmithing: true),
                    "Blue Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.BlueSteel)
            },
            {
                TFGMaterialEnum.BlueSteelWeak,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.BlackSteel, (0.5f, 0.55f) },
                        { TFGMaterialEnum.Steel, (0.2f, 0.25f) },
                        { TFGMaterialEnum.SterlingSilver, (0.1f, 0.15f) },
                        { TFGMaterialEnum.BismuthBronze, (0.1f, 0.15f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.BlackSteel, 0.5f },
                        { TFGMaterialEnum.Steel, 0.2f },
                        { TFGMaterialEnum.SterlingSilver, 0.15f },
                        { TFGMaterialEnum.BismuthBronze, 0.15f }
                    }),
                    "Weak Blue Steel",
                    new TFGTemperature(TFGTemperatureEnum.BrilliantWhite, 0),
                    TFGMaterialEnum.RedSteelWeak)
            },
            {
                TFGMaterialEnum.Bronze,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Copper, (0.7f, 0.8f) },
                        { TFGMaterialEnum.Tin, (0.2f, 0.3f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Copper, 0.75f },
                        { TFGMaterialEnum.Tin, 0.25f }
                    }),
                    "Bronze",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterialEnum.Bronze)
            },
            {
                TFGMaterialEnum.BlackBronze, 
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Copper, (0.5f, 0.7f) },
                        { TFGMaterialEnum.Silver, (0.1f, 0.25f) },
                        { TFGMaterialEnum.Gold, (0.1f, 0.25f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Copper, 0.5f },
                        { TFGMaterialEnum.Silver, 0.25f },
                        { TFGMaterialEnum.Gold, 0.25f }
                    }),
                    "Black Bronze",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 4),
                    TFGMaterialEnum.BlackBronze)
            },
            {
                TFGMaterialEnum.BismuthBronze,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Copper, (0.5f, 0.65f) },
                        { TFGMaterialEnum.Zinc, (0.20f, 0.30f) },
                        { TFGMaterialEnum.Bismuth, (0.1f, 0.2f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Copper, 0.5f },
                        { TFGMaterialEnum.Zinc, 0.30f },
                        { TFGMaterialEnum.Bismuth, 0.2f }
                    }),
                    "Bismuth Bronze",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 1),
                    TFGMaterialEnum.BismuthBronze)
            },
            {
                TFGMaterialEnum.RoseGold,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Gold, (0.7f, 0.85f) },
                        { TFGMaterialEnum.Copper, (0.15f, 0.3f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Gold, 0.7f },
                        { TFGMaterialEnum.Copper, 0.3f }
                    }),
                    "Rose Gold",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterialEnum.RoseGold)
            },
            {
                TFGMaterialEnum.Brass,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Copper, (0.7f, 0.8f) },
                        { TFGMaterialEnum.Zinc, (0.2f, 0.3f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Copper, 0.75f },
                        { TFGMaterialEnum.Zinc, 0.25f }
                    }),
                    "Brass",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterialEnum.Brass)
            },
            {
                TFGMaterialEnum.SterlingSilver,
                new Alloy(new MaterialComposition(
                    new Dictionary<TFGMaterialEnum, (float, float)>()
                    {
                        { TFGMaterialEnum.Silver, (0.6f, 0.8f) },
                        { TFGMaterialEnum.Copper, (0.2f, 0.4f) }
                    },
                    new Dictionary<TFGMaterialEnum, float>()
                    {
                        { TFGMaterialEnum.Silver, 0.8f },
                        { TFGMaterialEnum.Copper, 0.2f }
                    }),
                    "Sterling Silver",
                    new TFGTemperature(TFGTemperatureEnum.Orange, 0),
                    TFGMaterialEnum.SterlingSilver)
            }
        };
    }
}
