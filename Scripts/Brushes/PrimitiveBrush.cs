#if UNITY_EDITOR || RUNTIME_CSG

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SabreCSG.Modifiers;
using UnityEditor;
using UnityEngine;
using UnityEngine.Serialization;
using Object = System.Object;

namespace Sabresaurus.SabreCSG
{
    public enum PrimitiveBrushType
    {
        Cube,
        Sphere,
        Cylinder,
        Prism,
        Custom,
        IcoSphere,
        Cone,
        Capsule
    };

    /// <summary>
    /// A simple brush that represents a single convex shape.
    /// </summary>
    [ExecuteInEditMode]
    public class PrimitiveBrush : Brush
    {
        [FormerlySerializedAs("polygons")] [SerializeField]
        public Polygon[] sourcePolygons;

        /// <summary>
        /// The prism side count.
        /// </summary>
        [SerializeField, HideInInspector]
        private int prismSideCount = 6;

        /// <summary>
        /// Gets or sets the prism side count.
        /// </summary>
        /// <value>The prism side count.</value>
        public int PrismSideCount { get { return prismSideCount; } set { prismSideCount = value; } }

        /// <summary>
        /// The cylinder side count.
        /// </summary>
        [SerializeField, HideInInspector]
        private int cylinderSideCount = 20;

        /// <summary>
        /// Gets or sets the cylinder side count.
        /// </summary>
        /// <value>The cylinder side count.</value>
        public int CylinderSideCount { get { return cylinderSideCount; } set { cylinderSideCount = value; } }

        /// <summary>
        /// The cone side count.
        /// </summary>
        [SerializeField, HideInInspector]
        private int coneSideCount = 20;

        /// <summary>
        /// Gets or sets the cone side count.
        /// </summary>
        /// <value>The cone side count.</value>
        public int ConeSideCount { get { return coneSideCount; } set { coneSideCount = value; } }

        /// <summary>
        /// The capsule side count.
        /// </summary>
        [SerializeField, HideInInspector]
        private int capsuleSideCount = 12;

        /// <summary>
        /// Gets or sets the capsule side count.
        /// </summary>
        /// <value>The capsule side count.</value>
        public int CapsuleSideCount { get { return capsuleSideCount; } set { capsuleSideCount = value; } }

        /// <summary>
        /// The capsule height.
        /// </summary>
        [SerializeField, HideInInspector]
        private float capsuleHeight = 2.0f;

        /// <summary>
        /// Gets or sets the capsule height.
        /// </summary>
        /// <value>The capsule height.</value>
        public float CapsuleHeight { get { return capsuleHeight; } set { capsuleHeight = value; } }

        /// <summary>
        /// The sphere side count.
        /// </summary>
        [SerializeField, HideInInspector]
        private int sphereSideCount = 6;

        /// <summary>
        /// Gets or sets the sphere side count.
        /// </summary>
        /// <value>The sphere side count.</value>
        public int SphereSideCount { get => sphereSideCount;
            set => sphereSideCount = value;
        }

        /// <summary>
        /// The icon sphere iteration count.
        /// </summary>
        [SerializeField, HideInInspector]
        private int icoSphereIterationCount = 1;

        /// <summary>
        /// Gets or sets the icon sphere iteration count.
        /// </summary>
        /// <value>The icon sphere iteration count.</value>
        public int IcoSphereIterationCount { get { return icoSphereIterationCount; } set { icoSphereIterationCount = value; } }

        [SerializeField, HideInInspector]
        private PrimitiveBrushType brushType = PrimitiveBrushType.Cube;

        // [SerializeField, HideInInspector]
        // private BrushOrder cachedBrushOrder = null;

        [SerializeField]
        private BrushBase brushController = null;

        private int cachedInstanceID = 0;
        
        [SerializeField]
        private WorldTransformData cachedWorldTransform;

        [SerializeField]
        private int objectVersionSerialized;

        private int objectVersionUnserialized;

        [SerializeReference]
        public BrushShape shape;
        
        public PrimitiveBrushType BrushType
        {
            get
            {
                return brushType;
            }
            set
            {
                brushType = value;
            }
        }

        public BrushBase BrushController
        {
            get
            {
                // If this brush is being controlled by something else, return the controller
                return brushController;
            }
        }

        public bool IsReadOnly
        {
            get
            {
                // If this brush is being controlled by something else, it's read only
                return (brushController != null);
            }
        }

        /// <summary>
        /// Gets the beautiful name of the brush used in auto-generation of the hierarchy name.
        /// </summary>
        /// <value>The beautiful name of the brush.</value>
        public override string prettyName
        {
            get
            {
                if (volume)
                {
                    // give volumes a nice name, where "MyTriggerVolume" becomes "My Trigger Volume"
                    return Regex.Replace(volume.GetType().Name, "([a-z])([A-Z])", "$1 $2");
                }

                switch (brushType)
                {
                    case PrimitiveBrushType.Cube:
                        return "Cube Brush";

                    case PrimitiveBrushType.Sphere:
                        return "Sphere Brush";

                    case PrimitiveBrushType.Cylinder:
                        return "Cylinder Brush";

                    case PrimitiveBrushType.Prism:
                        return "Prism Brush";

                    case PrimitiveBrushType.Custom:
                        return "Custom Brush";

                    case PrimitiveBrushType.IcoSphere:
                        return "Icosphere Brush";

                    case PrimitiveBrushType.Cone:
                        return "Cone Brush";

                    case PrimitiveBrushType.Capsule:
                        return "Capsule Brush";

                    default:
                        return base.prettyName;
                }
            }
        }

        
        
        
        private List<Polygon> generatedPolygonsCache = new List<Polygon>();

