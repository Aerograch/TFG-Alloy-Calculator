namespace Classes
{
    public class TFGMaterial : ICloneable
    {
        protected string name = "";
        protected TFGTemperature meltingPoint;
        protected TFGMaterialEnum materialID;

        internal TFGMaterial(string name, TFGTemperature meltingPoint, TFGMaterialEnum materialID)
        {
            this.name = name;
            this.meltingPoint = meltingPoint;
            this.materialID = materialID;
        }

        public string Name { get { return name; } }
        public TFGTemperature MeltingPoint { get { return meltingPoint; } }
        public TFGMaterialEnum MaterialID { get => materialID; }

        public virtual object Clone()
        {
            return new TFGMaterial(name, meltingPoint, materialID);
        }
    }
}
