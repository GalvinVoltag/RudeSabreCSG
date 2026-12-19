using System;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class Sphere : BrushShape
    {
        public int lateralResolution = 6;
        public int longitudinalResolution = 12;
        
        public override string DisplayName => "Sphere";

        public override string IconPath => "Gizmos/ButtonSphere.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GeneratePolarSphere(lateralResolution, longitudinalResolution);

        public override void DrawSettings(Brush brush)
        {
            int oldLateralResolution = lateralResolution;
            lateralResolution = Mathf.Max(EditorGUILayout.IntField("Lateral Resolution: ", lateralResolution), 2);
            
            int oldLongitudinalResolution = longitudinalResolution;
            longitudinalResolution = Mathf.Max(EditorGUILayout.IntField("Longitudinal Resolution: ", longitudinalResolution), 3);
            
            if ((oldLateralResolution != lateralResolution || oldLongitudinalResolution != longitudinalResolution) && brush is PrimitiveBrush primitive)
            {
                Undo.RecordObject(primitive, "Change Sphere Resolution");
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