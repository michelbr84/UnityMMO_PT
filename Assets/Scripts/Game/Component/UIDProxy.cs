using Unity.Entities;
using UnityEngine;

namespace UnityMMO
{
    public struct UID : IComponentData
    {
        public long Value;
    }

    public class UIDProxy : MonoBehaviour { public long Value; }

}