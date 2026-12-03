using System;
using System.Collections.Generic;
using Sabresaurus.SabreCSG;
using UnityEngine;

namespace SabreCSG.Modifiers
{
    public class BrushNoiseModifier : BrushModifier
    {
        public Vector3 noiseAxis = Vector3.zero;
        public Vector3 noiseSize = Vector3.one;
        
        
        private Vector3 noiseAxisCache = Vector3.zero;
        private Vector3 noiseSizeCache = Vector3.one;

        public void OnValidate()
        {
            if (noiseAxis == noiseAxisCache &&
                noiseSize == noiseSizeCache) return;
            noiseAxisCache = noiseAxis;
            var brush = gameObject.GetComponent<BrushBase>();
            if (brush) {
                foreach (var cache in brush.caches)
                    cache.shouldBuildVisual = true;
            }
        }

        public override List<Polygon> ApplyModifier(List<Polygon> polygons)
        {
            foreach (Polygon polygon in polygons)
            {
                foreach (Vertex vertex in polygon.Vertices)
                {
                    vertex.Position += (Unity.Mathematics.noise.cnoise(vertex.Position.Multiply(noiseSize))*2 - 1) * noiseAxis;
                }
            }
            
            return polygons;
        }
    }
}