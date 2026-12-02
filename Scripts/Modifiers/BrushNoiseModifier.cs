using Sabresaurus.SabreCSG;
using UnityEngine;

namespace SabreCSG.Modifiers
{
    public class BrushNoiseModifier : BrushModifier
    {
        public Vector3 noiseAxis = Vector3.zero;
        
        public override Polygon[] ApplyModifier(Polygon[] polygons)
        {
            foreach (Polygon polygon in polygons)
            {
                foreach (Vertex vertex in polygon.Vertices)
                {
                    vertex.Position += (Unity.Mathematics.noise.cnoise(vertex.Position)*2 - 1) * noiseAxis;
                    
                }
            }
            
            return polygons;
        }
    }
}