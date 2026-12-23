using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using VikingEngine.Engine;
using VikingEngine.Graphics;


namespace VikingEngine.Graphics
{
    public interface IPolygonsAndTriangles
    {
        int NumPolygons { get; }
        int NumTriangles { get; }
        int NumCrossPolys { get; }

        PolygonType Type { get; }
        //object GetPolygonVertex(ref int polyIndex, ref int vertticeIx);
        object GetPolygonVertex0(ref int polyIndex);
        object GetPolygonVertex1(ref int polyIndex);
        object GetPolygonVertex2(ref int polyIndex);
        object GetPolygonVertex3(ref int polyIndex);
        object GetTriangleVertex(int triangleIndex, int vertticeIx);
        void AddRange(IPolygonsAndTriangles add);
    }


    public interface IVerticeData
    {
        PolygonType Type { get; }
        VerticeDrawOrderData DrawData { get; }
        VertexDeclaration VertexDeclaration { get; }
        void SetVertice(int index, object vertice);
        
        void SetVertexBuffer(VertexBuffer VB);
    }
    public struct VerticeDrawOrderData
    {
        public ushort[] indexDrawOrder16;
        public uint[] indexDrawOrder32;
        public int numVertices;
        public int numTriangles;
        public int indexDrawOrderLength;

        public IndexElementSize bitSize;

        public VerticeDrawOrderData(StaticCountingList<int> indexDrawOrder, ushort[] recycledIndexDrawOrder16, uint[] recycledIndexDrawOrder32)
            //: this(indexDrawOrder.Array, indexDrawOrder.CountingLength)
        {
            indexDrawOrderLength = indexDrawOrder.CountingLength;
            numTriangles = indexDrawOrder.CountingLength / 3;
            numVertices = numTriangles * 2;

            bitSize = drawOrderLengthToBitSz(indexDrawOrderLength);
            if (bitSize == IndexElementSize.SixteenBits)
            {
                indexDrawOrder16 = recycledIndexDrawOrder16;
                indexDrawOrder32 = null;

                for (int i = 0; i < indexDrawOrderLength; ++i)
                {
                    indexDrawOrder16[i] = (ushort)indexDrawOrder[i];
                }
            }
            else
            {
                indexDrawOrder16 = null;
                indexDrawOrder32 = recycledIndexDrawOrder32;

                for (int i = 0; i < indexDrawOrderLength; ++i)
                {
                    indexDrawOrder32[i] = (uint)indexDrawOrder[i];
                }
            }
        }

        public VerticeDrawOrderData(List<int> indexDrawOrder)
            :this(indexDrawOrder.ToArray(), indexDrawOrder.Count)
        {
        }

        public void SetDrawOrder(int index, int order)
        {
            if (bitSize == IndexElementSize.SixteenBits)
            {
                indexDrawOrder16[index] = (ushort)order;
            }
            else
            {
                indexDrawOrder32[index] = (uint)order;
            }
        }

        public VerticeDrawOrderData(int[] indexDrawOrder, int useLength)
        {
            indexDrawOrderLength = useLength;
            numTriangles = useLength / 3;
            numVertices = numTriangles * 2;
            
            bitSize = drawOrderLengthToBitSz(indexDrawOrderLength);
            if (bitSize == IndexElementSize.SixteenBits)
            {
                indexDrawOrder16 = new UInt16[indexDrawOrderLength];
                indexDrawOrder32 = null;

                for (int i = 0; i < indexDrawOrderLength; ++i)
                {
                    indexDrawOrder16[i] = (ushort)indexDrawOrder[i];
                }
            }
            else
            {
                indexDrawOrder16 = null;
                indexDrawOrder32 = new uint[indexDrawOrderLength];

                for (int i = 0; i < indexDrawOrderLength; ++i)
                {
                    indexDrawOrder32[i] = (uint)indexDrawOrder[i];
                }
            }
        }

