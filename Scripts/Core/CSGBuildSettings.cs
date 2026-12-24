#if UNITY_EDITOR || RUNTIME_CSG

using UnityEngine;
using System.Collections;
using UnityEditor;
using UnityEngine.Rendering;

namespace Sabresaurus.SabreCSG
{
    public interface ICustomEditorProvider
    {
        public void DrawInspector(Editor editor);
    }
    

    [System.Serializable]
    public class CSGBuildSettings
    {
        // Also calculate tangents (needed for Unity's built in bump mapping)
        public bool GenerateTangents = true;

        public bool SaveMeshesAsAssets = false;

        // Generate a UV2 channel for lightmapping
        [Tooltip("Note that when enabled this will have a non-trivial increase in build times")]
        public bool GenerateLightmapUVs = false;
        
        public bool GenerateCollision = false;

        // subdivide final mesh for vertex lighting. Todo: will have to turn into a modifier later
        public bool SubdivideVisualMesh = false;
        [Range(1f, 32f)]
        public float SubdivisionCellSize = 4f;

        // Unwrap settings, note these are different to what is displayed in the Model Importer, see http://docs.unity3d.com/401/Documentation/Manual/LightmappingUV.html
        [Range(0f, 1f)]
        public float UnwrapAngleError = 0.08f; // 0 to 1

        [Range(0f, 1f)]
        public float UnwrapAreaError = 0.15f; // 0 to 1

        [Range(0f, 180f)]
        public float UnwrapHardAngle = 88f; // degrees, 0 to 180

        public float UnwrapPackMargin = 0.00390625f; // Assumes a 1024 texture, pack margin = PadPixels / 1024

        /*
            Fix most of the light leaking that occurs after CSG operations.
            See https://github.com/sabresaurus/SabreCSG/issues/19#issuecomment-358567922

            In Unity even a simple box placement like below will cause dynamic light to leak through
            what may appear to be a closed corner to the player:

              Dynamic
            Light Source
               X
                X   +------+
                 X  |      |
                  X |      |
                   X|      |
             +------+------+
             |      |X
             |      | X
             |      |  X
             +------+   X
                     Light Leaks Through
                        Causes Seam

            When CSG operations hollow out brushes you may get a shape like this with the same problem:

              Dynamic
            Light Source
                X
                 X   +------+
                  X  |      |
                   X |      |
                    X|      |
                 +---+  +---+   <---+ NoCSG would not have caused a hole here.
                 |    X |
                 |     X|   <---+ This wall's normal is facing the wrong way
                 |      |         and will not block the incoming light.
                 +------+X
                     Light Leaks Through
                        Causes Seam

            By setting the shadow casting mode of the mesh to be "Two Sided" the backfacing wall will
            block the incoming light and prevent the light leak artifact from appearing.
       */

        public ShadowCastingMode ShadowCastingMode = ShadowCastingMode.TwoSided;
        public ReflectionProbeUsage ReflectionProbeUsage = ReflectionProbeUsage.BlendProbes;
        
        protected const string DEFAULT_FALLBACK_MATERIAL_PATH = "Materials/Default_Map";
        
        
        public Material _defaultVisualMaterial = null;
        public Material DefaultVisualMaterial
        {
            get
            {
                // To allow users to move the SabreCSG folder, we must base the material loading on the asset path
                if (_defaultVisualMaterial == null) 
                    _defaultVisualMaterial  = AssetDatabase.LoadMainAssetAtPath(CSGModel.GetSabreCSGPath() + 
                        "Resources/" + DEFAULT_FALLBACK_MATERIAL_PATH + ".mat") as Material;
                
                return _defaultVisualMaterial;
            }
            set => _defaultVisualMaterial = value;
        }

        [HideInInspector]
        public bool IsBuilt = false; // Only really relevant to last build settings

        public CSGBuildSettings ShallowCopy()
        {
            return (CSGBuildSettings)this.MemberwiseClone();
        }

        /// <summary>
        /// Compares two build settings and returns if they are practically different.
        /// </summary>
        public static bool AreDifferent(CSGBuildSettings settings1, CSGBuildSettings settings2)
        {
            if (settings1.GenerateTangents != settings2.GenerateTangents)
            {
                return true;
            }
            if (settings1.GenerateCollision != settings2.GenerateCollision)
            {
                return true;
            }
            if (settings1.GenerateLightmapUVs != settings2.GenerateLightmapUVs)
            {
                return true;
            }
            if (settings1.SubdivideVisualMesh != settings2.SubdivideVisualMesh)
            {
                return true;
            }
            if (settings1.SubdivideVisualMesh && settings1.SubdivisionCellSize != settings2.SubdivisionCellSize)
            {
                return true;
            }

            // Only compare UV unwrap settings if unwrapping is in use
            if (settings1.GenerateLightmapUVs && settings1.GenerateLightmapUVs)
            {
                if (settings1.UnwrapAngleError != settings2.UnwrapAngleError)
                {
                    return true;
                }

                if (settings1.UnwrapAreaError != settings2.UnwrapAreaError)
                {
                    return true;
                }

                if (settings1.UnwrapHardAngle != settings2.UnwrapHardAngle)
                {
                    return true;
                }

                if (settings1.UnwrapPackMargin != settings2.UnwrapPackMargin)
                {
                    return true;
                }
            }

            
            if (settings1.DefaultVisualMaterial != settings2.DefaultVisualMaterial)
            {
                return true;
            }

            if (settings1.ShadowCastingMode != settings2.ShadowCastingMode)
            {
                return true;
            }

            if (settings1.ReflectionProbeUsage != settings2.ReflectionProbeUsage)
            {
                return true;
            }

            // Don't compare IsBuilt

            // No practical differences found
            return false;
        }
    }
}

#endif