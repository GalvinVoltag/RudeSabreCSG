using System;
using UnityEditor;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class StairShape : BrushShape
    {
        public int steps = 6;
        public int oldSteps = 6;
        
        public float UVSize = 1;
        public float oldUVSize = 1;

        public override bool isChanged => steps != oldSteps || UVSize != oldUVSize;

        public override string DisplayName => "Stair";

        public override string IconPath => "Gizmos/ButtonStairs.png";

        public override Polygon[] GetSourcePolygons(Brush brush)
        {
            Polygon[] generatedPolygons = new Polygon[4 * steps + 2];

            for (int i = 0; i < steps; i++)
            {
                float stepSize = (1f / steps)*2;
                float stepPosi = (i / (float)steps)*2 -1;
                
                // Step Right
                generatedPolygons[i * 4 + 0] = new Polygon(new Vertex[]
                {
                    new Vertex(1,  -1               , stepPosi         , UVRelation.YZ, UVSize), // bottom back
                    new Vertex(1,  stepPosi+stepSize, stepPosi         , UVRelation.YZ, UVSize), // top back
                    new Vertex(1,  stepPosi+stepSize, stepPosi+stepSize, UVRelation.YZ, UVSize), // top front
                    new Vertex(1,  -1               , stepPosi+stepSize, UVRelation.YZ, UVSize), // bottom front
                }, null, false, false);
                
                // Step Left
                generatedPolygons[i * 4 + 1] = new Polygon(new Vertex[]
                {
                    new Vertex(-1,  -1               , stepPosi         , UVRelation.YZ, UVSize), // bottom back
                    new Vertex(-1,  -1               , stepPosi+stepSize, UVRelation.YZ, UVSize), // bottom front
                    new Vertex(-1,  stepPosi+stepSize, stepPosi+stepSize, UVRelation.YZ, UVSize), // top front
                    new Vertex(-1,  stepPosi+stepSize, stepPosi         , UVRelation.YZ, UVSize), // top back
                }, null, false, false);
                
                // Step Top
                generatedPolygons[i * 4 + 2] = new Polygon(new Vertex[]
                {
                    new Vertex(-1,  stepPosi+stepSize, stepPosi         , UVRelation.XZ, UVSize), // left back
                    new Vertex(-1,  stepPosi+stepSize, stepPosi+stepSize, UVRelation.XZ, UVSize), // left front
                    new Vertex( 1,  stepPosi+stepSize, stepPosi+stepSize, UVRelation.XZ, UVSize), // right front
                    new Vertex( 1,  stepPosi+stepSize, stepPosi         , UVRelation.XZ, UVSize), // right back
                }, null, false, false);
                
                // Step Back
                generatedPolygons[i * 4 + 3] = new Polygon(new Vertex[]
                {
                    new Vertex(-1,  stepPosi         , stepPosi, UVRelation.XY, UVSize), // bottom left
                    new Vertex(-1,  stepPosi+stepSize, stepPosi, UVRelation.XY, UVSize), // top left
                    new Vertex( 1,  stepPosi+stepSize, stepPosi, UVRelation.XY, UVSize), // top right
                    new Vertex( 1,  stepPosi         , stepPosi, UVRelation.XY, UVSize), // bottom right
                }, null, false, false);
            }

            // Bottom
            generatedPolygons[steps * 4 + 0] = new Polygon(new Vertex[]
            {
                new Vertex(-1,  -1, -1, UVRelation.XZ, UVSize), // left back
                new Vertex( 1,  -1, -1, UVRelation.XZ, UVSize), // right back
                new Vertex( 1,  -1,  1, UVRelation.XZ, UVSize), // right front
                new Vertex(-1,  -1,  1, UVRelation.XZ, UVSize), // left front
            }, null, false, false);
            
            // Front
            generatedPolygons[steps * 4 + 1] = new Polygon(new Vertex[]
            {
                new Vertex(-1,  -1,  1, UVRelation.XY, UVSize), // bottom left
                new Vertex( 1,  -1,  1, UVRelation.XY, UVSize), // bottom right
                new Vertex( 1,   1,  1, UVRelation.XY, UVSize), // top right
                new Vertex(-1,   1,  1, UVRelation.XY, UVSize), // top left
            }, null, false, false);
            
            return generatedPolygons;
        }

        public override Vector3[][] GetCollisionVertices(Brush brush)
        {
            return new Vector3[][]
            {
                new []
                {
                    new Vector3(-1, -1, -1),
                    new Vector3(-1, -1,  1),
                    new Vector3( 1, -1, -1),
                    new Vector3( 1, -1,  1),
                    new Vector3( 1,  1, -1),
                    new Vector3( 1,  1,  1),
                }
            };
        }

        public override void DrawSettings(Brush brush)
        {
            steps = Mathf.Max(EditorGUILayout.IntField("Steps: ", steps), 2);
            
            UVSize = EditorGUILayout.FloatField("UV Size: ", UVSize);
            
            if ((steps != oldSteps || !Mathf.Approximately(oldUVSize, UVSize)) && brush is PrimitiveBrush primitive)
            {
                oldSteps = steps;
                oldUVSize = UVSize;
                Undo.RecordObject(primitive, "Change Stair Step Count");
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