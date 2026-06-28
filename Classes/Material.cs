namespace Classes
{
    public class Material : ICloneable
    {
        protected string name = "";
        protected TFGTemperature meltingPoint;
        protected TFGMaterial materialID;

        internal Material(string name, TFGTemperature meltingPoint, TFGMaterial materialID)
        {
            this.name = name;
            this.meltingPoint = meltingPoint;
            this.materialID = materialID;
        }

        public string Name { get { return name; } }
        public TFGTemperature MeltingPoint { get { return meltingPoint; } }

        public virtual object Clone()
        {
            return new Material(name, meltingPoint, materialID);
        }
    }
}
