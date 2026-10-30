using System;
using UnityEngine;

namespace UDT3.Core
{
    [Serializable]
    public struct StableId
    {
        [SerializeField] private string value;

        public string Value => value;

        public StableId(string value)
        {
            this.value = value;
        }

        public override string ToString()
        {
            return value;
        }
    }
}