        /// <summary>
        /// Create a brush at the origin using a specified set of polygons
        /// </summary>
        /// <returns>The custom brush game object.</returns>
        /// <param name="polygons">Polygons.</param>
        public static GameObject CreateCustomBrush(CSGModel csgModel, Polygon[] polygons)
        {
            GameObject brushObject = new GameObject("");
            brushObject.transform.parent = csgModel.transform;
            PrimitiveBrush primitiveBrush = brushObject.AddComponent<PrimitiveBrush>();
            primitiveBrush.SetPolygons(polygons, true);
        
            return brushObject;
        }
        
        // basic idea is, after all the splits if a polygon is behind all, then
        // it is definitely inside the brush
        // todo: decide what to do with subtractive brushes. Enough procrastination of implementation.
        // this seems fast enough, optimization is not much of a problem here per se.
        public override List<Polygon> Build(out bool changed)
        {
            changed = false;
            // maybe directly override builtPolygons, or make this a field to not
            // create GC pressure.
            List<Polygon> generatedPolygons = new List<Polygon>();
            if (!isActiveAndEnabled)
                DestroyBuiltMesh();

            foreach (BrushCache cache in caches)
                if (cache.shouldBuildVisual)
                    changed = true;

            if (!changed)
            {
                return generatedPolygonsCache;
            }

            foreach (BrushCache cache in caches)
            {
                if (!cache.shouldBuildVisual) {
                    generatedPolygons.AddRange(cache.builtVisualPolygons);
                    continue; 
                }
                
                
			    foreach (var sourcePolygon in cache.Polygons)
                    generatedPolygons.Add(sourcePolygon.DeepCopy());
                // Idk if this allocates memory, and if there is a way to do the same without
			    HashSet<Polygon> polygonsToRemove = new HashSet<Polygon>();
                
			    
			    foreach (var intersectingCache in cache.IntersectingVisualBrushCaches)
			    {
				    // CrossMatch<Polygon, Polygon> intersectors = new CrossMatch<Polygon, Polygon>(intersectingCache.Polygons, builtPolygons);

                    int splitCount = 0;
                    
				    if (intersectingCache.Mode == CSGMode.Subtract && intersectingCache.index < cache.index)
					    continue;

				    // subtractive brush should always start from source polygons... maybe?
				    // intersecting two brushes remove all faces in subtractive brushes.
				    for (int i=0; i < generatedPolygons.Count; i++)
				    {
                        if (splitCount++ > 60480)
                        {
                            Debug.LogError("Reached split limit", this);
                            break;
                        }
					    Polygon polygon = generatedPolygons[i];
                        
					    foreach (var intersectingPolygon in intersectingCache.Polygons)
                        {
                            if (splitCount++ > 60480)
                            {
                                Debug.LogError("Reached split limit", this);
                                break;
                            }
                            
                            Polygon.PolygonPlaneRelation test =
                                Polygon.TestPolygonAgainstPlane(
                                    intersectingPolygon, polygon.Plane, false);

                            // hole in coplanar faces place
                            if (test == Polygon.PolygonPlaneRelation.Coplanar)
                            {
                                if (Vector3.Distance(polygon.Plane.normal, intersectingPolygon.Plane.normal) < MathHelper.EPSILON_3)
                                    if (intersectingCache.index < cache.index)
                                        continue;

                                if (!Polygon.SplitByCoplanar(polygon, intersectingPolygon, out Polygon inside,
                                        out List<Polygon> outside))
                                    continue;
                                
                                if (outside.Count > 0)
                                    generatedPolygons.AddRange(outside);
                                generatedPolygons.RemoveAt(i);
                                i--;
                                break;
                            }
                            
                            if (test != Polygon.PolygonPlaneRelation.Spanning || !Polygon.Hitting(intersectingPolygon, polygon, 0.001f))
                                continue;
					    
                            if (!Polygon.SplitByPlane(polygon, 
                                    out Polygon front, 
                                    out Polygon back, 
                                    out _, out _,
                                    intersectingPolygon.Plane))
                                continue;

                            if (front.Vertices.Length < 3) {
                                // polygonsToRemove.Add(polygon);
                                continue;
                            }
                            if (back.Vertices.Length < 3)
                                continue;
					    
                            generatedPolygons.Add(front);
                            generatedPolygons[i] = back;
					    
                            polygonsToRemove.Remove(polygon);
                            polygonsToRemove.Add(back);	
                            i--;
                            break;
                        }
				    }

				    if (cache.Mode == CSGMode.Add)
				    {
					    for (int i=generatedPolygons.Count-1; i>=0; i--)
					    {
						    Polygon polygon = generatedPolygons[i];
						    if (polygonsToRemove.Contains(polygon))
							    generatedPolygons.RemoveAt(i);
					    }
					    polygonsToRemove.Clear();
				    }
			    }
			    
			    if (cache.Mode == CSGMode.Subtract) {
				    for (int i=generatedPolygons.Count-1; i>=0; i--)
				    {
					    Polygon polygon = generatedPolygons[i];
					    if (!polygonsToRemove.Contains(polygon))
						    generatedPolygons.RemoveAt(i);
					    else
						    generatedPolygons[i].Flip();
				    }
				    polygonsToRemove.Clear();
			    }
                
                
                // CSGFactory.buildContext.SetVisualMapping(this, generatedPolygons);
                cache.SetVisualBuiltPolygons(generatedPolygons);
                cache.SetBuilt();
                cache.shouldBuildVisual = false;
                changed = true;
            }
            if (!changed) return generatedPolygonsCache;
            
            
            
            if (parent.buildSettings.SubdivideVisualMesh)
            {
                generatedPolygons = CSGFactory.GridSubdivide(generatedPolygons,
                    transform,
                    parent.buildSettings.SubdivisionCellSize); 
            }
            generatedPolygonsCache = generatedPolygons;
            return ApplyModifiers(generatedPolygons);
        }