        public VerticeDrawOrderData(int polyCount, int triangleCount, int crossPolyCount)
        {
            numVertices = polyCount * PolygonLib.VerticeCountPolygon + 
                triangleCount * PolygonLib.VerticeCountTriangle +
                crossPolyCount * PolygonLib.VerticeCountCrossPoly;

            numTriangles = polyCount * 2 + triangleCount + crossPolyCount * 4;

            indexDrawOrderLength = polyCount * PolygonLib.NumDrawIxPerPoly + 
                 triangleCount * PolygonLib.NumDrawIxPerTriangle +
                crossPolyCount * PolygonLib.NumDrawIxPerCrossPoly;

            //indexDrawOrder = new UInt16[indexDrawOrderLength];

            bitSize = drawOrderLengthToBitSz(indexDrawOrderLength);
            if (bitSize == IndexElementSize.SixteenBits)
            {
                indexDrawOrder16 = new ushort[indexDrawOrderLength];
                indexDrawOrder32 = null;
            }
            else
            {
                indexDrawOrder16 = null;
                indexDrawOrder32 = new uint[indexDrawOrderLength];
            }
        }

        public void Recycle(int polyCount, int triangleCount, int crossPolyCount)
        {
            numVertices = polyCount * PolygonLib.VerticeCountPolygon +
                triangleCount * PolygonLib.VerticeCountTriangle +
                crossPolyCount * PolygonLib.VerticeCountCrossPoly;

            numTriangles = polyCount * 2 + triangleCount + crossPolyCount * 4;

            indexDrawOrderLength = polyCount * PolygonLib.NumDrawIxPerPoly +
                triangleCount * PolygonLib.NumDrawIxPerTriangle +
                crossPolyCount * PolygonLib.NumDrawIxPerCrossPoly;

            bitSize = drawOrderLengthToBitSz(indexDrawOrderLength);
            if (bitSize == IndexElementSize.SixteenBits)
            {
                if (indexDrawOrder16 == null || indexDrawOrder16.Length < indexDrawOrderLength)
                {
                    int allocLen = Math.Min(Math.Max(indexDrawOrderLength, 4096), ushort.MaxValue - 1);
                    indexDrawOrder16 = new ushort[allocLen];
                }
            }
            else
            {
                if (indexDrawOrder32 == null || indexDrawOrder32.Length < indexDrawOrderLength)
                {
                    indexDrawOrder32 = new uint[indexDrawOrderLength];
                }
            }
        }

        static IndexElementSize drawOrderLengthToBitSz(int drawOrderLength)
        {
            return drawOrderLength < ushort.MaxValue ? IndexElementSize.SixteenBits : IndexElementSize.ThirtyTwoBits;
        }
    }

    class VerticeDataNormal : IVerticeData
    {
        VertexPositionNormalTexture[] Vertices;
        VerticeDrawOrderData drawOrderData;

        public VerticeDataNormal(StaticCountingList<VertexPositionNormalTexture> vertices, StaticCountingList<int> indexDrawOrder, UInt16[] recycledIndexDrawOrder16, uint[] recycledIndexDrawOrder32)
        {
            this.Vertices = vertices.Array;
            drawOrderData = new VerticeDrawOrderData(indexDrawOrder, recycledIndexDrawOrder16, recycledIndexDrawOrder32);
        }


        public VerticeDataNormal(List<VertexPositionNormalTexture> vertices, List<int> indexDrawOrder)
        {
            Vertices = vertices.ToArray();
            drawOrderData = new VerticeDrawOrderData(indexDrawOrder);
        }

        public VerticeDataNormal(int polyCount, int triangleCount, int crossPolyCount)
        {
            drawOrderData = new VerticeDrawOrderData(polyCount, triangleCount, crossPolyCount);
            Vertices = new VertexPositionNormalTexture[drawOrderData.numVertices];

        }
        public void SetVertice(int index, object vertice)
        {
            //VertexPositionColorNormal
            Vertices[index] = (VertexPositionNormalTexture)vertice;
        }
        public PolygonType Type { get { return PolygonType.Normal; } }
        public VerticeDrawOrderData DrawData { get { return drawOrderData; } }
        public VertexDeclaration VertexDeclaration { get { return VertexPositionNormalTexture.VertexDeclaration; } }
        public void SetVertexBuffer(VertexBuffer VB)
        {
            VB.SetData(Vertices, 0, DrawData.numVertices);
        }
    }

