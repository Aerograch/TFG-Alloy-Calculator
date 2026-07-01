using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace Classes
{
    public class Alloy : TFGMaterial, ICloneable
    {
        protected MaterialComposition composition;

        internal Alloy(MaterialComposition composition, string name, TFGTemperature meltingPoint, TFGMaterialEnum materialID) : base(name, meltingPoint, materialID)
        {
            this.composition = composition;
        }

        public MaterialComposition Composition { get { return composition; } }

        public override object Clone()
        {
            return new Alloy(composition.Clone() as MaterialComposition, name, meltingPoint, materialID);
        }
    }
}
