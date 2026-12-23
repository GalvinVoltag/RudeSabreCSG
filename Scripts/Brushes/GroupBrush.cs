#if UNITY_EDITOR || RUNTIME_CSG
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Reflection;
using System.Linq;

namespace Sabresaurus.SabreCSG
{
    /// <summary>
    /// Brush groups are created when the user wants to group together some brushes.
    /// </summary>
    [ExecuteInEditMode]
    public class GroupBrush : BrushBase
    {
        [SerializeField]
        protected Bounds localBounds = new Bounds(Vector3.zero, new Vector3(2, 2, 2));

        /// <summary>
        /// A list of direct child brushes of this group
        /// </summary>
        protected BrushBase[] children = {};

        public void RefreshChildren()
        {
            List<BrushBase> childBrushes = new List<BrushBase>();
            foreach (Transform child in transform)
            {
                BrushBase bb = child.GetComponent<BrushBase>();
                if (bb != null) childBrushes.Add(bb);
            }
            children = childBrushes.ToArray();

            cacheCache = GetCaches();
        }

        public void OnEnable()
        {
            RefreshChildren();
        }

        public void OnTransformChildrenChanged() => RefreshChildren();

        /// <summary>
        /// Gets a value indicating whether this brush supports CSG operations. Setting this to false
        /// will hide CSG brush related options in the editor.
        /// <para>For example a <see cref="GroupBrush"/> does not have any CSG operations.</para>
        /// </summary>
        /// <value><c>true</c> if this brush supports CSG operations; otherwise, <c>false</c>.</value>
        public override bool SupportsCsgOperations { get { return false; } }


        public BrushCache[] cacheCache;
        public override BrushCache[] caches => cacheCache;
        public override List<Polygon> Build(out bool changed)
        {
            changed = false;
            List<Polygon> generatedPolygons = new List<Polygon>();
            if (!isActiveAndEnabled)
                DestroyBuiltMesh();
            for (int i=0; i< children.Length; i++)
            {
                generatedPolygons.AddRange(children[i].Build(out bool change));
                if (change) changed = true;
            }
            if (!changed) return generatedPolygons;
            return ApplyModifiers(generatedPolygons);
        }

        public override GameObject BuildCollision()
        {
            GameObject result = new GameObject();
            
            foreach (var child in children)
            {
                GameObject col = child.BuildCollision();
                col.transform.position = child.gameObject.transform.position;
                col.transform.rotation = child.gameObject.transform.rotation;
                col.transform.localScale = child.gameObject.transform.localScale;
                col.transform.SetParent(result.transform, true);
            }

            return result;
        }

        public BrushCache[] GetCaches()
        {
            List<BrushCache> brushCaches = new List<BrushCache>();
            foreach (var child in children)
                brushCaches.AddRange(child.caches);
            return brushCaches.ToArray();
        }

        /// <summary>
        /// Gets the beautiful name of the brush used in auto-generation of the hierarchy name.
        /// </summary>
        /// <value>The beautiful name of the brush.</value>
        public override string prettyName
        {
            get
            {
                return "Group";
            }
        }

        /// <summary>The last known extents of the compound brush to detect user resizing the bounds.</summary>
        private Vector3 m_LastKnownExtents;
        /// <summary>The last known position of the compound brush to prevent movement on resizing the bounds.</summary>
        private Vector3 m_LastKnownPosition;

        protected override void Awake()
        {
            base.Awake();
            // get the last known extents and position (especially after scene changes).
            m_LastKnownExtents = localBounds.extents;
            m_LastKnownPosition = transform.localPosition;
        }

        public override Bounds GetBounds()
        {
            return localBounds;
        }

        public override Bounds GetBoundsLocalTo(Transform otherTransform)
        {
            Vector3[] points = new Vector3[8];

            // Calculate the positions of the bounds corners local to the other transform
            for (int i = 0; i < 8; i++)
            {
                Vector3 point = localBounds.center;
                Vector3 offset = localBounds.extents;

                if (i % 2 == 0)
                {
                    offset.x = -offset.x;
                }

                if (i % 4 < 2)
                {
                    offset.y = -offset.y;
                }

                if (i % 8 < 4)
                {
                    offset.z = -offset.z;
                }

                point += offset;

                // Transform to world space then to the other transform's local space
                point = otherTransform.InverseTransformPoint(transform.TransformPoint(point));
                points[i] = point;
            }

            // Construct the bounds, starting with the first bounds corner
            Bounds bounds = new Bounds(points[0], Vector3.zero);

            // Add the rest of the corners to the bounds
            for (int i = 1; i < 8; i++)
            {
                bounds.Encapsulate(points[i]);
            }

            return bounds;
        }

