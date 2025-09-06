using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xna.Framework;

namespace CollisionExample.Collisions
{
    /// <summary>
    /// A bounding rectangle for collision detection
    /// </summary>
    public struct BoundingRectangle
    {
        /// <summary>
        /// The X position of the rectangle
        /// </summary>
        public float X;

        /// <summary>
        /// The Y position of the rectangle
        /// </summary>
        public float Y;

        /// <summary>
        /// The width of the rectangle
        /// </summary>
        public float Width;

        /// <summary>
        /// The height of the rectangle
        /// </summary>
        public float Height;

        /// <summary>
        /// The X position of the left edge of the rectangle
        /// </summary>
        public float Left => X;

        /// <summary>
        /// The X position of the right edge of the rectangle
        /// </summary>
        public float Right => X + Width;

        /// <summary>
        /// The Y position of the top edge of the rectangle
        /// </summary>
        public float Top => Y;

        /// <summary>
        /// The Y position of the bottom edge of the rectangle
        /// </summary>
        public float Bottom => Y + Height;

        /// <summary>
        /// Constructs a new bounding rectangle
        /// </summary>
        /// <param name="x">The X position of the rectangle</param>
        /// <param name="y">The Y position of the rectangle</param>
        /// <param name="width">The width of the rectangle</param>
        /// <param name="height">The height of the rectangle</param>
        public BoundingRectangle(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Constructs a new bounding rectangle
        /// </summary>
        /// <param name="position">The X and Y positions for the rectangle</param>
        /// <param name="width">The width of the rectangle</param>
        /// <param name="height">The height of the rectangle</param>
        public BoundingRectangle(Vector2 position, float width, float height)
        {
            X = position.X;
            Y = position.Y;
            Width = width;
            Height = height;
        }

        /// <summary>
        /// Tests for a collision between this and another bounding rectangle
        /// </summary>
        /// <param name="other">The other bounding rectangle</param>
        /// <returns>True for collision, false otherwise</returns>
        public bool CollidesWith(BoundingRectangle other)
        {
            return CollisionHelper.Collides(this, other);
        }

        /// <summary>
        /// Tests for a collision between this and a bounding circle
        /// </summary>
        /// <param name="other">The bounding circle</param>
        /// <returns>True for collision, false otherwise</returns>
        public bool CollidesWith(BoundingCircle other)
        {
            return CollisionHelper.Collides(other, this);
        }
    }
}
