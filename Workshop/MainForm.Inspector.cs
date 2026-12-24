using System.Numerics;
using Engine2D.Core;

namespace Workshop;

public partial class MainForm
{
    private bool loadingInspector;

    private void ShowComponents(Entity2D? item)
    {
        loadingInspector = true;
        try
        {
            txtId.Text = item?.Id ?? "";
            cameraHelp.SetToolTip(txtId, txtId.Text);
            btnRenameId.Enabled = item != null;
            btnCopyId.Enabled = chkEnabled.Enabled = tabsInspector.Enabled = item != null;
            chkEnabled.Checked = item?.Enabled == true;
            var sprite = item?.Sprite;
            chkSprite.Checked = sprite != null;
            txtAsset.Text = sprite?.AssetPath ?? "";
            numLayer.Value = sprite?.Layer ?? 0;
            var tint = sprite?.Tint ?? Vector4.One;
            ShowValue(numRed, tint.X);
            ShowValue(numGreen, tint.Y);
            ShowValue(numBlue, tint.Z);
            ShowValue(numAlpha, tint.W);

            var body = item?.Rigidbody;
            chkBody.Checked = body != null;
            cmbBody.SelectedItem = (body?.BodyType ?? BodyType2D.Static).ToString();
            ShowValue(numVelocityX, body?.LinearVelocity.X ?? 0);
            ShowValue(numVelocityY, body?.LinearVelocity.Y ?? 0);
            ShowValue(numGravity, body?.GravityScale ?? 1);
            ShowValue(numDamping, body?.LinearDamping ?? 0);
            chkFixed.Checked = body?.FixedRotation == true;
            var box = item?.BoxCollider;
            var circle = item?.CircleCollider;
            cmbShape.SelectedIndex = box != null ? 1 : circle != null ? 2 : 0;
            chkTrigger.Checked = box?.IsTrigger ?? circle?.IsTrigger ?? false;
            var offset = box?.Offset ?? circle?.Offset ?? Vector2.Zero;
            ShowValue(numOffsetX, offset.X);
            ShowValue(numOffsetY, offset.Y);
            chkAutoBox.Checked = box?.Size == null;
            var size = box?.Size ?? item?.Size ?? new Vector2(32);
            ShowValue(numBoxX, size.X);
            ShowValue(numBoxY, size.Y);
            ShowValue(numRadius, circle?.Radius ?? MathF.Min(size.X, size.Y) / 2);
            ShowValue(numDensity, box?.Density ?? circle?.Density ?? 1);
            ShowValue(numFriction, box?.Friction ?? circle?.Friction ?? 0.3f);
            ShowValue(numBounce, box?.Restitution ?? circle?.Restitution ?? 0);

            var lens = item?.Camera;
            chkCamera.Checked = lens != null;
            chkActive.Checked = item != null && doc!.Scene.ActiveCameraEntityId == item.Id;
            ShowValue(numCameraZoom, lens?.Zoom ?? 1);
            cmbFollow.Items.Clear();
            cmbFollow.Items.Add(new CameraChoice(null, "None"));
            int index = 0;
            if (item != null)
                foreach (var target in doc!.Scene.Entities.Where(e => e != item))
                {
                    int row = cmbFollow.Items.Add(new CameraChoice(target, $"{target.Name} ({target.Id})"));
                    if (lens?.FollowEntityId == target.Id) index = row;
                }
            cmbFollow.SelectedIndex = index;
            ShowFollowOffset();
        }
        finally { loadingInspector = false; }
        UpdateComponentFields();
    }

    private void ShowFollowOffset()
    {
        var offset = doc?.Selected?.Camera?.FollowOffset ?? Vector2.Zero;
        ShowValue(numFollowX, offset.X);
        ShowValue(numFollowY, offset.Y);
    }

    private void UpdateComponentFields()
    {
        if (loadingInspector) return;
        bool sprite = chkSprite.Checked, body = chkBody.Checked, camera = chkCamera.Checked;
        bool shape = body && cmbShape.SelectedIndex > 0;
        bool box = shape && cmbShape.SelectedIndex == 1;
        cmbAddComponent.Items.Clear();
        cmbAddComponent.Items.Add("Add Component...");
        if (!sprite) cmbAddComponent.Items.Add("Sprite");
        if (!body) cmbAddComponent.Items.Add("Rigidbody");
        if (!shape) cmbAddComponent.Items.AddRange(["Box collider", "Circle collider"]);
        if (!camera) cmbAddComponent.Items.Add("Camera");
        cmbAddComponent.SelectedIndex = 0;
        cmbAddComponent.Enabled = doc?.Selected != null && cmbAddComponent.Items.Count > 1;

        btnAsset.Enabled = btnClearAsset.Enabled = txtAsset.Enabled = sprite;
        btnImport.Enabled = sprite && doc?.Selected?.Sprite != null;
        numLayer.Enabled = numRed.Enabled = numGreen.Enabled = numBlue.Enabled = numAlpha.Enabled = sprite;
        cmbBody.Enabled = numVelocityX.Enabled = numVelocityY.Enabled = body;
        numGravity.Enabled = numDamping.Enabled = chkFixed.Enabled = cmbShape.Enabled = body;
        chkTrigger.Enabled = numOffsetX.Enabled = numOffsetY.Enabled = shape;
        numDensity.Enabled = numFriction.Enabled = numBounce.Enabled = shape;
        // Keep one scrollable child in the tab while the shape-specific rows reflow.
        colliderRows.SuspendLayout();
        boxFields.Visible = box;
        circleFields.Visible = shape && !box;
        colliderRows.ResumeLayout();
        numBoxX.Enabled = numBoxY.Enabled = !chkAutoBox.Checked;
        chkActive.Enabled = camera && doc?.Scene.ActiveCameraEntityId != doc?.SelectedId;
        numCameraZoom.Enabled = cmbFollow.Enabled = camera;
        numFollowX.Enabled = numFollowY.Enabled = camera && cmbFollow.SelectedIndex > 0;
    }

