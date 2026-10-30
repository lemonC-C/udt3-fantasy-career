using System;
using UnityEngine;
using UDT3.Core;

namespace UDT3.State
{
    [Serializable]
    public class StyleCountEntry
    {
        [SerializeField] private StableId styleSide;
        [SerializeField] private int count;

        public StableId StyleSide => styleSide;
        public int Count => count;

        public StyleCountEntry(
            StableId styleSide,
            int count)
        {
            this.styleSide = styleSide;
            this.count = count;
        }

        public void AddOne()
        {
            count++;
        }
    }
}
