using System;
using System.Collections.Generic;
using System.Data.OleDb;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class SphereShape : BrushShape
    {
        public int lateralResolution = 6;
        public int oldLateralResolution = 6;
        
        public int longitudinalResolution = 12;
        public int oldLongitudinalResolution = 12;

        public override bool isChanged => longitudinalResolution != oldLongitudinalResolution ||
                                          lateralResolution != oldLateralResolution;

        public override string DisplayName => "Sphere";

        public override string IconPath => "Gizmos/ButtonSphere.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GeneratePolarSphere(lateralResolution, longitudinalResolution);
        
        public override Vector3[][] GetCollisionVertices(Brush brush)
        {
            List<Vector3> vertices = new List<Vector3>();
            Polygon[] polygons = GetSourcePolygons(brush);

            foreach (var poly in polygons)
            {
                foreach (var vertex in poly.Vertices)
                {
                    if (!vertices.Contains(vertex.Position))
                        vertices.Add(vertex.Position);
                }
            }

            return new[] { vertices.ToArray() };
        }

        public override void DrawSettings(Brush brush)
        {
            lateralResolution = Mathf.Max(EditorGUILayout.IntField("Lateral Resolution: ", lateralResolution), 2);
            
            longitudinalResolution = Mathf.Max(EditorGUILayout.IntField("Longitudinal Resolution: ", longitudinalResolution), 3);
            
            if (isChanged && brush is PrimitiveBrush primitive)
            {
                oldLateralResolution = lateralResolution;
                oldLongitudinalResolution = longitudinalResolution;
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