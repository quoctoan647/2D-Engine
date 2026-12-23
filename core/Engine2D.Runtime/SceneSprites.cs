using System.Numerics;
using Engine2D.Core;
using Engine2D.Graphics;

namespace Engine2D.Runtime;

/// <summary>Shared sprite projection for the player and the stationary editor scene.</summary>
public static class SceneSprites
{
    // OrderBy is stable, so entities later in the scene win ties within a layer.
    public static IEnumerable<Entity2D> InDrawOrder(Scene2D scene) =>
        scene.Entities.Where(entity => entity.Enabled && entity.Sprite != null)
            .OrderBy(entity => entity.Sprite!.Layer);

    /// <summary>Keep the texture cache local to one workspace and viewport.</summary>
    public static SpriteDraw[] BuildDrawList(Engine2DWorkspace workspace, Scene2D scene,
        Dictionary<string, TextureHandle> textures, GraphicsViewport viewport) =>
        BuildDrawList(workspace, scene, textures, viewport.WhiteTexture, viewport.CreateTexture);

    internal static SpriteDraw[] BuildDrawList(Engine2DWorkspace workspace, Scene2D scene,
        Dictionary<string, TextureHandle> textures, TextureHandle white, Func<TextureData, TextureHandle> upload)
    {
        return InDrawOrder(scene).Select(entity =>
        {
            Sprite2D sprite = entity.Sprite!;
            TextureHandle texture = white;
            if (!string.IsNullOrWhiteSpace(sprite.AssetPath) &&
                !textures.TryGetValue(sprite.AssetPath, out texture))
            {
                string path = workspace.ResolveAssetPath(sprite.AssetPath);
                texture = upload(PngTextureLoader.Load(path));
                textures.Add(sprite.AssetPath, texture);
            }
            return new SpriteDraw(texture, entity.Position, entity.WorldSize, entity.RotationRadians,
                sprite.Tint, new Vector4(0, 0, 1, 1));
        }).ToArray();
    }
}
