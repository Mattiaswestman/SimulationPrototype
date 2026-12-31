using Personal.Simulation.ScriptableObjects;
using UnityEngine;
using UnityEngine.Assertions;

namespace Personal.Simulation.Construction
{
    /// <summary>
    /// Makes a sprite renderer look like a see-through version of a buildable.
    /// </summary>
    public static class BlueprintVisual
    {
        public static SpriteRenderer Create(string name, Transform parent)
        {
            var visual = new GameObject(name);
            visual.transform.SetParent(parent, false);
            return visual.AddComponent<SpriteRenderer>();
        }

        public static void Show(SpriteRenderer renderer, BuildableDefinition definition, Vector2Int cell, float alpha)
        {
            // Includes inactive objects, because a prefab asset is never active in a scene.
            var source = definition.Prefab.GetComponentInChildren<SpriteRenderer>(true);
            Assert.IsNotNull(source, $"The prefab of buildable '{definition.name}' requires a {nameof(SpriteRenderer)}.");

            renderer.sprite = source.sprite;
            renderer.sharedMaterial = source.sharedMaterial;
            renderer.sortingLayerID = source.sortingLayerID;
            renderer.sortingOrder = source.sortingOrder;

            Color color = source.color;
            color.a *= alpha;
            renderer.color = color;

            renderer.transform.position = new Vector3(cell.x + 0.5f, cell.y + 0.5f, 0f);
            renderer.transform.localScale = source.transform.lossyScale;
        }
    }
}
