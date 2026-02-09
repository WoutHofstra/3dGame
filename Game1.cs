using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Security.Cryptography.X509Certificates;

namespace _3dGame;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Cube _testCube;
    private Texture2D _pixel;
    private Vector _cameraPosition;
    private float _playerSpeed = 0.5f;
    private Vector2 _cameraDirection;
    private float _sensitivity = 0.05f;
    private float _yaw;
    private float _pitch;
    private Vector2 _screenCenter;
    private int[,] cubeEdges = new int[,]
    {
        {0,1}, {1,2}, {2,3}, {3,0}, // bottom face
        {4,5}, {5,6}, {6,7}, {7,4}, // top face
        {0,4}, {1,5}, {2,6}, {3,7}  // vertical edges
    };
    private bool _drawPoints = false;


    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        CubeTests tests = new CubeTests();
        _testCube = tests.TestCube();
        var platform = Platform.MakePlatform();
        _cameraPosition = new Vector(0, 0, 0);
        _cameraDirection = new Vector2(0, 0);

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);
        IsMouseVisible = false;
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        var keyboard = Keyboard.GetState();
        var mouse = Mouse.GetState();

        if (keyboard.IsKeyDown(Keys.A))
        {
            _cameraPosition.X -= (float)Math.Cos(-_yaw) * _playerSpeed;
            _cameraPosition.Z += (float)Math.Sin(-_yaw) * _playerSpeed;
        }

        if (keyboard.IsKeyDown(Keys.D))
        {
            _cameraPosition.X += (float)Math.Cos(-_yaw) * _playerSpeed;
            _cameraPosition.Z -= (float)Math.Sin(-_yaw) * _playerSpeed;
        }

        if (keyboard.IsKeyDown(Keys.W))
        {
            _cameraPosition.X += (float)Math.Sin(-_yaw) * _playerSpeed;
            _cameraPosition.Z += (float)Math.Cos(-_yaw) * _playerSpeed;
            Console.WriteLine(Math.Cos(_yaw).ToString());
            Console.WriteLine(_cameraPosition.Z);
        }

        if (keyboard.IsKeyDown(Keys.S))
        {
            _cameraPosition.X -= (float)Math.Sin(-_yaw) * _playerSpeed;
            _cameraPosition.Z -= (float)Math.Cos(-_yaw) * _playerSpeed;
        }

        if (keyboard.IsKeyDown(Keys.Space))
            _cameraPosition.Y += _playerSpeed;

        if (keyboard.IsKeyDown(Keys.LeftShift))
            _cameraPosition.Y -= _playerSpeed;

        if (keyboard.IsKeyDown(Keys.Up))
            _pitch -= _sensitivity;

        if (keyboard.IsKeyDown(Keys.Down))
            _pitch += _sensitivity;

        if (keyboard.IsKeyDown(Keys.Right))
            _yaw -= _sensitivity;

        if (keyboard.IsKeyDown(Keys.Left))
            _yaw += _sensitivity;

        _cameraDirection = new Vector2(_yaw, _pitch);

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();

        Vector2[] projectedCube = new Vector2[8];
        for (int i = 0; i < 8; i++)
        {

            Vector relativePosition = new Vector(
                        _testCube.Corners[i].X - _cameraPosition.X,
                        _testCube.Corners[i].Y - _cameraPosition.Y,
                        _testCube.Corners[i].Z - _cameraPosition.Z);

            float cosYaw = (float)Math.Cos(_cameraDirection.X);
            float sinYaw = (float)Math.Sin(_cameraDirection.X);
            float cosPitch = (float)Math.Cos(_cameraDirection.Y);
            float sinPitch = (float)Math.Sin(_cameraDirection.Y);

            float x = relativePosition.X * cosYaw + relativePosition.Z * sinYaw;
            float z = -relativePosition.X * sinYaw + relativePosition.Z * cosYaw;


            float y = relativePosition.Y * cosPitch - z * sinPitch;
            z = relativePosition.Y * sinPitch + z * cosPitch;

            float viewerToScreen = 250f;
            int screenX = (int)(x / z * viewerToScreen);
            int screenY = (int)(-y / z * viewerToScreen);

            var realX = screenX + (GraphicsDevice.Viewport.Width / 2);
            var realY = screenY + (GraphicsDevice.Viewport.Height / 2);

            if (_drawPoints)
            {
                _spriteBatch.Draw(
                    _pixel,
                    new Rectangle(
                        realX,
                        realY,
                        5,
                        5
                    ),
                    Color.Black
                );
            }

            projectedCube[i] = new Vector2(realX, realY);
        }

        for (int e = 0; e < cubeEdges.GetLength(0); e++)
        {
            Vector2 p1 = projectedCube[cubeEdges[e, 0]];
            Vector2 p2 = projectedCube[cubeEdges[e, 1]];
            _spriteBatch.DrawLine(p1, p2, Color.Black, 2f);
        }

        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
