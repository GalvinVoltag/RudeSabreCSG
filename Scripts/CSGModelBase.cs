#if UNITY_EDITOR || RUNTIME_CSG

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Reflection;

namespace Sabresaurus.SabreCSG
{
    /// <summary>
    /// Base class for CSG Model, can be used on its own for run-time deployed CSG
    /// </summary>
    // [ExecuteInEditMode]
    // public class CSGModelBase : MonoBehaviour
    // {
    //     
    //
    //
    //     /// <summary>
    //     /// The internal update counter to determine whether a large update is currently happening.
    //     /// <para>This is a hack! It does not fix the underlying cause of a too slow tracking method!</para>
    //     /// </summary>
    //     private int updateCounter = 0;
    //
   
    //
    //     /// <summary>
    //     /// Gets a value indicating whether a very large scene update is currently occuring.
    //     /// <para>This is a hack! It does not fix the underlying cause of a too slow tracking method!</para>
    //     /// </summary>
    //     /// <value><c>true</c> if there is a large scene update in progress; otherwise, <c>false</c>.</value>
    //     internal bool IsUpdating { get { return updateCounter > 0; } }
    //
    //     public BuildMetrics BuildMetrics
    //     {
    //         get
    //         {
    //             return BuildContext.buildMetrics;
    //         }
    //     }
    //
    //     public int BrushCount
    //     {
    //         get
    //         {
    //             int brushCount = 0;
    //             for (int i = 0; i < brushes.Count; i++)
    //             {
    //                 if (brushes[i] != null)
    //                 {
    //                     brushCount++;
    //                 }
    //             }
    //             return brushCount;
    //         }
    //     }
    //
    
    //
    
    //
    //     
    //
    //     /// <summary>
    //     /// Builds the brushes into final meshes
    //     /// </summary>
    //     /// <param name="forceRebuild">If set to <c>true</c> all brushes will be built and cached data ignored, otherwise SabreCSG will only rebuild brushes it knows have changed</param>
    //     /// <param name="buildInBackground">If set to <c>true</c> the majority of the build will occur in a background thread</param>
    //     public virtual void Build(bool forceRebuild, bool buildInBackground)
    //     {
    //         // If any of the build settings have changed, force all brushes to rebuild
    //         if (!lastBuildSettings.IsBuilt || CSGBuildSettings.AreDifferent(buildSettings, lastBuildSettings))
    //         {
    //             forceRebuild = true;
    //         }
    //         
    //         // Make sure we have the most accurate list of brushes, ignoring inactive objects
    //         brushes = new List<Brush>(transform.GetComponentsInChildren<Brush>(false));
    //
    //         // Let each brush know it's about to be built
    //         for (int i = 0; i < brushes.Count; i++)
    //         {
    //             brushes[i].PrepareToBuild(brushes, forceRebuild);
    //         }
    //
    //         // Perform a check to make sure the default material is OK
    //         Material defaultMaterial = GetDefaultMaterial();
    //
    //         if (defaultMaterial == null)
    //         {
    //             Debug.LogError("Default fallback material file is missing, try reimporting SabreCSG");
    //         }
    //
    //         // Make sure the build context has been initialized.
    //         if (buildContext == null)
    //             buildContext = BuildContext;
    //
    //         // BuildStatus buildStatus = CSGFactory.Build(
    //         //     brushes,
    //         //     buildSettings,
    //         //     buildContext,
    //         //     this.transform,
    //         //     materialMeshDictionary,
    //         //     polygonsRemoved,
    //         //     forceRebuild,
    //         //     OnBuildProgressChanged,
    //         //     OnFinalizeVisualMesh,
    //         //     buildInBackground);
    //
    //         // if (buildStatus == BuildStatus.Complete)
    //         // {
    //         //     OnBuildComplete();
    //         // }
    //     }
    //
    //     
    //
    //     /// <summary>
    //     /// Called to alert the CSG Model that a new brush has been created
    //     /// </summary>
    //     public bool TrackBrush(Brush brush)
    //     {
    //         // If we don't already know about the brush, add it
    //         if (!brushes.Contains(brush))
    //         {
    //             brushes.Add(brush);
    //             return true;
    //         }
    //         else
    //         {
    //             return false;
    //         }
    //     }
    //
    
    //
    //     public virtual bool AreBrushesVisible
    //     {
    //         get
    //         {
    //             return false;
    //         }
    //     }
    //     
    //
    //     
    //
    
    //
    
    //
    
    //
    
    //
    //     
    //
    //     
    //
    //     
    //

    //
    
    //
    //     public Transform GetMeshGroupTransform()
    //     {
    //         Transform meshGroup = transform.Find("MeshGroup");
    //         return meshGroup;
    //     }
    //
    
    //
    //     public virtual void OnBuildProgressChanged(float progress)
    //     {
    //     }
    //
    //     public virtual void OnFinalizeVisualMesh(GameObject newGameObject, Mesh mesh)
    //     {
    //     }
    //
    
    //
    //     
    //
    //     //		public void SetDefaultMaterial(Material newMaterial)
    //     //		{
    //     //			buildSettings.DefaultVisualMaterial = newMaterial;
    //     //			// Make sure there is a material set, setting null with reset to default
    //     //			EnsureDefaultMaterialSet();
    //     //		}
    //
    //     
    //
    //     public virtual Material GetDefaultFallbackMaterial()
    //     {
    //         return Resources.Load(DEFAULT_FALLBACK_MATERIAL_PATH) as Material;
    //     }
    //
    //     public class RayHitComparer : IComparer
    //     {
    //         public int Compare(object x, object y)
    //         {
    //             return ((RaycastHit)x).distance.CompareTo(((RaycastHit)y).distance);
    //         }
    //     }
    // }
}

#endif