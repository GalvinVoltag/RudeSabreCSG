using System;
using System.Text;
using UnityEngine;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public class CubeShape : BrushShape
    {
        public override bool isChanged => false;
        public override string DisplayName => "Cube";

        public override string IconPath => "Gizmos/ButtonCube.png";

        public override Polygon[] GetSourcePolygons(Brush brush) => new Polygon[]
        {
            new Polygon(new Vertex[]
            {
                new Vertex(new Vector3(-1, -1, 1), new Vector3(0, 0, 1), new Vector2(1, 0)),
                new Vertex(new Vector3(1, -1, 1), new Vector3(0, 0, 1), new Vector2(0, 0)),
                new Vertex(new Vector3(1, 1, 1), new Vector3(0, 0, 1), new Vector2(0, 1)),
                new Vertex(new Vector3(-1, 1, 1), new Vector3(0, 0, 1), new Vector2(1, 1)),
            }, null, false, false),

            // Left
            new Polygon(new Vertex[]
            {
                new Vertex(new Vector3(-1, -1, -1), new Vector3(-1, 0, 0), new Vector2(1, 0)),
                new Vertex(new Vector3(-1, -1, 1), new Vector3(-1, 0, 0), new Vector2(0, 0)),
                new Vertex(new Vector3(-1, 1, 1), new Vector3(-1, 0, 0), new Vector2(0, 1)),
                new Vertex(new Vector3(-1, 1, -1), new Vector3(-1, 0, 0), new Vector2(1, 1)),
            }, null, false, false),

            // Front
            new Polygon(new Vertex[]
            {
                new Vertex(new Vector3(1, -1, 1), new Vector3(1, 0, 0), new Vector2(1, 0)),
                new Vertex(new Vector3(1, -1, -1), new Vector3(1, 0, 0), new Vector2(0, 0)),
                new Vertex(new Vector3(1, 1, -1), new Vector3(1, 0, 0), new Vector2(0, 1)),
                new Vertex(new Vector3(1, 1, 1), new Vector3(1, 0, 0), new Vector2(1, 1)),
            }, null, false, false),

            // Right
            new Polygon(new Vertex[]
            {
                new Vertex(new Vector3(1, -1, -1), new Vector3(0, 0, -1), new Vector2(1, 0)),
                new Vertex(new Vector3(-1, -1, -1), new Vector3(0, 0, -1), new Vector2(0, 0)),
                new Vertex(new Vector3(-1, 1, -1), new Vector3(0, 0, -1), new Vector2(0, 1)),
                new Vertex(new Vector3(1, 1, -1), new Vector3(0, 0, -1), new Vector2(1, 1)),
            }, null, false, false),

            // Bottom
            new Polygon(new Vertex[]
            {
                new Vertex(new Vector3(-1, -1, -1), new Vector3(0, -1, 0), new Vector2(1, 0)),
                new Vertex(new Vector3(1, -1, -1), new Vector3(0, -1, 0), new Vector2(0, 0)),
                new Vertex(new Vector3(1, -1, 1), new Vector3(0, -1, 0), new Vector2(0, 1)),
                new Vertex(new Vector3(-1, -1, 1), new Vector3(0, -1, 0), new Vector2(1, 1)),
            }, null, false, false),

            // Top
            new Polygon(new Vertex[]
            {
                new Vertex(new Vector3(-1, 1, -1), new Vector3(0, 1, 0), new Vector2(1, 0)),
                new Vertex(new Vector3(-1, 1, 1), new Vector3(0, 1, 0), new Vector2(0, 0)),
                new Vertex(new Vector3(1, 1, 1), new Vector3(0, 1, 0), new Vector2(0, 1)),
                new Vertex(new Vector3(1, 1, -1), new Vector3(0, 1, 0), new Vector2(1, 1)),
            }, null, false, false)
        };

        public override Vector3[][] GetCollisionVertices(Brush brush)
        {
            return new Vector3[][]
            {
                new []
                {
                    new Vector3(-1, -1, -1),
                    new Vector3(-1, -1,  1),
                    new Vector3(-1,  1, -1),
                    new Vector3(-1,  1,  1),
                    new Vector3( 1, -1, -1),
                    new Vector3( 1, -1,  1),
                    new Vector3( 1,  1, -1),
                    new Vector3( 1,  1,  1),
                }
            };
        }

        public override void DrawSettings(Brush brush)
        {
            return;
        }
    }
}