        public override GameObject BuildCollision()
        {
            if (builtCollider != null)
            {
                MeshCollider[] oldColliders = builtCollider.GetComponents<MeshCollider>();
                if (oldColliders != null)
                    foreach (MeshCollider oldCollider in oldColliders)
                        Destroy(oldCollider);
                Destroy(builtCollider);
                builtCollider = null;
            }
            GameObject result = new GameObject();
            result.layer = gameObject.layer;
            result.tag = gameObject.tag;
            
            List<Vector3[]> pointClouds = new List<Vector3[]>();
            foreach (var source in shape.GetCollisionVertices(this))
            {
                Vector3[] lastDivision = null;
                foreach (var intersectingBrush in brushCache.IntersectingVisualBrushes)
                {
                    if (intersectingBrush.Mode != CSGMode.Subtract) continue;
                    if (intersectingBrush.BrushCache.index < brushCache.index) continue;
                    foreach (var intersectingPolygon in intersectingBrush.GetPolygons())
                    {
                        if ((lastDivision ?? source).SplitPointCloud(intersectingPolygon.Plane, out var front, out var back))
                        {
                            pointClouds.Add(front);
                            lastDivision = back;
                        }
                    }
                    lastDivision = null;
                }
            }

            foreach (var cloud in pointClouds)
            {
                MeshCollider newCollider = result.AddComponent<MeshCollider>();
                newCollider.sharedMesh = MeshFromCloud(cloud);
                newCollider.convex = true;
            }

            builtCollider = result.transform;
            return result;
        }
        
        // todo: replace this
        static Mesh MeshFromCloud(Vector3[] pts)
        {
            var tris = new List<int>();
            for (int i = 1; i < pts.Length - 1; i++) { tris.Add(0); tris.Add(i); tris.Add(i + 1); }  // junk fan
            var mesh = new Mesh { name = "CollisionPiece", vertices = pts };
            mesh.SetTriangles(tris, 0);
            return mesh;
        }
        
        
        /// <summary>
        /// Creates a brush under the CSG Model with the specified attributes. Todo: carry to Brush class
        /// </summary>
        /// <returns>The created game object.</returns>
        /// <param name="brushType">Brush type.</param>
        /// <param name="localPosition">Local position of the brush's transform</param>
        /// <param name="localSize">Local bounds size of the brush (Optional, defaults to 2,2,2).</param>
        /// <param name="localRotation">Local rotation of the brush (Optional, defaults to identity quaternion).</param>
        /// <param name="material">Material to apply to all faces, (Optional, defaults to null for default material).</param>
        /// <param name="csgMode">Whether the brush is additive or subtractive (Optional, defaults to additive).</param>
        /// <param name="brushName">Name for the game object (Optional, defaults to "AppliedBrush").</param>
        public static GameObject Create(CSGModel csgModel, PrimitiveBrushType brushType, Vector3 localPosition, Vector3 localSize = default(Vector3), Quaternion localRotation = default(Quaternion), Material material = null, CSGMode csgMode = CSGMode.Add, string brushName = null)
        {
            GameObject brushObject;
            if (!string.IsNullOrEmpty(brushName))
            {
                brushObject = new GameObject(brushName);
            }
            else
            {
                brushObject = new GameObject("");
            }

            brushObject.transform.localScale = csgModel.transform.lossyScale;
            brushObject.transform.parent = csgModel.transform;
            brushObject.transform.localPosition = localPosition;
            if (localRotation != default(Quaternion))
            {
                brushObject.transform.localRotation = localRotation;
            }
            PrimitiveBrush primitiveBrush = brushObject.AddComponent<PrimitiveBrush>();
            primitiveBrush.BrushType = brushType;
            primitiveBrush.Mode = csgMode;
            primitiveBrush.ResetPolygons();

            if (localSize != default(Vector3)
                && localSize != new Vector3(2, 2, 2))
            {
                BrushUtility.Resize(primitiveBrush, localSize);
            }
            else
            {
                // Resize automatically invalidates a brush with changed polygons set, if no resize took place we still need to make sure it happens
                primitiveBrush.Invalidate(true);
            }

            if (material != null)
            {
                SurfaceUtility.SetAllPolygonsMaterials(primitiveBrush, material);
            }

            return brushObject;
        }
        
