
using System;
using UnityEngine;

namespace AhmedabadLife.Save
{
    /// <summary>JsonUtility-friendly replacement for Vector3 in save files.</summary>
    [Serializable]
    public struct SerializableVector3
    {
        public float x;
        public float y;
        public float z;

        public SerializableVector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public Vector3 ToVector3()
        {
            return new Vector3(x, y, z);
        }

        public static SerializableVector3 FromVector3(Vector3 value)
        {
            return new SerializableVector3(value.x, value.y, value.z);
        }
    }
}
