using Classes;
using System.Windows.Media.Media3D;
using TFG_Alloys;

namespace Tests
{
    [TestClass]
    public sealed class MaterialCompositionTests
    {
        [TestMethod]
        public void NormalizeFractions_SimpleTest()
        {
            MaterialComposition testComposition = new MaterialComposition(new Dictionary<TFGMaterialEnum, (float, float)> 
            { 
                { TFGMaterialEnum.Copper, (0.7f, 0.8f) }, 
                { TFGMaterialEnum.Tin, (0.2f, 0.3f) } 
            });

            Assert.AreEqual(0.8f, testComposition.SelectedFractions[TFGMaterialEnum.Copper]);
            Assert.AreEqual(0.2f, testComposition.SelectedFractions[TFGMaterialEnum.Tin]);

            testComposition.SetFraction(TFGMaterialEnum.Copper, 0.75f, true);

            Assert.AreEqual(0.75f, testComposition.SelectedFractions[TFGMaterialEnum.Copper]);
            Assert.AreEqual(0.25f, testComposition.SelectedFractions[TFGMaterialEnum.Tin]);

        }
    }

    [TestClass]
    public sealed class TreeTests
    {
        [TestMethod]
        public void GenerateTree_SimpleTest()
        {
            TreeNode root = new TreeNode(TFGMaterialDatabase.materialsAndAlloys[TFGMaterialEnum.Bronze].Clone() as TFGMaterial, 0);
            Tree tree = new Tree(root);

            tree.GenerateTree();

            string output = "";
            foreach (TreeNode node in tree.Nodes)
            {
                output += node.Material.Name;
            }

            Assert.AreEqual("BronzeCopperTin", output);
        }

        [TestMethod]
        public void GenerateTree_RedSteelTest()
        {
            TreeNode root = new TreeNode(TFGMaterialDatabase.materialsAndAlloys[TFGMaterialEnum.RedSteel].Clone() as TFGMaterial, 0);

            Tree tree = new Tree(root);
            tree.GenerateTree();

            List<List<TreeNode>> nodes = tree.LayeredNodes;

            string expectedOutupt = "Red Steel\nWeak Red Steel|Black Steel\nBlack Steel|Steel|Brass|Rose Gold|Weak Steel|Pig Iron\nWeak Steel|Pig Iron|Copper|Zinc|Gold|Copper|Steel|Nickel|Black Bronze\nSteel|Nickel|Black Bronze|Copper|Silver|Gold\nCopper|Silver|Gold\n";
            string output = "";

            foreach (List<TreeNode> list in nodes)
            {
                int counter = 0;
                foreach(TreeNode node in list)
                {
                    counter++;
                    output += node.Material.Name;
                    if (counter < list.Count)
                        output += "|";
                }
                output += "\n";
            }

            Assert.AreEqual(expectedOutupt, output);
        }
    }
}