        public void SetBrushController(BrushBase brushController)
        {
            this.brushController = brushController;
        }

        /// <summary>
        /// Provide new polygons for the brush
        /// </summary>
        /// <param name="polygons">New polygons.</param>
        /// <param name="breakTypeRelation">If the brush type has changed set this to <c>true</c>. For example if you change a cuboid into a wedge, the brush type should no longer be Cube. See BreakTypeRelation() for more details</param>
        public void SetPolygons(Polygon[] polygons, bool breakTypeRelation = true)
        {
            this.sourcePolygons = polygons;

            Invalidate(true);

            if (breakTypeRelation)
            {
                BreakTypeRelation();
            }
        }

        /// <summary>
        /// Brushes retain knowledge of what they were made from, so it's easy to adjust the side count on a prism for example, while retaining some of its transform information. If you start cutting away at a prism using the clip tool for instance, it should stop tracking it as following the initial form. This method allows you to tell the brush it is no longer tracking a base form.
        /// </summary>
        public void BreakTypeRelation()
        {
            brushType = PrimitiveBrushType.Custom;
        }

#if UNITY_EDITOR

        [UnityEditor.Callbacks.DidReloadScripts]
        private static void OnReloadedScripts()
        {
            PrimitiveBrush[] brushes = FindObjectsOfType<PrimitiveBrush>();

            for (int i = 0; i < brushes.Length; i++)
            {
                brushes[i].UpdateVisibility();
            }
        }

#endif

        private void Start()
        {
            cachedWorldTransform = new WorldTransformData(transform);
            EnsureWellFormed();

            Invalidate(false);

            if (brushCache == null || brushCache.Polygons == null || brushCache.Polygons.Length == 0)
            {
                RecachePolygons(true);
            }

#if UNITY_EDITOR
#if UNITY_5_5_OR_NEWER
            // Unity 5.5 introduces a second possible selection highlight state, so the hiding API has changed
            UnityEditor.EditorUtility.SetSelectedRenderState(GetComponent<Renderer>(), UnityEditor.EditorSelectedRenderState.Hidden);
#else
            // Pre Unity 5.5 the only selection highlight was a wireframe
            UnityEditor.EditorUtility.SetSelectedWireframeHidden(GetComponent<Renderer>(), true);
#endif
#endif

            objectVersionUnserialized = objectVersionSerialized;
        }

        /// <summary>
        /// Reset the polygons to those specified in the brush type. For example if the brush type is a cube, the polygons are reset to a cube.
        /// </summary>
        public void ResetPolygons()
        {
            if (brushType == PrimitiveBrushType.Cube)
            {
                sourcePolygons = BrushFactory.GenerateCube();
            }
            else if (brushType == PrimitiveBrushType.Cylinder)
            {
                if (cylinderSideCount < 3)
                {
                    cylinderSideCount = 3;
                }
                sourcePolygons = BrushFactory.GenerateCylinder(cylinderSideCount);
            }
            else if (brushType == PrimitiveBrushType.Sphere)
            {
                if (sphereSideCount < 3)
                {
                    sphereSideCount = 3;
                }
                // Lateral only goes halfway around the sphere (180 deg), longitudinal goes all the way (360 deg)
                sourcePolygons = BrushFactory.GeneratePolarSphere(sphereSideCount, sphereSideCount * 2);
            }
            else if (brushType == PrimitiveBrushType.IcoSphere)
            {
                if (icoSphereIterationCount < 0)
                {
                    icoSphereIterationCount = 0;
                }
                else if (icoSphereIterationCount > 2)
                {
                    icoSphereIterationCount = 2;
                }

                sourcePolygons = BrushFactory.GenerateIcoSphere(icoSphereIterationCount);
            }
            else if (brushType == PrimitiveBrushType.Prism)
            {
                if (prismSideCount < 3)
                {
                    prismSideCount = 3;
                }
                sourcePolygons = BrushFactory.GeneratePrism(prismSideCount);
            }
            else if (brushType == PrimitiveBrushType.Cone)
            {
                if (coneSideCount < 3)
                {
                    coneSideCount = 3;
                }
                sourcePolygons = BrushFactory.GenerateCone(coneSideCount);
            }
            else if (brushType == PrimitiveBrushType.Capsule)
            {
                if (capsuleHeight < 0.001f)
                {
                    capsuleHeight = 0.001f;
                }
                if (capsuleSideCount < 3)
                {
                    capsuleSideCount = 3;
                }
                sourcePolygons = BrushFactory.GenerateCapsule(capsuleHeight, 0.5f, capsuleSideCount);
            }
            else if (brushType == Sabresaurus.SabreCSG.PrimitiveBrushType.Custom)
            {
                // Do nothing
                Debug.LogError("PrimitiveBrushType.Custom is not a valid type for new brush creation");
            }
            else
            {
                throw new NotImplementedException();
            }
        }

