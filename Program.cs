using Raylib_CsLo;
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Swift;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

class Program
{
    const int gWindowWidth = 640;
    const int gWindowHeight = 800;
    const string gWindowTitle = "Plane Wars";
    const int gTargetFPS = 60;
    static void Main()
    {
        //Initialize
        Raylib.InitWindow(gWindowWidth, gWindowHeight, gWindowTitle);
        Raylib.SetTargetFPS(gTargetFPS);

        //Some variables
        string CurrentDirectory = AppDomain.CurrentDomain.BaseDirectory;
        Plane plane = new Plane();
        Enemies enemies = new Enemies();
        Texture bulletTexture = new Texture();
        Texture enemyTexture = new Texture();
        float createBulletTimer = 0f;
        float createBulletInterval = 0.25f;
        float createEnemyTimer = 0f;
        float createEnemyInterval = 1f;
        int score = 0;
        bool gameover = false;

        //Load resources
        plane.LoadTextureFromFile(CurrentDirectory + "res/img/plane.png");
        bulletTexture = Raylib.LoadTexture(CurrentDirectory + "res/img/bullet.png");
        enemyTexture = Raylib.LoadTexture(CurrentDirectory + "res/img/enemy.png");

        //Game Initialize
        plane.SetXY((gWindowWidth - plane.Rec.width) / 2, (gWindowHeight - plane.Rec.height) / 2);
        plane.SetXYSpeed(3d, 3d);
        plane.lives = 5;

        //Main loop 
        while (!Raylib.WindowShouldClose())
        {
            if (!gameover)
            {
                if (plane.lives <= 0)
                {
                    gameover = true;
                }
                createBulletTimer += Raylib.GetFrameTime();
                createEnemyTimer += Raylib.GetFrameTime();

                if (createBulletTimer > createBulletInterval)
                {
                    plane.CreateBullet(bulletTexture);
                    createBulletTimer = 0f;
                }

                if (createEnemyTimer > createEnemyInterval)
                {
                    enemies.CreateEnemy(enemyTexture, gWindowWidth);
                    createEnemyTimer = 0f;
                }

                if (Raylib.IsKeyDown(KeyboardKey.KEY_UP)) plane.UMove = true;
                if (Raylib.IsKeyDown(KeyboardKey.KEY_DOWN)) plane.DMove = true;
                if (Raylib.IsKeyDown(KeyboardKey.KEY_LEFT)) plane.LMove = true;
                if (Raylib.IsKeyDown(KeyboardKey.KEY_RIGHT)) plane.RMove = true;

                if (!Raylib.IsKeyDown(KeyboardKey.KEY_UP) || plane.PosY <= 0) plane.UMove = false;
                if (!Raylib.IsKeyDown(KeyboardKey.KEY_DOWN) || plane.PosY + plane.Rec.width >= gWindowHeight) plane.DMove = false;
                if (!Raylib.IsKeyDown(KeyboardKey.KEY_LEFT) || plane.PosX <= 0) plane.LMove = false;
                if (!Raylib.IsKeyDown(KeyboardKey.KEY_RIGHT) || plane.PosX + plane.Rec.width >= gWindowWidth) plane.RMove = false;

                plane.Move();
                plane.MoveBullets();
                plane.DeleteBullets();

                foreach (var enemy in enemies.objects)
                {
                    enemy.MoveBullets();
                    enemy.DeleteEnemyBullets(gWindowHeight);
                    if (enemy.lives <= 0) continue;
                    enemy.Move();
                    enemy.CreateEnemyBulletTimer += Raylib.GetFrameTime();
                    if (enemy.CreateEnemyBulletTimer > enemy.CreateEnemyBulletInterval)
                    {
                        enemy.CreateEnemyBullet(bulletTexture);
                        enemy.CreateEnemyBulletTimer = 0f;
                    }
                }
                enemies.DeleteEnemy(gWindowHeight);

                foreach (var enemy in enemies.objects)
                {
                    foreach (var bullet in enemy.bullets.objects)
                    {
                        if (GameObject.CheckGameObjectCollision(plane, bullet))
                        {
                            int index = enemy.bullets.objects.FindIndex(tBullet => tBullet == bullet);
                            enemy.bullets.objects[index].used = true;
                            plane.lives--;
                        }
                    }
                    if (enemy.lives <= 0) continue;
                    foreach (var bullet in plane.bullets.objects)
                    {
                        if (enemy.lives <= 0) break;
                        if (GameObject.CheckGameObjectCollision(enemy, bullet))
                        {
                            int index = enemies.objects.FindIndex(tEnemy => tEnemy == enemy);
                            enemies.objects[index].lives--;
                            int index2 = plane.bullets.objects.FindIndex(tBullet => tBullet == bullet);
                            plane.bullets.objects[index2].used = true;
                            score++;
                        }
                    }
                    if (GameObject.CheckGameObjectCollision(enemy, plane))
                    {
                        int index = enemies.objects.FindIndex(tEnemy => tEnemy == enemy);
                        enemies.objects[index].lives--;
                        plane.lives--;
                        score++;
                    }
                }

                Raylib.BeginDrawing();
                Raylib.ClearBackground(new Color(0, 0, 0, 255));

                plane.Render();
                plane.bullets.Render();
                enemies.Render();
                enemies.HandleLivesLessThanZero();
                Raylib.DrawText("lives:" + Convert.ToString(plane.lives), 0, 0, 32, new Color(255, 255, 255, 255));
                Raylib.DrawText("score:" + Convert.ToString(score), 0, 32, 32, new Color(255, 255, 255, 255));

                foreach (var enemy in enemies.objects)
                {
                    enemy.bullets.Render();
                }
                Raylib.EndDrawing();
            }
            else
            {
                Raylib.BeginDrawing();
                Raylib.ClearBackground(new Color(0, 0, 0, 255));
                Raylib.DrawText("Game Over", 80, gWindowHeight / 2 - 50, 100, new Color(0, 255, 255, 255));
                Raylib.DrawText("Your score:" + Convert.ToString(score), 80, gWindowHeight / 2 + 50, 50, new Color(0, 255, 255, 255));
                Raylib.DrawText("Press space key to exit...", 80, gWindowHeight / 2 + 100, 30, new Color(0, 255, 255, 255));
                Raylib.EndDrawing();
                if (Raylib.IsKeyPressed(KeyboardKey.KEY_SPACE))
                {
                    break;
                }
            }
        }
        Raylib.CloseWindow();
    }
}

