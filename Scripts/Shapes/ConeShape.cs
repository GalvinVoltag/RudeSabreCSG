using System;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class ConeShape : BrushShape
    {
        public int sides = 16;
        
        public override string DisplayName => "Cone";

        public override string IconPath => "Gizmos/ButtonCone.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GenerateCone(sides);

        public override void DrawSettings(Brush brush)
        {
            int oldsides = sides;
            sides = Mathf.Max(EditorGUILayout.IntField("Sides: ", sides), 3);
            
            if (sides != oldsides && brush is PrimitiveBrush primitive)
            {
                Undo.RecordObject(primitive, "Change Cone Side Count");
                Bounds localBounds = brush.GetBounds();
                primitive.sourcePolygons = GetSourcePolygons(brush);

                if (localBounds.size != new Vector3(2, 2, 2))
                {
                    BrushUtility.Resize(primitive, localBounds.size);
                }
                else
                {
                    brush.Invalidate(true);
                }
            }
        }
    }
}