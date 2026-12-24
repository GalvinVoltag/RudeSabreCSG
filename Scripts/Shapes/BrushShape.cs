using System;
using System.Linq;
using System.Numerics;
using UnityEditor;

namespace Sabresaurus.SabreCSG
{
    [Serializable]
    public abstract class BrushShape
    {
        private static BrushShape[] brushShapeCache;
        public static BrushShape[] AllBrushShapes {
            get {
                brushShapeCache ??= TypeCache.GetTypesDerivedFrom<BrushShape>()
                    .Select(b => (BrushShape)Activator.CreateInstance(b)).ToArray();
                return brushShapeCache;
            }
        }
        
        public abstract string DisplayName { get; }
        
        public abstract string IconPath { get; }
        
        public abstract bool isChanged { get; }

        public abstract Polygon[] GetSourcePolygons(Brush brush);

        public abstract UnityEngine.Vector3[][] GetCollisionVertices(Brush brush);

        public abstract void DrawSettings(Brush brush);
    }
}