class GameObject
{
    protected Texture mTexture = new Texture();
    protected Rectangle mRec = new Rectangle(0, 0, 0, 0);
    protected double mPosX;
    protected double mPosY;
    protected double mXSpeed;
    protected double mYSpeed;
    protected bool MOVE_UP;
    protected bool MOVE_LEFT;
    protected bool MOVE_RIGHT;
    protected bool MOVE_DOWN;
    public void LoadTextureFromFile(string filepath)
    {
        mTexture = Raylib.LoadTexture(filepath);
        mRec = new Rectangle(0, 0, mTexture.width, mTexture.height);
    }

    public void SetTexture(Texture texture)
    {
        mTexture = texture;
    }

    public void SetXY(double newX, double newY)
    {
        mPosX = newX;
        mPosY = newY;
        mRec.X = Convert.ToInt32(mPosX);
        mRec.Y = Convert.ToInt32(mPosY);
    }

    public void SetXYSpeed(double newXSpeed, double newYSpeed)
    {
        mXSpeed = newXSpeed;
        mYSpeed = newYSpeed;
    }

    public void Move()
    {
        if (MOVE_LEFT) mPosX -= mXSpeed;
        if (MOVE_RIGHT) mPosX += mXSpeed;
        if (MOVE_UP) mPosY -= mYSpeed;
        if (MOVE_DOWN) mPosY += mYSpeed;
        mRec.x = Convert.ToSingle(mPosX);
        mRec.y = Convert.ToSingle(mPosY);
    }

    public void Render()
    {
        Raylib.DrawTexture(mTexture, Convert.ToInt32(mPosX), Convert.ToInt32(mPosY), new Color(255, 255, 255, 255));
    }

    public bool UMove
    {
        get
        {
            return MOVE_UP;
        }
        set
        {
            MOVE_UP = value;
        }
    }

    public bool LMove
    {
        get
        {
            return MOVE_LEFT;
        }
        set
        {
            MOVE_LEFT = value;
        }
    }
    public bool RMove
    {
        get
        {
            return MOVE_RIGHT;
        }
        set
        {
            MOVE_RIGHT = value;
        }
    }
    public bool DMove
    {
        get
        {
            return MOVE_DOWN;
        }
        set
        {
            MOVE_DOWN = value;
        }
    }
    public Rectangle Rec
    {
        get
        {
            return mRec;
        }
        set
        {
            mRec = value;
        }
    }