    class VerticeDataColorTexture : IVerticeData
    {
        public ArrayExposedList<VertexPositionColorTexture> Vertices;
        VerticeDrawOrderData drawOrderData;

        public VerticeDataColorTexture(List<VertexPositionColorTexture> vertices, List<int> indexDrawOrder)
        {
            Vertices = new ArrayExposedList<VertexPositionColorTexture>(vertices);
            drawOrderData = new VerticeDrawOrderData(indexDrawOrder);
        }

        public VerticeDataColorTexture(int polyCount, int triangleCount, int crossPolyCount)//pooling
        {
            drawOrderData = new VerticeDrawOrderData(polyCount, triangleCount, crossPolyCount);
            Vertices = new ArrayExposedList<VertexPositionColorTexture>(drawOrderData.numVertices);
            Vertices.setLenght(drawOrderData.numVertices);
        }

        public void recycle(int polyCount, int triangleCount, int crossPolyCount)//pooling
        {
            drawOrderData.Recycle(polyCount, triangleCount, crossPolyCount);
            Vertices.setLenght(drawOrderData.numVertices);
        }
        public void SetVertice(int index, object vertice)
        {
            Vertices.array[index] = (VertexPositionColorTexture)vertice;
        }

        public void SetVertice(int index, VertexPositionColorTexture vertice)
        {
            Vertices.array[index] = vertice;
        }


        public PolygonType Type { get { return PolygonType.Color; } }
        public VerticeDrawOrderData DrawData { get { return drawOrderData; } }
        public VertexDeclaration VertexDeclaration { get { return VertexPositionColorTexture.VertexDeclaration; } }
        public void SetVertexBuffer(VertexBuffer VB)
        {
            VB.SetData(Vertices.array, 0, Vertices.count);
        }
    }

    class VerticeDataColorNormal : IVerticeData
    {
        public VertexPositionColorNormal[] Vertices;
        VerticeDrawOrderData drawOrderData;

        public VerticeDataColorNormal(List<VertexPositionColorNormal> vertices, List<int> indexDrawOrder)
        {
            Vertices = vertices.ToArray();
            drawOrderData = new VerticeDrawOrderData(indexDrawOrder);
        }

        public VerticeDataColorNormal(int polyCount, int triangleCount, int crossPolyCount)
        {
            drawOrderData = new VerticeDrawOrderData(polyCount, triangleCount, crossPolyCount);
            Vertices = new VertexPositionColorNormal[drawOrderData.numVertices];
        }
        public void SetVertice(int index, object vertice)
        {
            Vertices[index] = (VertexPositionColorNormal)vertice;
        }
        public PolygonType Type { get { return PolygonType.ColorAndNormal; } }
        public VerticeDrawOrderData DrawData { get { return drawOrderData; } }
        public VertexDeclaration VertexDeclaration { get { return VertexPositionColorNormal.VertexDeclaration; } }
        public void SetVertexBuffer(VertexBuffer VB)
        {
            VB.SetData(Vertices);
        }
    }


    class VerticeDataColor : IVerticeData
    {
        public VertexPositionColor[] Vertices;
        VerticeDrawOrderData drawOrderData;

        public VerticeDataColor(int polyCount, int triangleCount, int crossPolyCount)
        {
            drawOrderData = new VerticeDrawOrderData(polyCount, triangleCount, crossPolyCount);
            Vertices = new VertexPositionColor[drawOrderData.numVertices];
        }

        public VerticeDataColor(StaticCountingList<VertexPositionColor> vertices, StaticCountingList<int> indexDrawOrder, UInt16[] recycledIndexDrawOrder16, uint[] recycledIndexDrawOrder32)
        {
            this.Vertices = vertices.ToArray();
            drawOrderData = new VerticeDrawOrderData(indexDrawOrder, recycledIndexDrawOrder16, recycledIndexDrawOrder32);
        }

        public void SetVertice(int index, object vertice)
        {
            Vertices[index] = (VertexPositionColor)vertice;
        }
        public PolygonType Type { get { return PolygonType.Color; } }
        public VerticeDrawOrderData DrawData { get { return drawOrderData; } }
        public VertexDeclaration VertexDeclaration { get { return VertexPositionColor.VertexDeclaration; } }
        public void SetVertexBuffer(VertexBuffer VB)
        {
            VB.SetData(Vertices);
        }
    }

