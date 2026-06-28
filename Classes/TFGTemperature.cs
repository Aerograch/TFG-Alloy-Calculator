using System;
using System.Collections.Generic;
using System.Text;

namespace Classes
{
    public struct TFGTemperature
    {
        public TFGTemperatureEnum temperature;
        public int grade;
        public TFGTemperature(TFGTemperatureEnum temperature, int grade)
        {
            this.temperature = temperature;
            this.grade = grade;
        }
    }
    public enum TFGTemperatureEnum
    {
        Warming,
        Hot,
        VeryHot,
        FaintRed,
        DarkRed,
        BrightRed,
        Orange,
        Yellow,
        YellowWhite,
        White,
        BrilliantWhite
    }
}
