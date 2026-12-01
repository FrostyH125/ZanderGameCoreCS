using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ZanderGameCoreCS.Monogame.Graphics;

public readonly struct Sprite
{
    public readonly Rectangle SourceRect;

    public Sprite(int x, int y, int width, int height) {
        SourceRect = new(x, y, width, height);
    }

    public void Draw(SpriteBatch spriteBatch, Texture2D texture, Vector2 position)
    {
        spriteBatch.Draw(texture, position, SourceRect, Color.White);
    }
}