        private void DrawPolygons(Color color, params Polygon[] polygons)
        {
            GL.Begin(GL.TRIANGLES);
            color.a = 0.7f;
            GL.Color(color);

            for (int j = 0; j < polygons.Length; j++)
            {
                Polygon polygon = polygons[j];
                Vector3 position1 = polygon.Vertices[0].Position;

                for (int i = 1; i < polygon.Vertices.Length - 1; i++)
                {
                    GL.Vertex(transform.TransformPoint(position1));
                    GL.Vertex(transform.TransformPoint(polygon.Vertices[i].Position));
                    GL.Vertex(transform.TransformPoint(polygon.Vertices[i + 1].Position));
                }
            }
            GL.End();
        }

#if UNITY_EDITOR

        public void OnRepaint(UnityEditor.SceneView sceneView, Event e)
        {
            // Selected brush green outline
            if (!isBrushConvex)
            {
                SabreCSGResources.GetSelectedBrushMaterial().SetPass(0);
                DrawPolygons(Color.red, sourcePolygons);
            }
        }

#endif

        public override Polygon[] GenerateTransformedPolygons()
        {
            Polygon[] polygonsCopy = sourcePolygons.DeepCopy<Polygon>();

            Vector3 center = transform.position;
            Quaternion rotation = transform.rotation;
            Vector3 scale = transform.lossyScale;

            for (int i = 0; i < sourcePolygons.Length; i++)
            {
                for (int j = 0; j < sourcePolygons[i].Vertices.Length; j++)
                {
                    polygonsCopy[i].Vertices[j].Position = rotation * polygonsCopy[i].Vertices[j].Position.Multiply(scale) + center;
                    polygonsCopy[i].Vertices[j].Normal = rotation * polygonsCopy[i].Vertices[j].Normal;
                }

                // Just updated a load of vertex positions, so make sure the cached plane is updated
                polygonsCopy[i].CalculatePlane();
            }

            return polygonsCopy;
        }

        public override void RecalculateBrushCache()
        {
            RecachePolygons(true);

            RecalculateIntersections();
        }

        public override void RecachePolygons(bool markUnbuilt)
        {
            if (brushCache == null)
            {
                brushCache = new BrushCache();
            }
            Polygon[] cachedTransformedPolygons = GenerateTransformedPolygons();
            Bounds cachedTransformedBounds = GetBoundsTransformed();
            brushCache.Set(mode, cachedTransformedPolygons, cachedTransformedBounds, markUnbuilt);
        }

        public override void RecalculateIntersections()
        {
            // CSGModelBase csgModel = GetCSGModel();
            if (parent != null)
            {
                List<Brush> brushes = parent.GetBrushes();

                // Tracked brushes at edit time can be added in any order, so sort them
                // IComparer<Brush> comparer = new BrushOrderComparer();
                for (int i = 0; i < brushes.Count; i++)
                {
                    if (brushes[i] == null)
                    {
                        brushes.RemoveAt(i);
                        i--;
                    }
                }

                // for (int i = 0; i < brushes.Count; i++)
                // {
                //     brushes[i].UpdateCachedBrushOrder();
                // }

                // brushes.Sort(comparer);

                RecalculateIntersections(brushes, true);
            }
        }

        public override void RecalculateIntersections(List<Brush> brushes, bool isRootChange)
        {
            // if (skip) return;
            // Debug.Log("recalculating intersections for primitive brush", this);
            
            List<Brush> previousVisualIntersections = brushCache.IntersectingVisualBrushes;

            List<Brush> intersectingVisualBrushes = CalculateIntersectingBrushes(this, brushes);

            brushCache.SetIntersection(intersectingVisualBrushes);

            if (isRootChange)
            {
                // Brushes that are either newly intersecting or no longer intersecting, they need to recalculate their
                // intersections, but also rebuild
                List<Brush> brushesToRecalcAndRebuild = new List<Brush>();

                // Brushes that are still intersecting, these should recalculate their intersections any way in case
                // sibling order has changed to make sure their intersection order is still correct
                List<Brush> brushesToRecalculateOnly = new List<Brush>();

                // Brushes that are either new or existing intersections
                for (int i = 0; i < intersectingVisualBrushes.Count; i++)
                {
                    if (intersectingVisualBrushes[i] != null)
                    {
                        if (!previousVisualIntersections.Contains(intersectingVisualBrushes[i]))
                        {
                            // It's a newly intersecting brush
                            if (!brushesToRecalcAndRebuild.Contains(intersectingVisualBrushes[i]))
                            {
                                brushesToRecalcAndRebuild.Add(intersectingVisualBrushes[i]);
                            }
                        }
                        else
                        {
                            // Intersection was already present
                            if (!brushesToRecalculateOnly.Contains(intersectingVisualBrushes[i]))
                            {
                                brushesToRecalculateOnly.Add(intersectingVisualBrushes[i]);
                            }
                        }
                    }
                }

                // Find any brushes that no longer intersect
                for (int i = 0; i < previousVisualIntersections.Count; i++)
                {
                    if (previousVisualIntersections[i] != null && !intersectingVisualBrushes.Contains(previousVisualIntersections[i]))
                    {
                        if (!brushesToRecalcAndRebuild.Contains(previousVisualIntersections[i]))
                        {
                            brushesToRecalcAndRebuild.Add(previousVisualIntersections[i]);
                        }
                    }
                }

                // Notify brushes that are either newly intersecting or no longer intersecting that they need to recalculate and rebuild
                for (int i = 0; i < brushesToRecalcAndRebuild.Count; i++)
                {
                    // Brush intersection has changed
                    brushesToRecalcAndRebuild[i].RecalculateIntersections(brushes, false);
                    // Brush needs to be built
                    brushesToRecalcAndRebuild[i].BrushCache.SetUnbuilt();
                }

                // Brushes that remain intersecting should recalc their intersection lists just in case sibling order has changed
                for (int i = 0; i < brushesToRecalculateOnly.Count; i++)
                {
                    // Brush intersection has changed
                    brushesToRecalculateOnly[i].RecalculateIntersections(brushes, false);
                }
            }
        }

