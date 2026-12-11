//#define NO_EARLYOUT

// TODO: this whole thing is unnecessary now

// #if UNITY_EDITOR || RUNTIME_CSG
// using UnityEngine;
// using System.Collections;
// using System.Collections.Generic;
// using System;
// using System.Linq;
// using System.Reflection;
// using NUnit.Framework.Constraints;
// using UnityEditor.Localization.Plugins.XLIFF.V12;
// using UnityEngine.UIElements;

// namespace Sabresaurus.SabreCSG
// {
// 	public struct PositionedPlane
// 	{
// 		public PositionedPlane(Vector3 position, Plane plane)
// 		{
// 			this.position = position;
// 			this.plane = plane;
// 			empty = false;
// 		}
// 		public PositionedPlane(bool empty)
// 		{
// 			this.position = Vector3.zero;
// 			this.plane = new  Plane(Vector3.one, Vector3.zero);
// 			this.empty = empty;
// 		}
// 		
// 		public PositionedPlane flipped => new  PositionedPlane(this.position, this.plane.flipped);
// 		public Vector3 position;
// 		public Plane plane;
// 		public bool empty;
// 	}
//
// 	
// 	public class CrossMatch<TKey, TValue>
// 	{
// 		private List<(TKey key, List<int> matches)> keyMatches = new List<(TKey, List<int>)>();
// 		private readonly TValue[] values;
// 		// private List<(int key, int value)> matches = new List<(int key, int value)>();
//
// 		public CrossMatch(TValue[] values, List<TKey> keys = null)
// 		{
// 			keys ??= new List<TKey>();
// 			this.values = values;
// 			foreach (TKey key in keys)
// 				keyMatches.Add((key, new List<int>()));
// 		}
//
// 		public void AddKey(TKey key)
// 		{
// 			keyMatches.Add((key, new List<int>()));
// 		}
//
// 		public void Match(int keyIndex, int valueIndex)
// 		{
// 			if (keyIndex < keyMatches.Count)
// 				keyMatches[keyIndex].matches.Add(valueIndex);
// 		}
//
// 		public void UnMatch(int keyIndex, int valueIndex)
// 		{
// 			if (keyIndex < keyMatches.Count)
// 				keyMatches[keyIndex].matches.Remove(valueIndex);
// 		}
//
// 		public KeyMatch this[int keyIndex] => new KeyMatch(values, keyMatches[keyIndex].matches);
//
// 		public struct KeyMatch // : IEnumerator<TValue>
// 		{
// 			private readonly TValue[] lookup;
// 			private readonly List<int> indices;
// 			private int index;
// 			internal KeyMatch(TValue[] items, List<int> indices)
// 			{
// 				lookup = items;
// 				this.indices = indices;
// 				index = -1;
// 			}
// 			
// 			public KeyMatch GetEnumerator() => this;	
// 			public bool MoveNext() => ++index < indices.Count;
// 			public void Reset() => index = -1;
// 			public TValue Current => lookup[indices[index]];
// 			// object IEnumerator.Current => Current;
// 			public void Dispose() { }
// 		}
// 	}
// 	
// 	internal static class BrushBuilder
// 	{
// 		private static void ExtractSubtractionPolygons(BrushCache brushCacheSource, LinkedList<BrushChunk> brushChunks, BrushCache removee)
// 		{
// 			Polygon[] polygons = removee.Polygons;
//             for (LinkedListNode<BrushChunk> current = brushChunks.First; current != null; current = current.Next)
// 			{
// #if !NO_EARLYOUT
//                 if(!current.Value.GetBounds().IntersectsApproximate(removee.Bounds))
//                 {
//                     continue;
//                 }
// #endif
//                 List<Polygon> currentPolygons = current.Value.Polygons;
// 				for (int j = 0; j < currentPolygons.Count; j++) 
// 				{
// 					Polygon previousPolygon = currentPolygons[j];
// 					if(previousPolygon.ExcludeFromFinal)
// 					{
// 						for (int k = 0; k < polygons.Length; k++) 
// 						{
// 							if(GeometryHelper.PolygonContainsPolygon(polygons[k], previousPolygon))
// 							{
// 								previousPolygon = previousPolygon.DeepCopy();
// 								// Transfer attributes from the source polygon to the chunk polygon
// 								previousPolygon.UniqueIndex = polygons[k].UniqueIndex;
// 								previousPolygon.Material = polygons[k].Material;
// 								previousPolygon.ExcludeFromFinal = false;
// 								previousPolygon.UserExcludeFromFinal = polygons[k].UserExcludeFromFinal;
//
// 								Vertex[] vertices = previousPolygon.Vertices;
// 								// TODO: Optimise the Triangulate code
// 								// Triangulate the polygon so that we can determine a normal from the surrounding three vertices
// 								Polygon[] triangles = PolygonFactory.Triangulate(polygons[k]);
//
// 								for (int l = 0; l < vertices.Length; l++) 
// 								{
// 									Vertex interpolatedVertex = CalculateInterpolated(triangles, vertices[l].Position);
// 									vertices[l].Normal = -interpolatedVertex.Normal; // Flip normal as face is flipped
// 									vertices[l].Color = interpolatedVertex.Color;
// 									vertices[l].UV = interpolatedVertex.UV;
// 								}
//
//                                 currentPolygons[j] = previousPolygon;
//                                 
// 								BrushCache.NotifyOfStolenVisualPolygon(removee, brushCacheSource, currentPolygons[j]);
// 							}
// 						}
// 					}
// 				}
// 			}
// 		}
//
// 		private static Vertex CalculateInterpolated(Polygon[] triangles, Vector3 worldPosition)
// 		{
// 			// Find which triangle contains the target point
// 			for (int i = 0; i < triangles.Length; i++) 
// 			{
// 				if(TriangleContainsPoint(triangles[i], worldPosition))
// 				{
// 					// Found a triangle that contains the point, so interpolate the normal using barycentric coords
// 					return GetVertexForPosition(triangles[i].Vertices[0],
// 						triangles[i].Vertices[1],
// 						triangles[i].Vertices[2],
// 						worldPosition);
// 				}
// 			}
//
// 			// Couldn't match any
// 			Debug.LogError("Could not match point");
// 			return triangles[0].Vertices[0].DeepCopy();
// 		}
//
// 		private static bool TriangleContainsPoint(Polygon polygon, Vector3 point)
// 		{
// 			Vertex[] vertices = polygon.Vertices;
// 			Vector3 planeNormal = polygon.Plane.normal;
// 			for (int i = 0; i < vertices.Length; i++) 
// 			{
// 				Vector3 point1 = vertices[i].Position;
// 				Vector3 point2 = vertices[(i+1)%vertices.Length].Position;
//
// 				Vector3 edge = point2 - point1; // Direction from a vertex to the next
// 				Vector3 polygonNormal = planeNormal;
//
// 				// Cross product of the edge with the polygon's normal gives the edge's normal
// 				Vector3 edgeNormal = Vector3.Cross(edge.normalized, polygonNormal);
//
// 				Vector3 edgeCenter = (point1+point2) * 0.5f;
//
// 				Vector3 pointToEdgeCentroid = edgeCenter - point;
//
// 				float dot = Vector3.Dot(edgeNormal, pointToEdgeCentroid);
// 				// If the point is outside an edge this will return a negative value
// 				if(dot < -0.1f)
// 				{
// 					return false;
// 				}
// 			}
//
// 			// Point not outside any edge
// 			return true;
// 		}
//
// 		/// <summary>
// 		/// Adapted from GetUVForPosition
// 		/// </summary>
// 		public static Vertex GetVertexForPosition(Vertex vertex1, Vertex vertex2, Vertex vertex3,
// 			Vector3 newPosition)
// 		{
// 			Vector3 pos1 = vertex1.Position;
// 			Vector3 pos2 = vertex2.Position;
// 			Vector3 pos3 = vertex3.Position;
//
// 			//Plane plane = new Plane(pos1,pos2,pos3); // TODO Is it safe to replace this with the polygon Plane property?
// 			//Vector3 planePoint = MathHelper.ClosestPointOnPlane(newPosition, plane);
// 			Vector3 planePoint = newPosition;
// 			// calculate vectors from point f to vertices p1, p2 and p3:
// 			Vector3 f1 = pos1-planePoint;
// 			Vector3 f2 = pos2-planePoint;
// 			Vector3 f3 = pos3-planePoint;
//
// 			// calculate the areas (parameters order is essential in this case):
// 			Vector3 va = Vector3.Cross(pos1-pos2, pos1-pos3); // main triangle cross product
// 			Vector3 va1 = Vector3.Cross(f2, f3); // p1's triangle cross product
// 			Vector3 va2 = Vector3.Cross(f3, f1); // p2's triangle cross product
// 			Vector3 va3 = Vector3.Cross(f1, f2); // p3's triangle cross product
//
// 			float a = va.magnitude; // main triangle area
//
// 			// calculate barycentric coordinates with sign:
// 			float a1 = va1.magnitude/a * Mathf.Sign(Vector3.Dot(va, va1));
// 			float a2 = va2.magnitude/a * Mathf.Sign(Vector3.Dot(va, va2));
// 			float a3 = va3.magnitude/a * Mathf.Sign(Vector3.Dot(va, va3));
//
// 			Vertex vertex = vertex1.DeepCopy();
// 			// Interpolate normal and UV based on the barycentric coordinates
// 			vertex.Normal = vertex1.Normal * a1 + vertex2.Normal * a2 + vertex3.Normal * a3;
// 			vertex.UV = vertex1.UV * a1 + vertex2.UV * a2 + vertex3.UV * a3;
// 			// Interpolate the color, slightly more complex as need to implicit cast from Color32 to Color and back for interpolation
// 			Color color1 = vertex1.Color;
// 			Color color2 = vertex1.Color;
// 			Color color3 = vertex1.Color;
// 			vertex.Color = color1 * a1 + color2 * a2 + color3 * a3;
//
// 			return vertex;
// 		}
//
// 		private static void RemoveInteriorPolygons(LinkedList<BrushChunk> brushChunks, BrushCache removee, List<Polygon> excludedPolygons, int[] polygonsRemoved, int firstPolygonUID)
// 		{
// 			// TODO: If a polygon is in a subtract last rather than an add it shold not be removed
// 			Polygon[] polygons = removee.Polygons;
// 			Vector3 brushCenter = removee.Bounds.center;
//
//             for (LinkedListNode<BrushChunk> current = brushChunks.First; current != null; current = current.Next)
// 			{
// #if !NO_EARLYOUT
//                 if (!current.Value.GetBounds().IntersectsApproximate(removee.Bounds))
//                 {
//                     continue;
//                 }
// #endif
//
//                 List<Polygon> chunkPolygons = current.Value.Polygons;
// 				for (int i = 0; i < chunkPolygons.Count; i++) 
// 				{
// 					if(chunkPolygons[i].ExcludeFromFinal == false)
// 					{
// 						Vector3 polygonCenter = chunkPolygons[i].GetCenterPoint();
// 						float distanceInside = GeometryHelper.PolyhedronContainsPointDistance(polygons, polygonCenter);
// 						if(distanceInside > 1E-05)
// 						{
// 							int relativeIndex = chunkPolygons[i].UniqueIndex - firstPolygonUID;
// 							MarkPolygonRemoved(relativeIndex, polygonsRemoved);
//
// 							// Well inside the brush, so remove it
// 							chunkPolygons[i].ExcludeFromFinal = true;
// 							excludedPolygons.Add(chunkPolygons[i]);
// 						}
// 						else if(distanceInside >= -1E-05)
// 						{
// 							// Edge case, make sure the face is towards the brush
// 							if(Vector3.Dot(brushCenter - polygonCenter, chunkPolygons[i].Plane.normal) > 0)
// 							{
// 								int relativeIndex = chunkPolygons[i].UniqueIndex - firstPolygonUID;
// 								MarkPolygonRemoved(relativeIndex, polygonsRemoved);
//
// 								chunkPolygons[i].ExcludeFromFinal = true;
// 								excludedPolygons.Add(chunkPolygons[i]);
// 							}
// 						}
// 					}
// 				}
// 			}
// 		}
//
// 		private static void RestoreInteriorPolygons(LinkedList<BrushChunk> brushChunks, BrushCache removee, List<Polygon> excludedPolygons, int[] polygonsRemoved, int firstPolygonUID)
// 		{
// 			// TODO: If a polygon is in a subtract last rather than an add it shold not be removed
// 			Polygon[] polygons = removee.Polygons;
// 			Vector3 brushCenter = removee.Bounds.center;
//
// 			for (int i = 0; i < excludedPolygons.Count; i++) 
// 			{
// 				Vector3 polygonCenter = excludedPolygons[i].GetCenterPoint();
//
// #if !NO_EARLYOUT
//                 if(!removee.Bounds.ContainsApproximate(polygonCenter))
//                 {
//                     continue;
//                 }
// #endif
//
// 				float distanceInside = GeometryHelper.PolyhedronContainsPointDistance(polygons, polygonCenter);
// 				if(distanceInside > 1E-05)
// 				{
// 					int relativeIndex = excludedPolygons[i].UniqueIndex - firstPolygonUID;
// 					MarkPolygonRestored(relativeIndex, polygonsRemoved);
//
// 					// Well inside the brush, so restore it
// 					excludedPolygons[i].ExcludeFromFinal = false;
// 					excludedPolygons.RemoveAt(i);
// 					i--;
// 				}
// 				else if(distanceInside >= -1e-5f)
// 				{
// 					// Edge case, make sure the face is towards the brush
// 					if(Vector3.Dot(brushCenter - polygonCenter, excludedPolygons[i].Plane.normal) > 0)
// 					{
// 						int relativeIndex = excludedPolygons[i].UniqueIndex - firstPolygonUID;
// 						MarkPolygonRestored(relativeIndex, polygonsRemoved);
//
// 						excludedPolygons[i].ExcludeFromFinal = false;
// 						excludedPolygons.RemoveAt(i);
// 						i--;
// 					}
// 				}
// 			}
// 		}
//
// 		private static void SplitBy(LinkedList<BrushChunk> brushChunks, BrushCache splitter)
// 		{
// 			Polygon[] polygons = splitter.Polygons;
// 			for (int polygonIndex = 0; polygonIndex < polygons.Length; polygonIndex++) 
// 			{
// 				Plane splitPlane = polygons[polygonIndex].Plane;
//
//                 for (LinkedListNode<BrushChunk> current = brushChunks.First; current != null; current = current.Next)
//                 {
// #if !NO_EARLYOUT
//                     if (!current.Value.GetBounds().IntersectsApproximate(splitter.Bounds))
//                     {
//                         continue;
//                     }
// #endif
//
//                     BrushChunk chunkIn;
//                     BrushChunk chunkOut;
//
//                     if (current.Value.SplitByPlane(splitPlane, out chunkIn, out chunkOut))
//                     {
//                         // TODO: If chunkIn is fully inside polygons, delete it
//                         current.Value = chunkOut;
//                         current = brushChunks.AddAfter(current, chunkIn);
//                     }
//                 }
// 			}
// 		}
//
// 		private static void SplitAndRemove(LinkedList<BrushChunk> brushChunks, BrushCache removee, int[] polygonsRemoved, int firstPolygonUID)
// 		{
// 			Polygon[] polygons = removee.Polygons;
// 			Plane[] splitPlanes = removee.SplitPlanes;
//
// 			for (int polygonIndex = 0; polygonIndex < polygons.Length; polygonIndex++) 
// 			{
// 				Plane splitPlane = splitPlanes[polygonIndex];
//
//                 for (LinkedListNode<BrushChunk> current = brushChunks.First; current != null;)
// 				{
// #if !NO_EARLYOUT
//                     if (!current.Value.GetBounds().IntersectsApproximate(removee.Bounds))
//                     {
//                         current = current.Next;
//                         continue;
//                     }
// #endif
//
//                     BrushChunk chunkIn;
// 					BrushChunk chunkOut;
//
// 					if(current.Value.SplitByPlane(splitPlane, out chunkIn, out chunkOut))
// 					{
//                         // TODO: If chunkIn is fully inside polygons, delete it
//                         current.Value = chunkOut;
//
// 						if(!GeometryHelper.PolyhedronContainsPolyhedron(polygons, chunkIn.Polygons))
// 						{
//                             current = brushChunks.AddAfter(current, chunkIn);
// 						}
// 						else
// 						{
// 							for (int i = 0; i < chunkIn.Polygons.Count; i++) 
// 							{
// 								if(chunkIn.Polygons[i].UniqueIndex != -1)
// 								{
// 									int relativeIndex = chunkIn.Polygons[i].UniqueIndex - firstPolygonUID;
// 									MarkPolygonRemoved(relativeIndex, polygonsRemoved);
// 								}
// 							}
// 						}
//
//                         // Next iteration
//                         current = current.Next;
// 					}
// 					else
// 					{
//                         LinkedListNode<BrushChunk> next = current.Next;
//                         BrushChunk chunk = current.Value;
// 						if(GeometryHelper.PolyhedronContainsPolyhedron(polygons, chunk.Polygons))
// 						{
// 							for (int i = 0; i < chunk.Polygons.Count; i++) 
// 							{
// 								if(chunk.Polygons[i].UniqueIndex != -1)
// 								{
// 									int relativeIndex = chunk.Polygons[i].UniqueIndex - firstPolygonUID;
// 									MarkPolygonRemoved(relativeIndex, polygonsRemoved);
// 								}
// 							}
//
//                             brushChunks.Remove(current);
// 						}
//                         // Next iteration
//                         current = next;
// 					}
// 				}
// 			}
// 		}
//
// 		private static void MarkPolygonRemoved(int relativeIndex, int[] polygonsRemoved)
// 		{
// 			// Because some polygons may be stolen from subtractive brushes, make sure this polygon actually belongs
// 			if(relativeIndex >= 0 && relativeIndex < polygonsRemoved.Length)
// 			{
// 				polygonsRemoved[relativeIndex]++;
// 			}
// 		}
//
// 		private static void MarkPolygonRestored(int relativeIndex, int[] polygonsRemoved)
// 		{
// 			// Because some polygons may be stolen from subtractive brushes, make sure this polygon actually belongs
// 			if(relativeIndex >= 0 && relativeIndex < polygonsRemoved.Length)
// 			{
// 				polygonsRemoved[relativeIndex]--;
// 			}
// 		}
// 	}
// }
// #endif