    public struct Face
    {
        public Vector3 Corner1;
        public Vector3 Corner2;
        public Vector3 Corner3;
        public Vector3 Corner4;

        public Vector3 Normal;


        // Constructor with individual corners and auto-calculated normal
        public Face(Vector3 corner1, Vector3 corner2, Vector3 corner3, Vector3 corner4)
        {
            Corner1 = corner1;
            Corner2 = corner2;
            Corner3 = corner3;
            Corner4 = corner4;

            Normal = PolygonLib.CalculateNormals(ref Corner1, ref Corner2, ref Corner3);
        }

        // Constructor with individual corners and provided normal
        public Face(Vector3 corner1, Vector3 corner2, Vector3 corner3, Vector3 corner4, Vector3 normal)
        {
            Corner1 = corner1;
            Corner2 = corner2;
            Corner3 = corner3;
            Corner4 = corner4;

            Normal = normal;
        }


        public Face(Vector3[] corners)
        {
            Corner1 = corners[0];
            Corner2 = corners[1];
            Corner3 = corners[2];
            Corner4 = corners[3];

            Normal = PolygonLib.CalculateNormals(ref Corner1, ref Corner2, ref Corner3);

        }

        public Face(Vector3[] corners, Vector3 normal)
        {
            Corner1 = corners[0];
            Corner2 = corners[1];
            Corner3 = corners[2];
            Corner4 = corners[3];

            Normal = normal;//Graphics.GeneratedObj.CalculateNormals(ref Corner1, ref Corner2, ref Corner3);

        }

        public Face Clone(Vector3 move)
        {
            Face result = this;
            result.Move(move);
            return result;
        }
        public void Move(Vector3 pos)
        {

            Corner1.X += pos.X;
            Corner1.Y += pos.Y;
            Corner1.Z += pos.Z;

            Corner2.X += pos.X;
            Corner2.Y += pos.Y;
            Corner2.Z += pos.Z;

            Corner3.X += pos.X;
            Corner3.Y += pos.Y;
            Corner3.Z += pos.Z;

            Corner4.X += pos.X;
            Corner4.Y += pos.Y;
            Corner4.Z += pos.Z;

        }
        public void Move(IntVector3 pos)
        {

            Corner1.X += pos.X;
            Corner1.Y += pos.Y;
            Corner1.Z += pos.Z;

            Corner2.X += pos.X;
            Corner2.Y += pos.Y;
            Corner2.Z += pos.Z;

            Corner3.X += pos.X;
            Corner3.Y += pos.Y;
            Corner3.Z += pos.Z;

            Corner4.X += pos.X;
            Corner4.Y += pos.Y;
            Corner4.Z += pos.Z;

        }

        public void Move(IntVector3 pos, float blockScale)
        {

            Corner1.X += pos.X * blockScale;
            Corner1.Y += pos.Y * blockScale;
            Corner1.Z += pos.Z * blockScale;

            Corner2.X += pos.X * blockScale;
            Corner2.Y += pos.Y * blockScale;
            Corner2.Z += pos.Z * blockScale;

            Corner3.X += pos.X * blockScale;
            Corner3.Y += pos.Y * blockScale;
            Corner3.Z += pos.Z * blockScale;

            Corner4.X += pos.X * blockScale;
            Corner4.Y += pos.Y * blockScale;
            Corner4.Z += pos.Z * blockScale;

        }
    }
    static class PolygonLib
    {
        public static ConcurrentStack<VerticeDataColorTexture> VerticeDataPool = new ConcurrentStack<VerticeDataColorTexture>();

        static readonly int[] QuadIndexDrawOrder = new int[] { 0, 1, 2, 2, 1, 3 };
        static readonly int[] CrossQuadIndexDrawOrder = new int[] {  /*0, 2, 4, 0, 4, 3, 0, 3, 1,*/ 0, 1, 2, 0, 2, 4,0, 4, 3, 0, 3, 1  /*4, 2, 0, 3, 1, 0, 1, 4, 0, 2, 3, 0*/ };//top, bottom, left
        public const int VerticeCountPolygon = 4;
        public const int VerticeCountCrossPoly = 5;
        public const int VerticeCountTriangle = 3;
        public static readonly int NumDrawIxPerPoly = QuadIndexDrawOrder.Length;
        public static readonly int NumDrawIxPerCrossPoly = CrossQuadIndexDrawOrder.Length;
        public const int NumDrawIxPerTriangle = 6; //??

