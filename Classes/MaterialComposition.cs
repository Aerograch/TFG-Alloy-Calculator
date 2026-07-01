using System;
using System.Collections.Generic;
using System.Text;

namespace Classes
{
    public class MaterialComposition : ICloneable
    {
        private Dictionary<TFGMaterialEnum, (float, float)> fractionRanges;
        private Dictionary<TFGMaterialEnum, float> selectedFractions;
        private Dictionary<TFGMaterialEnum, bool> pinnedFractions;
        private bool isSmithing;
        public MaterialComposition(Dictionary<TFGMaterialEnum, (float, float)> fractionRanges, Dictionary<TFGMaterialEnum, float> selectedFractions = null, bool isSmithing = false)
        {
            this.fractionRanges = new Dictionary<TFGMaterialEnum, (float, float)>();
            this.selectedFractions = new Dictionary<TFGMaterialEnum, float>();
            pinnedFractions = new Dictionary<TFGMaterialEnum, bool>();

            foreach (TFGMaterialEnum m in fractionRanges.Keys)
            {
                this.fractionRanges[m] = fractionRanges[m];
            }

            foreach (TFGMaterialEnum m in fractionRanges.Keys)
            {
                pinnedFractions[m] = false;
            }

            if (selectedFractions != null)
            {
                foreach (TFGMaterialEnum m in selectedFractions.Keys)
                {
                    this.selectedFractions[m] = selectedFractions[m];
                }
            }
            else
            {
                foreach (TFGMaterialEnum m in fractionRanges.Keys)
                {
                    this.selectedFractions[m] = fractionRanges[m].Item1;
                }
                NormalizeFractions();
            }

            this.isSmithing = isSmithing;
        }

        /// <summary>
        /// Gets amount of a specific material necessary for given amount of final product
        /// </summary>
        public float GetAmount(TFGMaterialEnum material, float total)
        {
            if (isSmithing)
                return total;
            else
                return selectedFractions[material] * total;
        }

        public Dictionary<TFGMaterialEnum, float> GetQuota(float amount = 1)
        {
            Dictionary<TFGMaterialEnum, float> output = new Dictionary<TFGMaterialEnum, float>();
            foreach (TFGMaterialEnum m in selectedFractions.Keys)
            {
                output[m] = GetAmount(m, amount);
            }

            return output;
        }

        /// <summary>
        /// Sets fraction within range and then tries to normalize all of the unpinned fractions so that everything would add up to a 100
        /// </summary>
        /// <returns>False if unsuccessfull</returns>
        public bool SetFraction(TFGMaterialEnum material, float fraction, bool? pinnedFraction = null)
        {
            if (pinnedFraction != null)
            {
                SetFractionState(material, (bool)pinnedFraction);
            }

            if (fraction < fractionRanges[material].Item1 || fraction > fractionRanges[material].Item2)
            {
                return false;
            }

            float previousFraction = selectedFractions[material];

            selectedFractions[material] = fraction;

            bool sucess = NormalizeFractions();

            if (sucess)
            {
                return true;
            }
            else
            {
                selectedFractions[material] = previousFraction;
                return false;
            }
        }

        /// <summary>
        /// Same as SetFraction, but still sets fraction even if normalization fails
        /// </summary>
        /// <returns>False if fraction is not within allowed range</returns>
        public bool ForceSetFraction(TFGMaterialEnum material, float fraction, bool? pinnedFraction = null)
        {
            if (pinnedFraction != null)
            {
                SetFractionState(material, (bool)pinnedFraction);
            }

            if (fraction < fractionRanges[material].Item1 || fraction > fractionRanges[material].Item2)
            {
                return false;
            }

            selectedFractions[material] = fraction;
            NormalizeFractions();
            return true;
        }

        /// <summary>
        /// Pins or unpinns Fractions
        /// </summary>
        public void SetFractionState(TFGMaterialEnum material, bool pinned)
        {
            pinnedFractions[material] = pinned;
        }

        public bool GetFractionState(TFGMaterialEnum material)
        {
            return pinnedFractions[material];
        }

        /// <summary>
        /// Tries to normalize all of the unpinned fractions so that everything would add up to a 100
        /// </summary>
        /// <returns>False if unsuccessfull</returns>
        private bool NormalizeFractions()
        {
            Dictionary<TFGMaterialEnum, float> changeableFractions = new Dictionary<TFGMaterialEnum, float>();
            float unchangeableFractionSum = 0;

            foreach (TFGMaterialEnum m in selectedFractions.Keys)
            {
                if (!pinnedFractions[m])
                {
                    changeableFractions[m] = fractionRanges[m].Item1;
                }
                else
                {
                    unchangeableFractionSum += selectedFractions[m];
                }
            }

            float sum = unchangeableFractionSum + changeableFractions.Values.Sum();
            if (sum > 1)
            {
                return false;
            }

            while (sum < 1)
            {
                bool somethingWasIncreased = false;
                foreach (TFGMaterialEnum m in changeableFractions.Keys)
                {
                    if (changeableFractions[m] < fractionRanges[m].Item2)
                    {
                        somethingWasIncreased = true;
                        changeableFractions[m] = Math.Min(changeableFractions[m] + 0.05f, fractionRanges[m].Item2);
                        break;
                    }
                }
                
                sum = unchangeableFractionSum + changeableFractions.Values.Sum();
                if (!somethingWasIncreased && sum < 1)
                {
                    return false;
                }
            }

            if (sum > 1)
            {
                changeableFractions[changeableFractions.Keys.First()] -= sum - 1;
            }
            
            foreach (TFGMaterialEnum m in changeableFractions.Keys)
            {
                selectedFractions[m] = changeableFractions[m];
            }

            return true;
        }

        public object Clone()
        {
            return new MaterialComposition(new Dictionary<TFGMaterialEnum, (float, float)>(fractionRanges), new Dictionary<TFGMaterialEnum, float>(selectedFractions));
        }

        public TFGMaterialEnum[] Materials { get { return selectedFractions.Keys.ToArray(); } }
        public Dictionary<TFGMaterialEnum, (float, float)> FractionRanges { get { return fractionRanges; } }
        public Dictionary<TFGMaterialEnum, float> SelectedFractions { get { return selectedFractions; } }
        public bool IsSmithing { get { return isSmithing; } }
    }
}
