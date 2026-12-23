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
    //     public const string VERSION_STRING = "R2.0.0-rc22";
    //
    //
    //     /// <summary>
    //     /// The internal update counter to determine whether a large update is currently happening.
    //     /// <para>This is a hack! It does not fix the underlying cause of a too slow tracking method!</para>
    //     /// </summary>
    //     private int updateCounter = 0;
    //
    //     /// <summary>
    //     /// Begin a very large and extreme scene update where you plan to add hundreds of brushes.
    //     /// This will skip several (usually important) methods related to brush tracking until the
    //     /// update has completed to prevent exponential slowdown.
    //     /// <para>This is a hack! It does not fix the underlying cause of a too slow tracking method!</para>
    //     /// </summary>
    //     internal void BeginUpdate()
    //     {
    //         updateCounter++;
    //     }
    //
    //     /// <summary>
    //     /// Ends a very large and extreme scene update where several hundred brushes were added to the scene.
    //     /// <para>This is a hack! It does not fix the underlying cause of a too slow tracking method!</para>
    //     /// </summary>
    //     internal void EndUpdate()
    //     {
    //         updateCounter--;
    //         if (updateCounter < 0) updateCounter = 0;
    //         // todo: it seems the update call in new primitive brushes tracks them for us. this works with level importers but perhaps not in all cases.
    //     }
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
    //     public PolygonEntry GetVisualPolygonEntry(int index)
    //     {
    //         int entryCount = BuildContext.VisualPolygonIndex.Length;
    //
    //         if (entryCount == 0 || index >= entryCount || index < 0)
    //         {
    //             // Return null if no polygons have been built or the index is out of range
    //             return null;
    //         }
    //         else
    //         {
    //             return BuildContext.VisualPolygonIndex[index];
    //         }
    //     }
    //
    //     public bool LastBuildHadTangents
    //     {
    //         get
    //         {
    //             return lastBuildSettings.GenerateTangents;
    //         }
    //     }
    //
    //     /// <summary>
    //     /// Get the list of brushes the CSG Model knows about
    //     /// </summary>
    //     /// <returns>List of brushes.</returns>
    //     public List<Brush> GetBrushes()
    //     {
    //         return brushes;
    //     }
    //
    //     private void Awake()
    //     {
    //         SetUpBuildContext();
    //     }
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
    //     public void OnBrushDisabled(PrimitiveBrush brush)
    //     {
    //         polygonsRemoved = true;
    //     }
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
    //     public Polygon RaycastBuiltPolygons(Ray ray, out float distance, out Brush brush)
    //     {
    //         brush = null;
    //         distance = float.MaxValue;
    //
    //         if (brushes == null || brushes.Count == 0)
    //             return null;
    //
    //         foreach (Brush B in brushes)
    //         {
    //             if (!B || !B.IsVisible || !B.gameObject.activeInHierarchy)
    //                 continue;
    //
    //             if (!B.BrushCache.Bounds.IntersectRay(ray, out var dist))
    //                 continue;
    //
    //             if (dist > distance)
    //                 continue;
    //
    //             distance = dist;
    //             brush = B;
    //         }
    //
    //         if (brush == null) return null;
    //         return GeometryHelper.RaycastPolygons(brush.BrushCache.builtVisualPolygons, ray, out distance);
    //
    //     }
    //
    //     public List<PolygonRaycastHit> RaycastBuiltPolygonsAll(Ray ray)
    //     {
    //         if (brushes == null || brushes.Count == 0) return null;
    //         
    //         List<PolygonRaycastHit> results = new List<PolygonRaycastHit>();
    //
    //         foreach (var B in brushes)
    //         {
    //             if (!B || !B.IsVisible || !B.gameObject.activeInHierarchy)
    //                 continue;
    //
    //             if (B.BrushCache.Bounds.IntersectRay(ray, out var dist))
    //                 results.AddRange(GeometryHelper.RaycastPolygonsAll(B.BrushCache.builtVisualPolygons, ray));
    //         }
    //
    //         if (results.Count == 0) return null;
    //
    //         return results;
    //     }
    //
    //     public Brush FindBrushFromPolygon(Polygon sourcePolygon)
    //     {
    //         // Find which brush contains the source polygon
    //         for (int i = 0; i < brushes.Count; i++)
    //         {
    //             if (brushes[i] != null)
    //             {
    //                 if (Array.IndexOf(brushes[i].GetPolygonIDs(), sourcePolygon.UniqueIndex) != -1)
    //                 {
    //                     return brushes[i];
    //                 }
    //             }
    //         }
    //
    //         // None found
    //         return null;
    //     }
    //
    //     // Consider getting rid of this accessor!
    //     public List<Polygon> VisualPolygons
    //     {
    //         get
    //         {
    //             return BuildContext.VisualPolygons;
    //         }
    //     }
    //
    //     public List<Polygon> GetAllSourcePolygons()
    //     {
    //         // Find the source polygon unique indexes of all the visual polygons
    //         List<Polygon> visualPolygons = BuildContext.VisualPolygons;
    //         List<int> visualPolygonIndexes = new List<int>();
    //
    //         for (int i = 0; i < visualPolygons.Count; i++)
    //         {
    //             if (!visualPolygonIndexes.Contains(visualPolygons[i].UniqueIndex))
    //             {
    //                 visualPolygonIndexes.Add(visualPolygons[i].UniqueIndex);
    //             }
    //         }
    //
    //         List<Polygon> sourcePolygons = new List<Polygon>(visualPolygonIndexes.Count);
    //
    //         for (int i = 0; i < visualPolygonIndexes.Count; i++)
    //         {
    //             Polygon sourcePolygon = GetSourcePolygon(visualPolygonIndexes[i]);
    //             sourcePolygons.Add(sourcePolygon);
    //         }
    //         return sourcePolygons;
    //     }
    //
    //     public Polygon[] BuiltPolygonsByIndex(int uniquePolygonIndex)
    //     {
    //         //			if(CurrentSettings.NewBuildEngine)
    //         //			{
    //         //				// TODO: Optimise this once Nova 1 is removed
    //         //				List<Polygon> foundPolygons = new List<Polygon>();
    //         //				for (int i = 0; i < brushes.Count; i++)
    //         //				{
    //         //					if(brushes[i] != null)
    //         //					{
    //         //						List<Polygon> brushPolygons = brushes[i].BrushCache.BuiltPolygons;
    //         //						for (int j = 0; j < brushPolygons.Count; j++)
    //         //						{
    //         //							if(brushPolygons[j].UniqueIndex == uniquePolygonIndex)
    //         //							{
    //         //								foundPolygons.Add(brushPolygons[j]);
    //         //							}
    //         //						}
    //         //					}
    //         //				}
    //         //				return foundPolygons.ToArray();
    //         //			}
    //         //			else
    //         {
    //             if (BuildContext == null || BuildContext.VisualPolygons == null)
    //             {
    //                 return new Polygon[0];
    //             }
    //
    //             List<Polygon> matchedPolygons = new List<Polygon>();
    //
    //             // Match all the polygons with the same index that are built
    //             for (int i = 0; i < BuildContext.VisualPolygons.Count; i++)
    //             {
    //                 Polygon poly = BuildContext.VisualPolygons[i];
    //
    //                 if (poly.UniqueIndex == uniquePolygonIndex && !poly.ExcludeFromFinal)
    //                 {
    //                     matchedPolygons.Add(poly);
    //                 }
    //             }
    //
    //             return matchedPolygons.ToArray();
    //         }
    //     }
    //
    //     
    //
    //     
    //
    //     
    //
    //     public GameObject CreateCompoundBrush<T>(Vector3 localPosition, Vector3 localSize = default(Vector3), Quaternion localRotation = default(Quaternion), Material material = null, CSGMode csgMode = CSGMode.Add, string brushName = null) where T : CompoundBrush
    //     {
    //         return CreateCompoundBrush(typeof(T), localPosition, localSize, localRotation, material, csgMode, brushName);
    //     }
    //
    //     public GameObject CreateCompoundBrush(Type compoundBrushType, Vector3 localPosition, Vector3 localSize = default(Vector3), Quaternion localRotation = default(Quaternion), Material material = null, CSGMode csgMode = CSGMode.Add, string brushName = null)
    //     {
    //         // Make sure we're actually being asked to create a compound brush
    //         if (!typeof(CompoundBrush).IsAssignableFrom(compoundBrushType))
    //         {
    //             throw new ArgumentException("Specified type must be derived from CompoundBrush");
    //         }
    //
    //         GameObject brushObject;
    //         if (!string.IsNullOrEmpty(brushName))
    //         {
    //             brushObject = new GameObject(brushName);
    //         }
    //         else
    //         {
    //             brushObject = new GameObject("");
    //         }
    //
    //         brushObject.transform.localScale = this.transform.lossyScale;
    //         brushObject.transform.parent = this.transform;
    //         brushObject.transform.localPosition = localPosition;
    //         if (localRotation != default(Quaternion))
    //         {
    //             brushObject.transform.localRotation = localRotation;
    //         }
    //         CompoundBrush compoundBrush = (CompoundBrush)brushObject.AddComponent(compoundBrushType);
    //         compoundBrush.Mode = csgMode;
    //         compoundBrush.Invalidate(true);
    //         //			if(localSize != default(Vector3)
    //         //				&& localSize != new Vector3(2,2,2))
    //         //			{
    //         //				BrushUtility.Resize(compoundBrush, localSize);
    //         //			}
    //
    //         if (material != null)
    //         {
    //             //				SurfaceUtility.SetAllPolygonsMaterials(compoundBrush, material);
    //         }
    //
    //         return brushObject;
    //     }
    //
    //     /// <summary>
    //     /// Create a brush at the origin using a specified set of polygons
    //     /// </summary>
    //     /// <returns>The custom brush game object.</returns>
    //     /// <param name="polygons">Polygons.</param>
    //     public GameObject CreateCustomBrush(Polygon[] polygons)
    //     {
    //         GameObject brushObject = new GameObject("");
    //         brushObject.transform.parent = this.transform;
    //         PrimitiveBrush primitiveBrush = brushObject.AddComponent<PrimitiveBrush>();
    //         primitiveBrush.SetPolygons(polygons, true);
    //
    //         return brushObject;
    //     }
    //
    //     public Polygon GetSourcePolygon(int uniqueIndex)
    //     {
    //         for (int i = 0; i < brushes.Count; i++)
    //         {
    //             if (brushes[i] != null)
    //             {
    //                 Polygon[] polygons = brushes[i].GetPolygons();
    //                 for (int j = 0; j < polygons.Length; j++)
    //                 {
    //                     if (polygons[j].UniqueIndex == uniqueIndex)
    //                     {
    //                         return polygons[j];
    //                     }
    //                 }
    //             }
    //         }
    //
    //         // None found
    //         return null;
    //     }
    //
    //     public Transform GetMeshGroupTransform()
    //     {
    //         Transform meshGroup = transform.Find("MeshGroup");
    //         return meshGroup;
    //     }
    //
    //     public void RefreshMeshGroup()
    //     {
    //         // For some reason mesh colliders don't update when you change the mesh, you have to flush them by
    //         // either setting the mesh null and resetting it, or turning the object off and on again
    //         Transform meshGroup = GetMeshGroupTransform();
    //
    //         if (meshGroup != null && meshGroup.gameObject.activeInHierarchy)
    //         {
    //             meshGroup.gameObject.SetActive(false);
    //             meshGroup.gameObject.SetActive(true);
    //         }
    //     }
    //
    //     public virtual void OnBuildProgressChanged(float progress)
    //     {
    //     }
    //
    //     public virtual void OnFinalizeVisualMesh(GameObject newGameObject, Mesh mesh)
    //     {
    //     }
    //
    //     public void NotifyPolygonsRemoved()
    //     {
    //         polygonsRemoved = true;
    //     }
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