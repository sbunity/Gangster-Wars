using System;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SBabchuk.Runtime.Databases
{
    [Serializable]
    public abstract class ResourceReference
    {
        [SerializeField] private string _guid;
        [SerializeField] private string _path;

        public string Path => _path;
        public bool IsEmpty => string.IsNullOrEmpty(_path);
        public abstract Type AssetType { get; }
    }

    [Serializable]
    public sealed class ResourceReference<T> : ResourceReference where T : Object
    {
        public override Type AssetType => typeof(T);
    }
}