        public override Bounds GetBoundsTransformed()
        {
            Vector3[] points = new Vector3[8];

            // Calculate the world positions of the bounds corners
            for (int i = 0; i < 8; i++)
            {
                Vector3 point = localBounds.center;
                Vector3 offset = localBounds.extents;

                if (i % 2 == 0)
                {
                    offset.x = -offset.x;
                }

                if (i % 4 < 2)
                {
                    offset.y = -offset.y;
                }

                if (i % 8 < 4)
                {
                    offset.z = -offset.z;
                }

                point += offset;

                // Transform to world space
                point = transform.TransformPoint(point);
                points[i] = point;
            }

            // Construct the bounds, starting with the first bounds corner
            Bounds bounds = new Bounds(points[0], Vector3.zero);

            // Add the rest of the corners to the bounds
            for (int i = 1; i < 8; i++)
            {
                bounds.Encapsulate(points[i]);
            }

            return bounds;
        }

        public override void OnUndoRedoPerformed()
        {
        }

        public override void SetBounds(Bounds newBounds)
        {
            localBounds.center = Vector3.zero;
            localBounds.extents = newBounds.extents;

            transform.Translate(newBounds.center);
        }

        public override void UpdateVisibility()
        {
        }

        public override void Invalidate(bool polygonsChanged)
        {
            ////////////////////////////////////////////////////////////////////
            // a little hack to detect the user manually resizing the bounds. //
            // it's probably good to build a more 'official' way to detect    //
            // user scaling events in compound brushes sometime.              //
            if (m_LastKnownExtents != localBounds.extents && m_LastKnownPosition != Vector3.zero)
            {                                                                 //
                // undo any position movement.                                //
                transform.localPosition = m_LastKnownPosition;                //
            }                                                                 //
            ////////////////////////////////////////////////////////////////////
            Bounds csgBounds = new Bounds();

            // nothing to do except copy csg information to our child brushes.
            foreach (Transform childTransform in transform)
            {
                BrushBase child = childTransform.GetComponent<BrushBase>();
                if (child == null) continue;

                // we do not override these properties in a group.
                // it wouldn't make much sense and break whatever the user grouped.
                //child.Mode = this.Mode;
                //child.IsNoCSG = this.IsNoCSG;
                //child.IsVisible = this.IsVisible;
                //child.HasCollision = this.HasCollision;
                // child.Invalidate(polygonsChanged);
                csgBounds.Encapsulate(child.GetBoundsLocalTo(transform));
            }
            // apply the generated csg bounds.
            localBounds = csgBounds;
            m_LastKnownExtents = localBounds.extents;
            m_LastKnownPosition = transform.localPosition;
            // update name in hierarchy.
            base.Invalidate(polygonsChanged);
        }

        protected override void Update()
        {
            base.Update();
            // encapsulate all of the child objects in our bounds.
            Bounds csgBounds = new Bounds();
            foreach (BrushBase child in children)
            {
                if (child == null) continue;
                csgBounds.Encapsulate(child.GetBoundsLocalTo(transform));
            }
            // apply the generated csg bounds.
            localBounds = csgBounds;
            // update the generated name in the hierarchy.
            UpdateGeneratedHierarchyName();
        }

        /// <summary>
        /// Gets all of the polygons from all brushes in this group brush.
        /// </summary>
        /// <returns>All of the polygons from all brushes in this group brush.</returns>
        public Polygon[] GetPolygons()
        {
            List<Polygon> polygons = new List<Polygon>();
            // iterate through all child brushes:
            foreach (BrushBase brush in GetComponentsInChildren<BrushBase>().Where(c => c.transform != transform))
            {
                Polygon[] polys;

                // try getting the polygons depending on the brush type.
                if (brush is PrimitiveBrush)
                    polys = ((PrimitiveBrush)brush).GetPolygons();
                else if (brush is CompoundBrush)
                    polys = ((CompoundBrush)brush).GetPolygons();
                else if (brush is GroupBrush)
                    polys = ((GroupBrush)brush).GetPolygons();
                else continue;

                polygons.AddRange(GenerateTransformedPolygons(brush.transform, polys));
            }
            return polygons.ToArray();
        }

        /// <summary>
        /// Generates transformed polygons to match the group brush position.
        /// </summary>
        /// <param name="t">The transform of a child brush.</param>
        /// <param name="polygons">The polygons of a child brush.</param>
        /// <returns>The transformed polygons.</returns>
        private Polygon[] GenerateTransformedPolygons(Transform t, Polygon[] polygons)
        {
            Polygon[] polygonsCopy = polygons.DeepCopy<Polygon>();

            Vector3 center = t.localPosition;
            Quaternion rotation = t.localRotation;
            Vector3 scale = t.lossyScale;

            for (int i = 0; i < polygonsCopy.Length; i++)
            {
                for (int j = 0; j < polygonsCopy[i].Vertices.Length; j++)
                {
                    polygonsCopy[i].Vertices[j].Position = rotation * polygonsCopy[i].Vertices[j].Position.Multiply(scale) + center;
                    polygonsCopy[i].Vertices[j].Normal = rotation * polygonsCopy[i].Vertices[j].Normal;
                }

                // Just updated a load of vertex positions, so make sure the cached plane is updated
                polygonsCopy[i].CalculatePlane();
            }

            return polygonsCopy;
        }
    }
}
#endif