        // Fired by the CSG Model
        public override void OnUndoRedoPerformed()
        {
            if (objectVersionSerialized != objectVersionUnserialized)
            {
                Invalidate(true);
            }
        }

        private void EnsureWellFormed()
        {
            if (sourcePolygons == null || sourcePolygons.Length == 0)
            {
                // Reset custom brushes back to a cube
                if (brushType == PrimitiveBrushType.Custom)
                {
                    brushType = PrimitiveBrushType.Cube;
                }

                ResetPolygons();
            }
        }

        //        public void OnDrawGizmosSelected()
        //        {
        //            // Ensure Edit Mode is on
        //            GetCSGModel().EditMode = true;
        //        }
        //
        //        public void OnDrawGizmos()
        //        {
        //            EnsureWellFormed();
        //
        //            //			Gizmos.color = Color.green;
        //            //			for (int i = 0; i < PolygonFactory.hackyDisplay1.Count; i++)
        //            //			{
        //            //				Gizmos.DrawSphere(PolygonFactory.hackyDisplay1[i], 0.2f);
        //            //			}
        //            //
        //            //			Gizmos.color = Color.red;
        //            //			for (int i = 0; i < PolygonFactory.hackyDisplay2.Count; i++)
        //            //			{
        //            //				Gizmos.DrawSphere(PolygonFactory.hackyDisplay2[i], 0.2f);
        //            //			}
        //        }

        private void OnDisable()
        {
            // OnDisable is called on recompilation, so make sure we only process when needed
            if (this.enabled == false || (gameObject.activeInHierarchy == false && transform.root.gameObject.activeInHierarchy == true))
            {
                // Copy the intersections list since the source list will change as we call recalculate on other brushes
                List<Brush> intersectingVisualBrushes = new List<Brush>(brushCache.IntersectingVisualBrushes);

                for (int i = 0; i < intersectingVisualBrushes.Count; i++)
                {
                    if (intersectingVisualBrushes[i] != null)
                    {
                        // intersectingVisualBrushes[i].RecalculateIntersections();
                        intersectingVisualBrushes[i].RemoveIntersection(this);
                        intersectingVisualBrushes[i].BrushCache.SetUnbuilt();
                    }
                }
            }
        }

        private void OnEnable()
        {
            RecalculateIntersections();
            Invalidate(true);
        }

        // protected override void Update()
        // {
        //     base.Update();
        //
        //     if (!tracked)
        //     {
        //         UpdateTracking();
        //     }
        //
        //     // If the transform has changed, needs rebuild
        //     if (cachedWorldTransform.SetFromTransform(transform))
        //     {
        //         Invalidate(true);
        //     }
        // }

