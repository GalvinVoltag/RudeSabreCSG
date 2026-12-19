using System;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class CylinderShape : BrushShape
    {
        public int sides = 16;
        
        public override string DisplayName => "Cylinder";

        public override string IconPath => "Gizmos/ButtonCylinder.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GenerateCylinder(sides);

        public override void DrawSettings(Brush brush)
        {
            int oldsides = sides;
            sides = Mathf.Max(EditorGUILayout.IntField("Sides: ", sides), 3);
            if (sides != oldsides && brush is PrimitiveBrush primitive)
            {
                Undo.RecordObject(primitive, "Change Cylinder Side Count");
                Bounds localBounds = brush.GetBounds();
                primitive.sourcePolygons =  BrushFactory.GenerateCylinder(sides);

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