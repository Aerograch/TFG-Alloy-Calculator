using System;
using System.Collections.Generic;
using System.Text;
using Classes;

namespace TFG_Alloys
{
    public class TreeNode
    {
        private List<TreeNode> children;
        private TFGMaterial material;
        private int amount;
        private bool isRoot;
        private readonly int id;
        private int allocatedSubtreeWidth;
        private int layer;
        private int column;
        private int subtreeWidth;

        public List<TreeNode> Children { get => children; }
        public TFGMaterial Material { get => material; }
        public int Amount { get => amount; set => amount = value; }
        public bool IsRoot { get => isRoot; }
        public int Id => id;
        public int AllocatedSubtreeWidth { get => allocatedSubtreeWidth; set => allocatedSubtreeWidth = value; }
        public int Layer { get => layer; set => layer = value; }
        public int Column { get => column; set => column = value; }
        public int SubtreeWidth { get => subtreeWidth; set => subtreeWidth = value; }

        public TreeNode(TFGMaterial material, int id, int amount = 1, bool isRoot = false)
        {
            this.material = material;
            children = new List<TreeNode>();
            this.isRoot = isRoot;
            this.Amount = amount;
            this.id = id;
        }


    }
}
