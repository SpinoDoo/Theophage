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
        BoxShape3D shape = new BoxShape3D();
        shape.Size = new Vector3(length, HitboxHeight, width);

        PlaneMesh mesh = new PlaneMesh();
        mesh.Size = new Vector2(length, width);

        SetShape(area, shape, length / 2);
        SetTelegraph(area, mesh, length / 2);
    }

    // Circle
    protected static void SetCircle(Area3D area, float radius, float distance = 0f)
    {
        CylinderShape3D shape = new CylinderShape3D();
        shape.Radius = radius;
        shape.Height = HitboxHeight;

        CylinderMesh mesh = new CylinderMesh();
        mesh.TopRadius = radius;
        mesh.BottomRadius = radius;
        mesh.Height = 0.01f;

        SetShape(area, shape, distance);
        SetTelegraph(area, mesh, distance);
    }

    // Half Circle
    protected static void SetHalfCircle(Area3D area, float radius)
    {
        Vector2[] points = HalfCircle(radius);

        area.Transform = Transform3D.Identity;

        CollisionPolygon3D polygonNode = area.GetNode<CollisionPolygon3D>("CollisionPolygon3D");
        polygonNode.Transform = Transform3D.Identity;
        polygonNode.RotationDegrees = new Vector3(-90, 0, 0);
        polygonNode.Depth = HitboxHeight * 2;
        polygonNode.Polygon = points;

        SetTelegraph(area, FlatPolygonMesh(points), 0);
    }

    // Half Circle Points
    private static Vector2[] HalfCircle(float radius)
    {
        List<Vector2> points = new List<Vector2>();
        points.Add(Vector2.Zero);

        for (int angle = -90; angle <= 90; angle += 10)
        {
            Vector2 direction = Vector2.Right.Rotated(Mathf.DegToRad(angle));
            points.Add(direction * radius);
        }

        return points.ToArray();
    }

    // Hitbox Shape
    private static void SetShape(Area3D area, Shape3D shape, float distance)
    {
        area.Transform = Transform3D.Identity;

        CollisionShape3D shapeNode = area.GetNode<CollisionShape3D>("CollisionShape3D");
        shapeNode.Transform = Transform3D.Identity;
        shapeNode.Position = new Vector3(distance, HitboxHeight / 2, 0);
        shapeNode.Shape = shape;
    }

    // Telegraph
    private static void SetTelegraph(Area3D area, Mesh mesh, float distance)
    {
        MeshInstance3D telegraph = area.GetNodeOrNull<MeshInstance3D>("Telegraph");
        if (telegraph == null)
        {
            telegraph = CreateFlatMesh("Telegraph");
            area.AddChild(telegraph);
        }

        telegraph.Mesh = mesh;
        telegraph.Position = new Vector3(distance, TelegraphY, 0);
        telegraph.Visible = false;
    }

    // Flat Mesh
    public static MeshInstance3D CreateFlatMesh(string name)
    {
        StandardMaterial3D material = new StandardMaterial3D();
        material.ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded;
        material.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
        material.CullMode = BaseMaterial3D.CullModeEnum.Disabled;

        MeshInstance3D meshNode = new MeshInstance3D();
        meshNode.Name = name;
        meshNode.Visible = false;
        meshNode.CastShadow = GeometryInstance3D.ShadowCastingSetting.Off;
        meshNode.MaterialOverride = material;

        return meshNode;
    }

    // Polygon Mesh
    private static Mesh FlatPolygonMesh(Vector2[] points)
    {
        List<Vector3> corners = new List<Vector3>();
        foreach (Vector2 point in points)
            corners.Add(new Vector3(point.X, 0, point.Y));

        SurfaceTool surface = new SurfaceTool();
        surface.Begin(Mesh.PrimitiveType.Triangles);
        surface.AddTriangleFan(corners.ToArray());

        return surface.Commit();
    }
}
