using Microsoft.Xna.Framework.Graphics;
using System.Collections.Generic;
using Terraria;

namespace Redemption.Effects
{
    public class TetragonPrimitive : IPrimitiveShape
    {
        public PrimitiveType GetPrimitiveType => PrimitiveType.TriangleStrip;

        public Vector2 Position { get; set; }
        public float Offset { get; set; }
        public float Rotation { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public Color Color { get; set; }

        public void PrimitiveStructure(out VertexPositionColorTexture[] vertices, out short[] indeces)
        {
            List<VertexPositionColorTexture> vertexList = new();
            List<short> indexList = new();

            //topleft => bottomleft => topright => bottomright
            Vector2 pos = Position + new Vector2(-Width / 2, -Height / 2).RotatedBy(Rotation);
            Vector2 offset = new Vector2(Offset, 0).RotatedBy(Rotation);
            vertexList.Add(new VertexPositionColorTexture(new Vector3(pos + offset, 0), Color, new Vector2(0, 0)));//1

            pos = Position + new Vector2(-Width / 2, Height / 2).RotatedBy(Rotation);
            vertexList.Add(new VertexPositionColorTexture(new Vector3(pos, 0), Color, new Vector2(0, 1)));//2

            pos = Position + new Vector2(Width / 2, -Height / 2).RotatedBy(Rotation);
            offset = new Vector2(Offset, 0).RotatedBy(Rotation);
            vertexList.Add(new VertexPositionColorTexture(new Vector3(pos + offset, 0), Color, new Vector2(1, 0)));//3

            pos = Position + new Vector2(Width / 2, Height / 2).RotatedBy(Rotation);
            vertexList.Add(new VertexPositionColorTexture(new Vector3(pos, 0), Color, new Vector2(1, 1)));//4

            indexList.Add(0);
            indexList.Add(1);
            indexList.Add(2);
            indexList.Add(3);

            vertices = vertexList.ToArray();
            indeces = indexList.ToArray();
        }
    }
}
