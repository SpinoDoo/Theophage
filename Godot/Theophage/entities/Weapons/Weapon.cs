using Godot;
using System.Collections.Generic;


public abstract partial class Weapon : Node3D
{
    
    public abstract int EndingOrder { get; }

    // Normal Attacks
    public abstract void Light(WeaponHolder holder, Vector3 direction);
    public abstract void Heavy(WeaponHolder holder, Vector3 direction);

    // Combo Ending Attacks
    public abstract void EndingL(WeaponHolder holder, Vector3 direction, bool emphasized);
    public abstract void EndingH(WeaponHolder holder, Vector3 direction, bool emphasized);

    protected const float HitboxHeight = 2f;
    private const float TelegraphY = 0.05f;

    public List<WeaponEffect> Effects = new ();

    // Rectangle
    protected static void SetBox(Area3D area, float length, float width)
    {
        ResetArea(area);
        CollisionShape3D shapeNode = area.GetNode<CollisionShape3D>("CollisionShape3D");
        shapeNode.Rotation = Vector3.Zero;
        shapeNode.Scale = Vector3.One;
        shapeNode.Position = new Vector3(length / 2, HitboxHeight / 2, 0);
        if (shapeNode.Shape is BoxShape3D box)
            box.Size = new Vector3(length, HitboxHeight, width);
        else
            shapeNode.Shape = new BoxShape3D { Size = new Vector3(length, HitboxHeight, width) };

        SetTelegraph(area, new PlaneMesh { Size = new Vector2(length, width) },
                     new Vector3(length / 2, TelegraphY, 0));
    }

    // Circle
    protected static void SetCircle(Area3D area, float radius, float distance = 0f)
    {
        ResetArea(area);
        CollisionShape3D shapeNode = area.GetNode<CollisionShape3D>("CollisionShape3D");
        shapeNode.Rotation = Vector3.Zero;
        shapeNode.Scale = Vector3.One;
        shapeNode.Position = new Vector3(distance, HitboxHeight / 2, 0);
        shapeNode.Shape = new CylinderShape3D { Radius = radius, Height = HitboxHeight };
        //long verison
        //CylinderShape3D cylinder = new CylinderShape3D();
        //cylinder.Radius = radius;
        //cylinder.Height = HitboxHeight;
        //shapeNode.Shape = cylinder;


        SetTelegraph(area, new CylinderMesh { TopRadius = radius, BottomRadius = radius, Height = 0.01f },
                     new Vector3(distance, TelegraphY, 0));
    }

    
    protected static void SetHalfCircle(Area3D area, float radius)
    {
        ResetArea(area);
        Vector2[] points = HalfCircle(radius);
        CollisionPolygon3D polygonNode = area.GetNode<CollisionPolygon3D>("CollisionPolygon3D");
        polygonNode.Rotation = new Vector3(-Mathf.Pi / 2, 0, 0);
        polygonNode.Scale = Vector3.One;
        polygonNode.Position = Vector3.Zero;
        polygonNode.Depth = HitboxHeight * 2;
        polygonNode.Polygon = points;

        SetTelegraph(area, FlatPolygonMesh(points), new Vector3(0, TelegraphY, 0));
    }

    // Half Circle
    protected static Vector2[] HalfCircle(float radius, int steps = 16)
    {
        Vector2[] points = new Vector2[steps + 2];
        points[0] = Vector2.Zero;

        for (int i = 0; i <= steps; i++)
        {
            float angle = Mathf.Lerp(-Mathf.Pi / 2, Mathf.Pi / 2, i / (float)steps);
            points[i + 1] = Vector2.FromAngle(angle) * radius;
        }

        return points;
    }

    private static void ResetArea(Area3D area)
    {
        area.Position = Vector3.Zero;
        area.Rotation = Vector3.Zero;
        area.Scale = Vector3.One;
    }

    // Draw Datas
    private static void SetTelegraph(Area3D area, Mesh mesh, Vector3 position)
    {
        MeshInstance3D telegraph = area.GetNodeOrNull<MeshInstance3D>("Telegraph");
        if (telegraph == null)
        {
            telegraph = new MeshInstance3D { Name = "Telegraph" };
            area.AddChild(telegraph);
        }

        telegraph.Mesh = mesh;
        telegraph.Position = position;
        telegraph.Visible = false;
        telegraph.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        telegraph.MaterialOverride = new StandardMaterial3D
        {
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            AlbedoColor = new Color(1, 0.15f, 0.15f, 0),
        };
    }

    
    private static Mesh FlatPolygonMesh(Vector2[] points)
    {
        SurfaceTool surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);

        for (int i = 1; i < points.Length - 1; i++)
        {
            surface.AddVertex(new Vector3(points[0].X, 0, points[0].Y));
            surface.AddVertex(new Vector3(points[i].X, 0, points[i].Y));
            surface.AddVertex(new Vector3(points[i + 1].X, 0, points[i + 1].Y));
        }

        return surface.Commit();
    }
}