        /// <summary>
        /// Tells the brush it has changed
        /// </summary>
        /// <param name="polygonsChanged">If set to <c>true</c> polygons will be recached.</param>
        public override void Invalidate(bool polygonsChanged)
        {
            if (!gameObject.activeInHierarchy)
            {
                return;
            }

            // previous versions of sabrecsg used to use mesh colliders for ray collision, but that's no longer the case so we clean them up.
            MeshCollider[] meshColliders = GetComponents<MeshCollider>();
            if (meshColliders.Length > 0)
                for (int i = 0; i < meshColliders.Length; i++)
                    DestroyImmediate(meshColliders[i]);

            // Make sure there is a mesh filter on this object
            MeshFilter meshFilter = gameObject.AddOrGetComponent<MeshFilter>();
            MeshRenderer meshRenderer = gameObject.AddOrGetComponent<MeshRenderer>();

            bool requireRegen = false;

            // If the cached ID hasn't been set or we mismatch
            if (cachedInstanceID == 0
                || gameObject.GetInstanceID() != cachedInstanceID)
            {
                requireRegen = true;
                cachedInstanceID = gameObject.GetInstanceID();
            }

            Mesh renderMesh = meshFilter.sharedMesh;

            if (requireRegen)
            {
                renderMesh = new Mesh();
            }

            if (sourcePolygons != null)
            {
                // generate a mesh preview for the transparent brushes.
                // we also displace the triangles along the normals slightly so we can overlay built geometry
                // with semi-transparent geometry and avoid depth fighting.
                BrushFactory.GenerateMeshFromPolygonsFast(sourcePolygons, ref renderMesh, mode == CSGMode.Add ? 0.001f : -0.001f);
            }

            if (mode == CSGMode.Subtract)
            {
                MeshHelper.Invert(ref renderMesh);
            }

            meshFilter.sharedMesh = renderMesh;

            meshRenderer.receiveShadows = false;
            meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            meshFilter.hideFlags = HideFlags.NotEditable;// | HideFlags.HideInInspector;
            meshRenderer.hideFlags = HideFlags.NotEditable;// | HideFlags.HideInInspector;

#if UNITY_EDITOR
            Material material;
            if (this.mode == CSGMode.Volume)
            {
                material = Volume ? Volume.BrushPreviewMaterial : SabreCSGResources.GetVolumeMaterial();
            }
            else if (!IsVisible)
            {
                material = SabreCSGResources.GetCollisionMaterial();
            }
            else if (this.mode == CSGMode.NoCSG)
            {
                material = SabreCSGResources.GetNoCSGMaterial();
            }
            else
            {
                if (this.mode == CSGMode.Add)
                {
                    material = SabreCSGResources.GetAddMaterial();
                }
                else
                {
                    material = SabreCSGResources.GetSubtractMaterial();
                }
            }
            if (meshRenderer.sharedMaterial != material)
            {
                meshRenderer.sharedMaterial = material;
            }
#endif
            //			isBrushConvex = GeometryHelper.IsBrushConvex(polygons);

            if (polygonsChanged)
            {
                RecalculateBrushCache();
            }

            UpdateVisibility();

            objectVersionSerialized++;
            objectVersionUnserialized = objectVersionSerialized;

            if (cachedWorldTransform == null)
            {
                cachedWorldTransform = new WorldTransformData(transform);
            }
            cachedWorldTransform.SetFromTransform(transform);
        }

        public override void UpdateVisibility()
        {
            // Display brush if the CSG Model says to or if the brush isn't under a CSG Model
            // CSGModel csgModel = GetCSGModel();
            bool isVisible = false;
            if (parent == null || parent.AreBrushesVisible)
            {
                isVisible = true;
            }
            MeshRenderer meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer != null)
            {
#if UNITY_EDITOR
                meshRenderer.enabled = mode == CSGMode.Volume || isVisible;
#else
                meshRenderer.enabled = isVisible;
#endif
            }
        }

        //		public Polygon GetPolygonFromTriangle(int triangleIndex)
        //        {
        //            int polygonIndex = polygonIndices[triangleIndex];
        //            return polygons[polygonIndex];
        //        }

        public override Bounds GetBounds()
        {
            if (sourcePolygons != null && sourcePolygons.Length > 0)
            {
                Bounds bounds = new Bounds(sourcePolygons[0].Vertices[0].Position, Vector3.zero);

                for (int i = 0; i < sourcePolygons.Length; i++)
                {
                    for (int j = 0; j < sourcePolygons[i].Vertices.Length; j++)
                    {
                        bounds.Encapsulate(sourcePolygons[i].Vertices[j].Position);
                    }
                }
                return bounds;
            }
            else
            {
                return new Bounds(Vector3.zero, Vector3.zero);
            }
        }

        public override void SetBounds(Bounds newBounds)
        {
            throw new NotImplementedException();
        }

        public override Bounds GetBoundsTransformed()
        {
            if (sourcePolygons.Length > 0)
            {
                Bounds bounds = new Bounds(transform.TransformPoint(sourcePolygons[0].Vertices[0].Position), Vector3.zero);

                for (int i = 0; i < sourcePolygons.Length; i++)
                {
                    for (int j = 0; j < sourcePolygons[i].Vertices.Length; j++)
                    {
                        bounds.Encapsulate(transform.TransformPoint(sourcePolygons[i].Vertices[j].Position));
                    }
                }
                return bounds;
            }
            else
            {
                return new Bounds(Vector3.zero, Vector3.zero);
            }
        }

        public override Bounds GetBoundsLocalTo(Transform otherTransform)
        {
            if (sourcePolygons.Length > 0)
            {
                Bounds bounds = new Bounds(otherTransform.InverseTransformPoint(transform.TransformPoint(sourcePolygons[0].Vertices[0].Position)), Vector3.zero);

                for (int i = 0; i < sourcePolygons.Length; i++)
                {
                    for (int j = 0; j < sourcePolygons[i].Vertices.Length; j++)
                    {
                        bounds.Encapsulate(otherTransform.InverseTransformPoint(transform.TransformPoint(sourcePolygons[i].Vertices[j].Position)));
                    }
                }
                return bounds;
            }
            else
            {
                return new Bounds(Vector3.zero, Vector3.zero);
            }
        }

