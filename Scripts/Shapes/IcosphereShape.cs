using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class IcosphereShape : BrushShape
    {
        public int resolution = 1;
        public int oldResolution = 1;
        public override bool isChanged => resolution != oldResolution;

        public override string DisplayName => "Icosphere";

        public override string IconPath => "Gizmos/ButtonIcoSphere.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GenerateIcoSphere(resolution);
        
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
            resolution = Mathf.Max(EditorGUILayout.IntField("Resolution: ", resolution), 1);
            
            if (resolution != oldResolution && brush is PrimitiveBrush primitive)
            {
                oldResolution = resolution;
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