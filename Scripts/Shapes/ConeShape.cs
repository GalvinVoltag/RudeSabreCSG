using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class ConeShape : BrushShape
    {
        public int sides = 16;
        public int oldSides = 16;

        public override bool isChanged => sides != oldSides;

        public override string DisplayName => "Cone";

        public override string IconPath => "Gizmos/ButtonCone.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => BrushFactory.GenerateCone(sides);
        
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
            sides = Mathf.Max(EditorGUILayout.IntField("Sides: ", sides), 3);
            
            if (sides != oldSides && brush is PrimitiveBrush primitive)
            {
                oldSides = sides;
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