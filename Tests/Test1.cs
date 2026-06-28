using Classes;

namespace Tests
{
    [TestClass]
    public sealed class MaterialCompositionTests
    {
        [TestMethod]
        public void NormalizeFractions_SimpleTest()
        {
            MaterialComposition testComposition = new MaterialComposition(new Dictionary<TFGMaterial, (float, float)> 
            { 
                { TFGMaterial.Copper, (0.7f, 0.8f) }, 
                { TFGMaterial.Tin, (0.2f, 0.3f) } 
            });

            Assert.AreEqual(0.8f, testComposition.SelectedFractions[TFGMaterial.Copper]);
            Assert.AreEqual(0.2f, testComposition.SelectedFractions[TFGMaterial.Tin]);

            testComposition.SetFraction(TFGMaterial.Copper, 0.75f, true);

            Assert.AreEqual(0.75f, testComposition.SelectedFractions[TFGMaterial.Copper]);
            Assert.AreEqual(0.25f, testComposition.SelectedFractions[TFGMaterial.Tin]);

        }
    }
}