        public float CalculateExtentsInAxis(Vector3 worldAxis)
        {
            // Transform the world axis direction to local
            Vector3 localAxis = transform.InverseTransformDirection(worldAxis);

            float minDot = Vector3.Dot(sourcePolygons[0].Vertices[0].Position, localAxis);
            float maxDot = minDot;

            for (int i = 0; i < sourcePolygons.Length; i++)
            {
                for (int j = 0; j < sourcePolygons[i].Vertices.Length; j++)
                {
                    float dot = Vector3.Dot(sourcePolygons[i].Vertices[j].Position, localAxis);
                    minDot = Mathf.Min(dot, minDot);
                    maxDot = Mathf.Max(dot, maxDot);
                }
            }

            return maxDot - minDot;
        }

        public override int[] GetPolygonIDs()
        {
            int[] ids = new int[sourcePolygons.Length];
            for (int i = 0; i < sourcePolygons.Length; i++)
            {
                ids[i] = sourcePolygons[i].UniqueIndex;
            }
            return ids;
        }

        public override Polygon[] GetPolygons()
        {
            return sourcePolygons;
        }

        public override int AssignUniqueIDs(int startingIndex)
        {
            for (int i = 0; i < sourcePolygons.Length; i++)
            {
                int uniqueIndex = startingIndex + i;
                sourcePolygons[i].UniqueIndex = uniqueIndex;
            }

            int assignedCount = sourcePolygons.Length;

            return assignedCount;
        }

        /// <summary>
        /// Resets the pivot to the center of the brush. The world position of vertices remains unchanged, but the brush position and local vertex positions are updated so that the pivot is at the center.
        /// </summary>
        public void ResetPivot()
        {
            Vector3 delta = GetBounds().center;

            for (int i = 0; i < sourcePolygons.Length; i++)
            {
                for (int j = 0; j < sourcePolygons[i].Vertices.Length; j++)
                {
                    sourcePolygons[i].Vertices[j].Position -= delta;
                }
            }

            // Bounds is aligned with the object
            transform.Translate(delta.Multiply(transform.localScale));

            // Counter the delta offset
            Transform[] childTransforms = transform.GetComponentsInChildren<Transform>(true);

            for (int i = 0; i < childTransforms.Length; i++)
            {
                if (childTransforms[i] != transform)
                {
                    childTransforms[i].Translate(-delta);
                }
            }

            // Only invalidate if it's actually been realigned
            if (delta != Vector3.zero)
            {
                Invalidate(true);
            }
        }

        /// <summary>
        /// Duplicates the brush game object and returns the new object.
        /// </summary>
        /// <returns>The game object of the new brush.</returns>
        public GameObject Duplicate()
        {
            GameObject newObject = Instantiate(this.gameObject);

            newObject.name = this.gameObject.name;

            // copy the scale with checks for scaled parents and being of a scaled child.
            newObject.transform.parent = null;
            newObject.transform.localScale = this.transform.lossyScale;
            newObject.transform.parent = this.transform.parent;

            // copy the world position as compound brush children brushes have position 0,0,0.
            // once parented they will end up at world position 0,0,0 if this step isn't done.
            newObject.transform.position = this.transform.position;

            // properly duplicate the volume type.
            if (Volume != null)
            {
                Volume = ScriptableObject.Instantiate(Volume);
            }

            return newObject;
        }

        public override void PrepareToBuild(List<Brush> brushes, bool forceRebuild)
        {
            if (forceRebuild)
            {
                brushCache.SetUnbuilt();
                RecachePolygons(true);
                RecalculateIntersections(brushes, false);
            }
        }

        // public override void UpdateCachedBrushOrder()
        // {
        //     Transform csgModelTransform = GetCSGModel().transform;
        //
        //     List<int> reversePositions = new List<int>();
        //
        //     Transform traversedTransform = transform;
        //
        //     reversePositions.Add(traversedTransform.GetSiblingIndex());
        //
        //     while (traversedTransform.parent != null && traversedTransform.parent != csgModelTransform)
        //     {
        //         traversedTransform = traversedTransform.parent;
        //         reversePositions.Add(traversedTransform.GetSiblingIndex());
        //     }
        //
        //     BrushOrder brushOrder = new BrushOrder();
        //     int count = reversePositions.Count;
        //     brushOrder.Position = new int[count];
        //     for (int i = 0; i < count; i++)
        //     {
        //         brushOrder.Position[i] = reversePositions[count - 1 - i];
        //     }
        //
        //     cachedBrushOrder = brushOrder;
        // }
        //
        // public override BrushOrder GetBrushOrder()
        // {
        //     if (cachedBrushOrder == null)
        //     {
        //         UpdateCachedBrushOrder();
        //     }
        //
        //     return cachedBrushOrder;
        // }

#if (UNITY_5_0 || UNITY_5_1)
		void OnDrawGizmosSelected()
		{
			CSGModel parentCSGModel = GetCSGModel() as CSGModel;

			if(parentCSGModel != null)
			{
				// Ensure Edit Mode is on
				parentCSGModel.EditMode = true;
			}
		}
#endif
    }
}

#endif