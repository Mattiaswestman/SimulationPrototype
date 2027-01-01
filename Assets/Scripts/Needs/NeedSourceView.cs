using Personal.Simulation.Enums;
using UnityEngine;

namespace Personal.Simulation.Needs
{
    /// <summary>
    /// Put this on a prefab to make it a <see cref="NeedSource"/> in the level, such as food or a bed.
    /// </summary>
    public class NeedSourceView : MonoBehaviour
    {
        [SerializeField]
        private NeedType _type;

        [Tooltip("Seconds of use it takes to fill the need from empty.")]
        [SerializeField, Min(0.1f)]
        private float _secondsToFill = 5f;

        [Tooltip("True if this disappears after filling a need, such as food.")]
        [SerializeField]
        private bool _isConsumedOnUse;

        public NeedSource CreateSource(Vector2Int cell)
        {
            return new NeedSource(cell, _type, 1f / _secondsToFill, _isConsumedOnUse);
        }
    }
}
