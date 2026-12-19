using System;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class IcosphereShape : BrushShape
    {
        public int resolution = 1;
        
        public override string DisplayName => "Icosphere";

        public override string IconPath => "Gizmos/ButtonIcoSphere.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GenerateIcoSphere(resolution);

        public override void DrawSettings(Brush brush)
        {
            int olsResolution = resolution;
            resolution = Mathf.Max(EditorGUILayout.IntField("Resolution: ", resolution), 1);
            
            if (resolution != olsResolution && brush is PrimitiveBrush primitive)
            {
                Undo.RecordObject(primitive, "Change Icosphere Resolution");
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