        public static VerticeDataColorTexture BuildVDFromPolygons(PolygonsAndTrianglesColor polygonsAndTriangles)
        {
            int numPolygons = polygonsAndTriangles.NumPolygons;
            int numTriangles = polygonsAndTriangles.NumTriangles;
            int numCrossPolys = polygonsAndTriangles.NumCrossPolys;

            VerticeDataColorTexture verticeData;
            if (VerticeDataPool.TryPop(out verticeData))
            {
                verticeData.recycle(numPolygons, numTriangles, numCrossPolys);
            }
            else
            {
                verticeData = new VerticeDataColorTexture(numPolygons, numTriangles, numCrossPolys);
            }

            VertexPositionColorTexture[] vertices = verticeData.Vertices.array;
            VerticeDrawOrderData drawOrder = verticeData.DrawData;
            var polygons = polygonsAndTriangles.Polygons;
            var crossPolygons = polygonsAndTriangles.CrossPolygons;

            int totalVerticeIx = 0;
            int indexDrawOrderPointer = 0;

            if (drawOrder.bitSize == IndexElementSize.SixteenBits)
            {
                ushort[] idx16 = drawOrder.indexDrawOrder16;
                for (int polyIx = 0; polyIx < numPolygons; polyIx++)
                {
                    var poly = polygons[polyIx];
                    int baseVerticeIx = totalVerticeIx;
                    vertices[totalVerticeIx++] = poly.V0sw;
                    vertices[totalVerticeIx++] = poly.V1nw;
                    vertices[totalVerticeIx++] = poly.V2se;
                    vertices[totalVerticeIx++] = poly.V3ne;

                    idx16[indexDrawOrderPointer++] = (ushort)baseVerticeIx;
                    idx16[indexDrawOrderPointer++] = (ushort)(baseVerticeIx + 1);
                    idx16[indexDrawOrderPointer++] = (ushort)(baseVerticeIx + 2);
                    idx16[indexDrawOrderPointer++] = (ushort)(baseVerticeIx + 2);
                    idx16[indexDrawOrderPointer++] = (ushort)(baseVerticeIx + 1);
                    idx16[indexDrawOrderPointer++] = (ushort)(baseVerticeIx + 3);
                }

                for (int crossIx = 0; crossIx < numCrossPolys; crossIx++)
                {
                    var crossPoly = crossPolygons[crossIx];
                    var rect = crossPoly.rectangle;
                    vertices[totalVerticeIx++] = crossPoly.centerVertex;
                    vertices[totalVerticeIx++] = rect.V0sw;
                    vertices[totalVerticeIx++] = rect.V1nw;
                    vertices[totalVerticeIx++] = rect.V2se;
                    vertices[totalVerticeIx++] = rect.V3ne;

                    int baseVerticeIx = crossIx * PolygonLib.VerticeCountCrossPoly;
                    for (int drawOrderIx = 0; drawOrderIx < NumDrawIxPerCrossPoly; drawOrderIx++)
                    {
                        idx16[indexDrawOrderPointer++] = (ushort)(CrossQuadIndexDrawOrder[drawOrderIx] + baseVerticeIx);
                    }
                }
            }
            else
            {
                for (int polyIx = 0; polyIx < numPolygons; polyIx++)
                {
                    var poly = polygons[polyIx];
                    vertices[totalVerticeIx++] = poly.V0sw;
                    vertices[totalVerticeIx++] = poly.V1nw;
                    vertices[totalVerticeIx++] = poly.V2se;
                    vertices[totalVerticeIx++] = poly.V3ne;

                    int baseVerticeIx = polyIx * PolygonLib.VerticeCountPolygon;
                    for (int drawOrderIx = 0; drawOrderIx < NumDrawIxPerPoly; drawOrderIx++)
                    {
                        drawOrder.SetDrawOrder(indexDrawOrderPointer++, QuadIndexDrawOrder[drawOrderIx] + baseVerticeIx);
                    }
                }

                for (int crossIx = 0; crossIx < numCrossPolys; crossIx++)
                {
                    var crossPoly = crossPolygons[crossIx];
                    var rect = crossPoly.rectangle;
                    vertices[totalVerticeIx++] = crossPoly.centerVertex;
                    vertices[totalVerticeIx++] = rect.V0sw;
                    vertices[totalVerticeIx++] = rect.V1nw;
                    vertices[totalVerticeIx++] = rect.V2se;
                    vertices[totalVerticeIx++] = rect.V3ne;

                    int baseVerticeIx = crossIx * PolygonLib.VerticeCountCrossPoly;
                    for (int drawOrderIx = 0; drawOrderIx < NumDrawIxPerCrossPoly; drawOrderIx++)
                    {
                        drawOrder.SetDrawOrder(indexDrawOrderPointer++, CrossQuadIndexDrawOrder[drawOrderIx] + baseVerticeIx);
                    }
                }
            }

            return verticeData;
        }

