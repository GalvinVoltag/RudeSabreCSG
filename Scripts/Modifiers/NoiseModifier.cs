using System;
using System.Collections.Generic;
using Sabresaurus.SabreCSG;
using UnityEditor;
using UnityEngine;

namespace SabreCSG.Modifiers
{
    [Serializable]
    public class BevelModifier : BrushModifier
    {
        public override float GUIHeight => EditorGUIUtility.singleLineHeight;
        public override bool changed => false;
        public override void DrawModifierGUI(Rect rect)
        {
            float line = EditorGUIUtility.singleLineHeight;
            
            EditorGUI.DrawRect(new Rect(rect.x-line, rect.y, rect.width+line, line), new Color(0.2f, 0.2f, 0.2f, 0.8f));
            EditorGUI.LabelField(new Rect(rect.x, rect.y, rect.width, line), GetType().Name, style: EditorStyles.boldLabel);
        }
    }
    
    [Serializable]
    public class NoiseModifier : BrushModifier
    {
        public Vector3 noiseAxis = Vector3.zero;
        public Vector3 noiseSize = Vector3.one;
        public float noiseBias = 0;
        

        public override float GUIHeight => EditorGUIUtility.singleLineHeight*3;
        public override bool changed => _changed;
        private bool _changed = false;

        public override void DrawModifierGUI(Rect rect)
        {
            _changed = false;
            
            float line = EditorGUIUtility.singleLineHeight;
            Vector3 differenceCache = noiseAxis + noiseSize;
            float oldBias = noiseBias;

            EditorGUI.DrawRect(new Rect(rect.x-line, rect.y, rect.width+line, line), new Color(0.2f, 0.2f, 0.2f, 0.8f));
            EditorGUI.LabelField(new Rect(rect.x, rect.y, rect.width, line), GetType().Name, style: EditorStyles.boldLabel);
            
            noiseAxis = EditorGUI.Vector3Field(new Rect(rect.x, rect.y + line  , rect.width, line), new GUIContent("Noise Axis"), noiseAxis);
            noiseSize = EditorGUI.Vector3Field(new Rect(rect.x, rect.y + line*2, rect.width, line), new GUIContent("Noise Size"), noiseSize);
            noiseBias = EditorGUI.Slider(new Rect(rect.x, rect.y + line*3, rect.width, line), new GUIContent("Noise Size"), noiseBias, -1, 1);

            if ((noiseAxis + noiseSize - differenceCache).sqrMagnitude > 0.001f || Mathf.Abs(noiseBias - oldBias) < 0.001f)
                _changed = true;
        }

        public override List<Polygon> ApplyModifier(List<Polygon> polygons)
        {
            foreach (Polygon polygon in polygons)
            {
                foreach (Vertex vertex in polygon.Vertices)
                {
                    vertex.Position += (Unity.Mathematics.noise.cnoise(vertex.Position.Multiply(noiseSize))*2 + noiseBias) * noiseAxis;
                }
            }
            
            return polygons;
        }
    }
}