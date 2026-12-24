using Engine2D.Core;

namespace Workshop;

public partial class MainForm
{
    private readonly Dictionary<Entity2D, TreeNode> nodes = new();
    private bool bindingTree;
    private bool LocalSpace => cmbSpace.SelectedIndex == 1;
    private sealed record ParentChoice(Entity2D? Item, string Label)
    {
        public override string ToString() => Label;
    }

    private void BindTree(bool opening = false)
    {
        if (doc is null) return;
        RefreshCameraChoices();
        tabsViewport.SelectedTab = tabScene;
        ShowPlayTargets();
        var expanded = nodes.Where(p => p.Value.IsExpanded).Select(p => p.Key).ToHashSet();
        bindingTree = true;
        treeEntities.BeginUpdate();
        try
        {
            treeEntities.Nodes.Clear();
            nodes.Clear();
            var root = treeEntities.Nodes.Add("scene", doc.Scene.Name, 0, 0);
            root.ToolTipText = "Drop here to remove a parent";
            foreach (var item in doc.Scene.Entities)
            {
                int icon = item.Camera != null ? 1 : item.Rigidbody != null ? 2 : item.Sprite != null ? 3 : 4;
                string hint = item.Groups.Count == 0 ? item.Id : $"{item.Id} · {string.Join(", ", item.Groups)}";
                nodes[item] = new TreeNode(item.Name, icon, icon) { Tag = item, Name = item.Id, ToolTipText = hint };
            }
            foreach (var (item, node) in nodes)
                (item.Parent is null ? root : nodes[item.Parent]).Nodes.Add(node);
            root.Expand();
            foreach (var item in expanded)
                if (nodes.TryGetValue(item, out var node)) node.Expand();
            SelectNode(opening ? doc.Scene.Entities.FirstOrDefault() : doc.Selected);
        }
        finally
        {
            treeEntities.EndUpdate();
            bindingTree = false;
        }
        SelectItem();
    }

    private void SelectNode(Entity2D? item)
    {
        var node = item is null ? treeEntities.Nodes[0] : nodes[item];
        treeEntities.SelectedNode = node;
        node.EnsureVisible();
    }

    private bool CanParent(Entity2D? parent)
    {
        if (busy || treeEntities.SelectedNode?.Tag is not Entity2D child) return false;
        for (var ancestor = parent; ancestor != null; ancestor = ancestor.Parent)
            if (ancestor == child || ancestor.Camera?.FollowEntityId == child.Id) return false;
        return true;
    }

    private void ShowParents(Entity2D? selected)
    {
        cmbParent.Items.Clear();
        cmbParent.Enabled = selected != null && !busy;
        if (selected == null) return;
        cmbParent.Items.Add(new ParentChoice(null, "(Scene root)"));
        var duplicateNames = nodes.Keys.GroupBy(e => e.Name).Where(group => group.Count() > 1)
            .Select(group => group.Key).ToHashSet();
        int index = 0;
        foreach (var (item, node) in nodes)
        {
            if (!CanParent(item)) continue;
            string label = duplicateNames.Contains(node.Text) ? $"{node.Text} ({item.Id})" : node.Text;
            int row = cmbParent.Items.Add(new ParentChoice(item, label));
            if (selected.Parent == item) index = row;
        }
        cmbParent.SelectedIndex = index;
    }

    private TreeNode? DropTarget(DragEventArgs e)
    {
        if (e.Data?.GetData(typeof(TreeNode)) is not TreeNode node ||
            node != treeEntities.SelectedNode || node.Tag is not Entity2D item) return null;
        var target = treeEntities.GetNodeAt(treeEntities.PointToClient(new Point(e.X, e.Y)));
        var parent = target?.Tag as Entity2D;
        return target != null && parent != item.Parent && CanParent(parent) ? target : null;
    }

    private void SetParent(Entity2D? parent)
    {
        if (!CanParent(parent)) return;
        Change(session => session.Reparent(parent));
        if (doc?.Selected?.Parent != parent) ShowParents(doc?.Selected);
    }

    private void ShowTransform()
    {
        ShowCenter();
        ShowFollowOffset();
        var item = doc?.Selected;
        numAngle.Enabled = numScale.Enabled = item != null;
        ShowValue(numAngle, item == null ? null :
            float.RadiansToDegrees(LocalSpace ? item.LocalRotationRadians : item.RotationRadians));
        ShowValue(numScale, LocalSpace ? item?.LocalScale : item?.WorldScale);
    }

    private ImageList HierarchyIcons()
    {
        var icons = new ImageList(components!) { ColorDepth = ColorDepth.Depth32Bit };
        // Small UI glyphs only. Scene sprites still use the graphics viewport.
        foreach (var color in new[] { Color.SlateBlue, Color.SteelBlue, Color.DarkOrange, Color.SeaGreen, Color.Gray })
        {
            using var image = new Bitmap(16, 16);
            using var g = Graphics.FromImage(image);
            using var brush = new SolidBrush(color);
            switch (icons.Images.Count)
            {
                case 0: g.FillRectangle(brush, 1, 5, 14, 9); g.FillRectangle(brush, 1, 3, 6, 3); break;
                case 1: g.FillRectangle(brush, 1, 4, 10, 9); g.FillRectangle(brush, 12, 5, 3, 7); break;
                case 2: g.FillEllipse(brush, 2, 2, 12, 12); break;
                case 3: g.FillRectangle(brush, 2, 2, 12, 12); g.FillRectangle(Brushes.White, 4, 4, 5, 5); break;
                default: g.FillRectangle(brush, 2, 7, 12, 2); g.FillRectangle(brush, 7, 2, 2, 12); break;
            }
            icons.Images.Add(image);
            _ = icons.Handle;
        }
        return icons;
    }
}