        public static VerticeDataNormal BuildVDFromPolygons(PolygonsAndTrianglesNormal polygonsAndTriangles)
        {           
            VerticeDataNormal verticeData = new VerticeDataNormal(polygonsAndTriangles.NumPolygons, polygonsAndTriangles.NumTriangles, polygonsAndTriangles.NumCrossPolys);

            VerticeDrawOrderData drawOrder = verticeData.DrawData;
            int totalVerticeIx = 0;
            int indexDrawOrderPointer = 0;

            for (int polyIx = 0; polyIx < polygonsAndTriangles.NumPolygons; polyIx++)
            {
                verticeData.SetVertice(totalVerticeIx, polygonsAndTriangles.GetPolygonVertex0(ref polyIx));
                totalVerticeIx++;
                verticeData.SetVertice(totalVerticeIx, polygonsAndTriangles.GetPolygonVertex1(ref polyIx));
                totalVerticeIx++;
                verticeData.SetVertice(totalVerticeIx, polygonsAndTriangles.GetPolygonVertex2(ref polyIx));
                totalVerticeIx++;
                verticeData.SetVertice(totalVerticeIx, polygonsAndTriangles.GetPolygonVertex3(ref polyIx));
                totalVerticeIx++;

                for (int drawOrderIx = 0; drawOrderIx < NumDrawIxPerPoly; drawOrderIx++)
                {
                    drawOrder.SetDrawOrder(indexDrawOrderPointer, QuadIndexDrawOrder[drawOrderIx] + polyIx * PolygonLib.VerticeCountPolygon);
                    indexDrawOrderPointer++;
                }
            }
            for (int triIx = 0; triIx < polygonsAndTriangles.NumTriangles; triIx++)
            {
                for (int corner = 0; corner < PolygonLib.VerticeCountTriangle; corner++)
                {
                    verticeData.SetVertice(totalVerticeIx, polygonsAndTriangles.GetTriangleVertex(triIx, corner));
                    drawOrder.SetDrawOrder(indexDrawOrderPointer, totalVerticeIx);
                    totalVerticeIx++;
                    indexDrawOrderPointer++;
                }

            }
            return verticeData;
        }

        public static Vector3 CalculateNormals(ref Vector3 vertexA, ref Vector3 vertexB, ref Vector3 vertexC)
        { //vectexA to C is the three corners of the surface triangle
            if (vertexA.Y == vertexB.Y)
            {
                if (vertexA.Y == vertexC.Y)
                {
                    return Vector3.Down;
                }
            }

            //Vector3 SurfaceVec1 = vertexB - vertexA;
            Vector3 SurfaceVec1 = vertexB;
            SurfaceVec1.X -= vertexA.X;
            SurfaceVec1.Y -= vertexA.Y;
            SurfaceVec1.Z -= vertexA.Z;

            Vector3 SurfaceVec2 = vertexC;
            SurfaceVec2.X -= vertexA.X;
            SurfaceVec2.Y -= vertexA.Y;
            SurfaceVec2.Z -= vertexA.Z;
            //Vector3 SurfaceVec2 = vertexC - vertexA;

            Vector3 normal = Vector3.Zero;
            normal.X = (SurfaceVec1.Y * SurfaceVec2.Z) - (SurfaceVec1.Z * SurfaceVec2.Y);
            normal.Y = -((SurfaceVec2.Z * SurfaceVec1.X) - (SurfaceVec2.X * SurfaceVec1.Z));
            normal.Z = (SurfaceVec1.X * SurfaceVec2.Y) - (SurfaceVec1.Y * SurfaceVec2.X);
            normal.Normalize();

            return normal;
        }

