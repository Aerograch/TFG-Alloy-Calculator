using Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.Metrics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Windows.Controls;
using System.Windows.Media.Media3D;
using System.Xml.Linq;

namespace TFG_Alloys
{
    public class Tree
    {
        private TreeNode root;
        private List<TreeNode> nodes;
        private List<List<TreeNode>> layeredNodes;
        private bool treeGenerated;

        public Tree(TreeNode root)
        {
            this.root = root;
            treeGenerated = false;
            GenerateTree();
        }

        /// <summary>
        /// Generates tree from root node.
        /// </summary>
        public void GenerateTree()
        {
            if (treeGenerated)
                return;

            nodes = new List<TreeNode>();

            layeredNodes = new List<List<TreeNode>>();

            Queue<TreeNode> queue = new Queue<TreeNode>();
            Queue<TreeNode> secondaryQueue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int counter = 1;
            int widthCounter = 0;
            int depthCounter = 0;

            int maxWidth = 0;
            int maxDepth = 0;


            //Layered search (aka BFS)
            while (queue.Count > 0)
            {
                widthCounter = 0;
                layeredNodes.Add(new List<TreeNode>());
                while (queue.Count > 0)
                    secondaryQueue.Enqueue(queue.Dequeue());
                while (secondaryQueue.Count > 0)
                {
                    TreeNode currentNode = secondaryQueue.Dequeue();
                    nodes.Add(currentNode);
                    layeredNodes[depthCounter].Add(currentNode);
                    if (currentNode.Material.GetType() == typeof(Alloy))
                    {
                        foreach (TFGMaterialEnum m in (currentNode.Material as Alloy).Composition.Materials)
                        {
                            TreeNode node = new TreeNode(TFGMaterialDatabase.materialsAndAlloys[m].Clone() as TFGMaterial, counter);
                            counter++;
                            widthCounter++;
                            queue.Enqueue(node);
                            currentNode.Children.Add(node);
                        }
                    }
                }
                depthCounter++;
                maxWidth = Math.Max(maxWidth, widthCounter);
            }
            maxDepth = depthCounter;

            treeGenerated = true;
        }

        /// <summary>
        /// Counts subtree dimensions. Returns tuple => (width, length)
        /// </summary>
        public void CalculateSubtreeDimensions(out int width, out int depth, TreeNode subtreeRoot = null)
        {
            if (subtreeRoot == null)
                subtreeRoot = root;

            Stack<TreeNode> stack = new Stack<TreeNode>();
            stack.Push(subtreeRoot);

            int widthCounter = 1;

            width = 0;

            // DFS
            while (stack.Count > 0)
            {
                TreeNode node = stack.Pop();

                if (node.Children.Count > 0)
                    widthCounter += node.Children.Count - 1;

                for (int i = node.Children.Count-1; i >= 0; i--)
                {
                    stack.Push(node.Children[i]);
                }
            }

            width = widthCounter;
            depth = layeredNodes.Count;
            
        }

        public TreeNode Root 
        { 
            get => root; 
            set 
            {
                if (root == value) return;
                root = value;
                treeGenerated = false;
            } 
        }
        public List<TreeNode> Nodes
        {
            get
            {
                //if (!treeGenerated)
                    //GenerateTree();
                return nodes;
            }
        }
        public List<List<TreeNode>> LayeredNodes
        {
            get
            {
                //if (!treeGenerated)
                    //GenerateTree();
                return layeredNodes;
            }
        }
    }
}