    public double PosX
    {
        get
        {
            return mPosX;
        }
        set
        {
            mPosX = value;
        }
    }

    public double PosY
    {
        get
        {
            return mPosY;
        }
        set
        {
            mPosY = value;
        }
    }

    public static bool CheckGameObjectCollision(GameObject A, GameObject B)
    {
        return Raylib.CheckCollisionRecs(A.Rec, B.Rec);
    }
}

class GameObjectGroup<SpecificObject> where SpecificObject : GameObject
{
    protected List<SpecificObject> mObjects = new List<SpecificObject>();

    public List<SpecificObject> objects
    {
        get
        {
            return mObjects;
        }
    }

    public void Render()
    {
        foreach (var tmp_obj in mObjects)
        {
            tmp_obj.Render();
        }
    }

    public static bool CheckGameObjectGroupCollision<tSpecificObject>(GameObject obj, GameObjectGroup<tSpecificObject> objgrp) where tSpecificObject : GameObject
    {
        foreach (var tmp_obj in objgrp.objects)
        {
            if (GameObject.CheckGameObjectCollision(obj, tmp_obj)) return true;
        }
        return false;
    }
}

class Plane : GameObject
{
    protected GameObjectGroup<Bullet> mBullets = new GameObjectGroup<Bullet>();
    protected int mLives = 0;
    public GameObjectGroup<Bullet> bullets
    {
        get
        {
            return mBullets;
        }
    }

    public void CreateBullet(Texture bulletTexture)
    {
        Bullet bullet = new Bullet();
        bullet.SetTexture(bulletTexture);
        bullet.Rec = new Rectangle(0, 0, bulletTexture.width, bulletTexture.height);
        bullet.SetXY(mPosX + mTexture.width / 2, mPosY);
        bullet.SetXYSpeed(0, 5d);
        bullet.UMove = true;
        mBullets.objects.Add(bullet);
    }

    public void MoveBullets()
    {
        foreach (var bullet in mBullets.objects)
        {
            bullet.Move();
        }
    }

    public void DeleteBullets()
    {
        mBullets.objects.RemoveAll(bullet => bullet.PosY < 0 || bullet.used);
    }

    public int lives
    {
        get
        {
            return mLives;
        }
        set
        {
            mLives = value;
        }
    }
}

class Bullet : GameObject
{
    bool mUsed = false;
    public bool used
    {
        get
        {
            return mUsed;
        }
        set
        {
            mUsed = value;
        }
    }
}

class Enemy : Plane
{
    public float CreateEnemyBulletTimer = 0f;
    public float CreateEnemyBulletInterval = 0.5f;
    public void CreateEnemyBullet(Texture bulletTexture)
    {
        Bullet bullet = new Bullet();
        bullet.SetTexture(bulletTexture);
        bullet.Rec = new Rectangle(0, 0, bulletTexture.width, bulletTexture.height);
        bullet.SetXY(mPosX + mTexture.width / 2, mPosY + mTexture.height);
        bullet.SetXYSpeed(0, 5d);
        bullet.DMove = true;
        mBullets.objects.Add(bullet);
    }
    public void DeleteEnemyBullets(int windowHeight)
    {
        mBullets.objects.RemoveAll(bullet => bullet.PosY > windowHeight || bullet.used);
    }
}

class Enemies : GameObjectGroup<Enemy>
{
    public void CreateEnemy(Texture enemyTexture, int windowWidth)
    {
        Random random = new Random();
        Enemy enemy = new Enemy();
        enemy.SetTexture(enemyTexture);
        enemy.Rec = new Rectangle(0, 0, enemyTexture.width, enemyTexture.height);
        enemy.SetXY(random.Next(0, windowWidth - enemyTexture.width), -enemyTexture.height);
        enemy.SetXYSpeed(0, 3d);
        enemy.DMove = true;
        mObjects.Add(enemy);
        enemy.lives = 1;
    }

    public void DeleteEnemy(int windowHeight)
    {
        mObjects.RemoveAll(enemy => enemy.PosY > windowHeight);
    }

    public void HandleLivesLessThanZero()
    {
        for (int i = 0; i < mObjects.Count; i++)
        {
            if (mObjects[i].lives <= 0)
            {
                mObjects[i].SetTexture(new Texture());
            }
        }
    }
}