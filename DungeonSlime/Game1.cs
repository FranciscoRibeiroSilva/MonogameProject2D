using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DungeonSlime;

public class Game1 : Game
{
    //gerenciador de dispositivo grafico
    private GraphicsDeviceManager _graphics;
    //lote de sprinte que compacta tudo e manda para desenhar
    private SpriteBatch _spriteBatch;

    public Game1()
    {
        //instancia do video
        _graphics = new GraphicsDeviceManager(this);
        //de onde vem o conteudo
        Content.RootDirectory = "Content";
        _graphics.IsFullScreen = true;
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        // TODO: Add your initialization logic here

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        // TODO: Add your update logic here

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.BlanchedAlmond);

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
