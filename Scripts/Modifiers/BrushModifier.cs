using System;
using System.Collections.Generic;
using System.Linq;
using Sabresaurus.SabreCSG;
using UnityEngine;
using Object = System.Object;

namespace SabreCSG.Modifiers
{
    
    [Serializable]
    public abstract class BrushModifier
    {
        public BrushModifier()
        {
            
        }

        public abstract float GUIHeight { get; }
        public abstract bool changed { get; }
        public abstract void DrawModifierGUI(Rect rect);
        

        public virtual List<Polygon> ApplyModifier(List<Polygon> polygons)
        {
            return polygons;
        }
        
    }
}