        public static AbsVertexAndIndexBuffer BuildVBFromPolygons(PolygonsAndTrianglesColor polygonsAndTriangles)
        {
            IVerticeData verticeData = BuildVDFromPolygons(polygonsAndTriangles);
            VertexAndIndexBuffer result = new VertexAndIndexBuffer(verticeData);
            
            return result;
        }
        public static AbsVertexAndIndexBuffer BuildVBAnimatedFromPolygons(List<PolygonsAndTrianglesColor> polygonsAndTriangles)
        {
            PolygonsAndTrianglesColor polyColl = polygonsAndTriangles[0];
            List<int> numPolys = new List<int> { polyColl.NumPolygons };
            for (int i = 1; i < polygonsAndTriangles.Count; i++)
            {
                polyColl.AddRange(polygonsAndTriangles[i]);
                numPolys.Add(polygonsAndTriangles[i].NumPolygons);
            }
            IVerticeData verticeData = BuildVDFromPolygons(polyColl);
            return new VertexAndIndexBufferAnimated(verticeData, numPolys);
        }

        public static Face[] createFaces(float scale)
        {
            Face[] faces = new Face[(int)CubeFace.NUM];
            float radius = scale * PublicConstants.Half;

            // Define top corners
            Vector3 topCornerTopLeft = new Vector3(radius, -radius, -radius);
            Vector3 topCornerTopRight = new Vector3(-radius, -radius, -radius);
            Vector3 topCornerLowLeft = new Vector3(radius, -radius, radius);
            Vector3 topCornerLowRight = new Vector3(-radius, -radius, radius);

            // Define bottom corners
            Vector3 bottomCornerTopLeft = new Vector3(radius, radius, -radius);
            Vector3 bottomCornerTopRight = new Vector3(-radius, radius, -radius);
            Vector3 bottomCornerLowLeft = new Vector3(radius, radius, radius);
            Vector3 bottomCornerLowRight = new Vector3(-radius, radius, radius);

            // Create faces using the new constructor
            faces[(int)CubeFace.Ynegative] = new Face(
                topCornerTopLeft, topCornerTopRight, topCornerLowLeft, topCornerLowRight,
                new Vector3(0, -1, 0)
            );

            faces[(int)CubeFace.Ypositive] = new Face(
                bottomCornerTopRight, bottomCornerTopLeft, bottomCornerLowRight, bottomCornerLowLeft,
                new Vector3(0, 1, 0)
            );

            faces[(int)CubeFace.Zpositive] = new Face(
                bottomCornerLowRight, bottomCornerLowLeft, topCornerLowRight, topCornerLowLeft,
                new Vector3(0, 0, 1)
            );

            faces[(int)CubeFace.Znegative] = new Face(
                bottomCornerTopLeft, bottomCornerTopRight, topCornerTopLeft, topCornerTopRight,
                new Vector3(0, 0, -1)
            );

            faces[(int)CubeFace.Xnegative] = new Face(
                bottomCornerTopRight, bottomCornerLowRight, topCornerTopRight, topCornerLowRight,
                new Vector3(-1, 0, 0)
            );

            faces[(int)CubeFace.Xpositive] = new Face(
                bottomCornerLowLeft, bottomCornerTopLeft, topCornerLowLeft, topCornerTopLeft,
                new Vector3(1, 0, 0)
            );

            return faces;
        }



    }

    public enum PolygonType
    {
        Color,
        Normal,
        ColorAndNormal
    }

    public enum AssignNormals
    {
        DontAssign,
        AsPlane,
        Idividual,
    }
}