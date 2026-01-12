using System;
using UnityEngine;

namespace InteliMapPro
{
    [Serializable]
    public struct DirectionalBools
    {
        public DirectionalBools(bool top, bool bottom, bool left, bool right)
        {
            this.top = top;
            this.bottom = bottom;
            this.left = left;
            this.right = right;
        }

        [Tooltip("和y的方向相同。")]
        [SerializeField] public bool top;
        [Tooltip("和- y方向相同。")]
        [SerializeField] public bool bottom;
        [Tooltip("和- x方向相同。")]
        [SerializeField] public bool left;
        [Tooltip("和x正方向相同。")]
        [SerializeField] public bool right;

        public static bool operator ==(DirectionalBools lhs, DirectionalBools rhs)
        {
            return lhs.top == rhs.top && lhs.bottom == rhs.bottom && lhs.left == rhs.left && lhs.right == rhs.right;
        }

        public static bool operator !=(DirectionalBools lhs, DirectionalBools rhs)
        {
            return !(lhs == rhs);
        }

        public override string ToString()
        {
            return (top ? "[T " : "[_ ") + (bottom ? "B " : "_ ") + (left ? "L " : "_ ") + (right ? "R]" : "_]");
        }

        public override bool Equals(object obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }
    }
}