    private ComponentState ReadComponents(ComponentState before, Vector2 size)
    {
        var tint = before.Sprite?.Tint ?? Vector4.One;
        var original = before.Shape;
        SpriteValues? sprite = chkSprite.Checked ? new(txtAsset.Text,
            new(ReadValue(numRed, tint.X), ReadValue(numGreen, tint.Y), ReadValue(numBlue, tint.Z), ReadValue(numAlpha, tint.W)),
            (int)numLayer.Value) : null;
        BodyValues? body = chkBody.Checked ? new(Enum.Parse<BodyType2D>(cmbBody.Text),
            Pair(numVelocityX, numVelocityY, before.Body?.Velocity ?? default),
            ReadValue(numGravity, before.Body?.Gravity ?? 1), ReadValue(numDamping, before.Body?.Damping ?? 0), chkFixed.Checked) : null;
        ColliderValues? shape = body != null && cmbShape.SelectedIndex > 0 ? new(
            cmbShape.SelectedIndex == 1 && !chkAutoBox.Checked ? Pair(numBoxX, numBoxY, original?.Size ?? size) : null,
            cmbShape.SelectedIndex == 2 ? ReadValue(numRadius, original?.Radius ?? 16) : null,
            Pair(numOffsetX, numOffsetY, original?.Offset ?? default), chkTrigger.Checked,
            ReadValue(numDensity, original?.Density ?? 1), ReadValue(numFriction, original?.Friction ?? 0.3f),
            ReadValue(numBounce, original?.Restitution ?? 0)) : null;
        var target = (cmbFollow.SelectedItem as CameraChoice)?.Item;
        CameraValues? camera = chkCamera.Checked ? new(ReadValue(numCameraZoom, before.Camera?.Zoom ?? 1), target?.Id,
            Pair(numFollowX, numFollowY, before.Camera?.Offset ?? default)) : null;
        return new ComponentState(chkEnabled.Checked, sprite, body, shape, camera);
    }

    private static Vector2 Pair(NumericUpDown x, NumericUpDown y, Vector2 original) =>
        new(ReadValue(x, original.X), ReadValue(y, original.Y));

    private bool HasPendingEdits(EditorSession session)
    {
        if (session.Selected is not { } item)
        {
            var gravity = session.Scene.Physics.Gravity;
            return Pair(numGravityX, numGravityY, gravity) != gravity;
        }
        var before = ComponentState.Read(item);
        var center = session.Center(item);
        if (LocalSpace && item.Parent != null) center = item.Parent.InverseTransformPoint(center);
        var angle = LocalSpace ? item.LocalRotationRadians : item.RotationRadians;
        return txtName.Text != item.Name || Pair(numX, numY, center) != center ||
            Pair(numW, numH, item.Size) != item.Size ||
            numAngle.Value != DisplayValue(numAngle, float.RadiansToDegrees(angle)) ||
            numScale.Value != DisplayValue(numScale, LocalSpace ? item.LocalScale : item.WorldScale) ||
            ReadComponents(before, item.Size) != before || (chkActive.Checked && item.Id != session.Scene.ActiveCameraEntityId);
    }

    private void Apply(EditorSession session)
    {
        if (session.Selected is not { } item) return;
        var parts = ReadComponents(ComponentState.Read(item), item.Size);
        var angle = LocalSpace ? item.LocalRotationRadians : item.RotationRadians;
        var scale = LocalSpace ? item.LocalScale : item.WorldScale;
        var center = session.Center(item);
        if (LocalSpace && item.Parent != null) center = item.Parent.InverseTransformPoint(center);
        var position = Pair(numX, numY, center);
        var size = Pair(numW, numH, item.Size);
        session.Apply(txtName.Text, position, size,
            numAngle.Value == DisplayValue(numAngle, float.RadiansToDegrees(angle)) ? null : float.DegreesToRadians((float)numAngle.Value),
            numScale.Value == DisplayValue(numScale, scale) ? null : (float)numScale.Value, LocalSpace, parts,
            parts.Camera != null && chkActive.Checked ? item.Id : session.Scene.ActiveCameraEntityId);
        output.Text = $"Applied changes to {item.Name}. Save to write the scene.";
    }
}
