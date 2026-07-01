using Classes;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TFG_Alloys
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Tree mainTree = null;
        private TreeNode selectedAlloy = null;
        private uint itemAmount = 0;
        public MainWindow()
        {
            InitializeComponent();
            List<Alloy> alloySelection = new List<Alloy>();

            foreach (TFGMaterial m in TFGMaterialDatabase.materialsAndAlloys.Values)
            {
                if (m.GetType() == typeof(Alloy))
                {
                    alloySelection.Add(m.Clone() as Alloy);
                }
            }

            AlloyBox.ItemsSource = alloySelection;
        }

        private void DrawTree()
        {
            if (mainTree == null)
            {
                if (selectedAlloy == null)
                    return;
                mainTree = new Tree(selectedAlloy);
            }

            mainTree.GenerateTree();
            var layeredNodes = mainTree.LayeredNodes;
            int width, height;

            mainTree.CalculateSubtreeDimensions(out width, out height);

            TreeGrid.RowDefinitions.Clear();
            TreeGrid.ColumnDefinitions.Clear();
            TreeGrid.Children.Clear();

            for (int i = 0; i < width; i++)
            {
                TreeGrid.ColumnDefinitions.Add(new ColumnDefinition());
            }
            for (int i = 0; i < height; i++)
            {
                TreeGrid.RowDefinitions.Add(new RowDefinition());
            }

            Height = Math.Max(140, height * 50 + 40);
            Width = 200 + width * 100;

            int layerCounter = 0;
            mainTree.Root.AllocatedSubtreeWidth = width;
            mainTree.Root.Layer = 0;
            mainTree.Root.Column = width / 2;
            mainTree.Root.SubtreeWidth = width;

            // Stupidly inefficent, but works
            foreach (var layer in layeredNodes)
            {
                layerCounter++;
                foreach (TreeNode node in layer)
                {
                    foreach (TreeNode child in node.Children)
                    {
                        int childWidth, childDepth;
                        mainTree.CalculateSubtreeDimensions(out childWidth, out childDepth, child);
                        child.SubtreeWidth = Math.Max(1, childWidth);
                    }

                    int totalNeededWidth = node.Children.Sum(x => x.SubtreeWidth);
                    if (totalNeededWidth == node.AllocatedSubtreeWidth || node.Children.Count == 0)
                    {
                        foreach (TreeNode child in node.Children)
                        {
                            child.AllocatedSubtreeWidth = child.SubtreeWidth;
                        }
                    }
                    else
                    {
                        int freeWidth = node.AllocatedSubtreeWidth - totalNeededWidth;
                        int wholeAmountPerChild = freeWidth / node.Children.Count;
                        int remainder = freeWidth % node.Children.Count;

                        foreach (TreeNode child in node.Children)
                        {
                            child.AllocatedSubtreeWidth = child.SubtreeWidth;
                            if (remainder > 0)
                            {
                                child.AllocatedSubtreeWidth++;
                                remainder--;
                            }
                            child.AllocatedSubtreeWidth += wholeAmountPerChild;
                        }
                    }

                    int childSpaceCounter = 0;

                    foreach (TreeNode child in node.Children)
                    {
                        child.Layer = layerCounter;
                        child.Column = node.Column - node.AllocatedSubtreeWidth / 2 + childSpaceCounter + child.AllocatedSubtreeWidth / 2;
                        childSpaceCounter += child.AllocatedSubtreeWidth;
                    }
                }
            }

            foreach (var layer in layeredNodes)
            {
                foreach (TreeNode node in layer)
                {
                    Label nodeLabel = new Label();
                    nodeLabel.Content = node.Material.Name;
                    nodeLabel.Width = 120;
                    nodeLabel.Height = 30;
                    nodeLabel.HorizontalAlignment = HorizontalAlignment.Center;
                    nodeLabel.VerticalAlignment = VerticalAlignment.Center;
                    nodeLabel.HorizontalContentAlignment = HorizontalAlignment.Center;
                    nodeLabel.VerticalContentAlignment = VerticalAlignment.Center;
                    Grid.SetRow(nodeLabel, node.Layer);
                    Grid.SetColumn(nodeLabel, node.Column);
                    if (node.Children.Count % 2 == 0 && node.Children.Count > 0)
                    {
                        Grid.SetColumnSpan(nodeLabel, 2);
                    }
                    TreeGrid.Children.Add(nodeLabel);

                    foreach (TreeNode child in node.Children)
                    {
                        Line line = new Line();
                        line.Stroke = Brushes.Black;

                        line.X1 = node.Column * 100 + 50;
                        if (node.Children.Count % 2 == 0 && node.Children.Count > 0)
                            line.X1 += 50;
                        line.Y1 = node.Layer * 50 + 40;
                        line.X2 = child.Column * 100 + 50;
                        if (child.Children.Count % 2 == 0 && child.Children.Count > 0)
                            line.X2 += 50;
                        line.Y2 = child.Layer * 50 + 20;

                        line.StrokeThickness = 1;
                        Grid.SetRowSpan(line, height);
                        Grid.SetColumnSpan(line, width);
                        TreeGrid.Children.Add(line);
                    }

                }
            }
        }


        private void AlloyBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            selectedAlloy = new TreeNode((sender as ComboBox).SelectedItem as Alloy, 0);
            if (mainTree == null)
            {
                mainTree = new Tree(selectedAlloy);
            }
            else
            {
                mainTree.Root = selectedAlloy;
            }
            DrawTree();
        }

        private void NumberValidation(object sender, TextCompositionEventArgs e)
        {
            int res;
            e.Handled = !int.TryParse(e.Text, out res);
        }

        private void PastingValidation(object sender, DataObjectPastingEventArgs e)
        {
            if (e.DataObject.GetDataPresent(typeof(String)))
            {
                String text = (String)e.DataObject.GetData(typeof(String));
                int res;
                if (!int.TryParse(text, out res))
                {
                    e.CancelCommand();
                }
            }
            else
            { 
                e.CancelCommand(); 
            }
        }

        private void Increment(object sender, RoutedEventArgs e)
        {
            ItemAmount++;
        }

        private void Decrement(object sender, RoutedEventArgs e)
        {
            if (itemAmount > 0)
                ItemAmount--;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ItemAmount = uint.Parse((sender as TextBox).Text);
        }

        private uint ItemAmount
        {
            get => itemAmount;
            set
            {
                itemAmount = value;
                ItemAmountTextBox.Text = itemAmount.ToString();
            }
        }
    }
}