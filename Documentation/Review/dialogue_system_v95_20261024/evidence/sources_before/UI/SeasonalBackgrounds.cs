using System;
using UnityEngine;
namespace UDT3.UI
{
    [Serializable] public sealed class SeasonalBackgrounds
    {
        public Sprite spring,summer,autumn,winter;
        public static int SeasonIndex(int month)=>month>=3 && month<=5 ? 0 : month>=6 && month<=8 ? 1 : month>=9 && month<=11 ? 2 : 3;
        public Sprite ForMonth(int month){switch(SeasonIndex(month)){case 0:return spring;case 1:return summer;case 2:return autumn;default:return winter;}}
    }
}
