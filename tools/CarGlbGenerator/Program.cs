using System.Numerics;
using SharpGLTF.Geometry;
using SharpGLTF.Geometry.VertexTypes;
using SharpGLTF.Materials;
using SharpGLTF.Scenes;
using SharpGLTF.Schema2;
using VERTEX = SharpGLTF.Geometry.VertexTypes.VertexPosition;

namespace AeroLab.Tools.CarGlbGenerator;

/// <summary>Writes a simple open-wheel-style GLB (metres) for Flow wireframe projection. Output is CC0 — same license as this repo tooling.</summary>
internal static class Program
{
    private static int Main(string[] args)
    {
        string outPath = Path.GetFullPath(args.Length > 0
            ? args[0]
            : Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "src", "AeroLab.App", "Assets", "Models", "f1_style_car.glb"));

        string? dir = Path.GetDirectoryName(outPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var paint = new MaterialBuilder()
            .WithDoubleSide(true)
            .WithMetallicRoughnessShader()
            .WithChannelParam(KnownChannel.BaseColor, KnownProperty.RGBA, new Vector4(0.78f, 0.78f, 0.82f, 1));

        var mesh = new MeshBuilder<VERTEX>("open_wheel_car");
        var prim = mesh.UsePrimitive(paint);

        void AddBox(Vector3 center, Vector3 half)
        {
            Vector3 hx = new(half.X, 0, 0);
            Vector3 hy = new(0, half.Y, 0);
            Vector3 hz = new(0, 0, half.Z);

            VERTEX V(Vector3 p) => new VERTEX(p);

            Vector3[] c =
            [
                center - hx - hy - hz, center + hx - hy - hz, center + hx + hy - hz, center - hx + hy - hz,
                center - hx - hy + hz, center + hx - hy + hz, center + hx + hy + hz, center - hx + hy + hz,
            ];

            void Q(int a, int b, int cIdx, int d) =>
                prim.AddQuadrangle(V(c[a]), V(c[b]), V(c[cIdx]), V(c[d]));

            Q(0, 1, 2, 3);
            Q(5, 4, 7, 6);
            Q(4, 0, 3, 7);
            Q(1, 5, 6, 2);
            Q(0, 4, 5, 1);
            Q(3, 2, 6, 7);
        }

        void AddWheelPrism(Vector3 center, float radius, float halfWidth, int segments, Vector3 axisU, Vector3 axisV)
        {
            if (segments < 3)
                return;

            axisU = Vector3.Normalize(axisU);
            axisV = Vector3.Normalize(axisV);
            Vector3 axisW = Vector3.Normalize(Vector3.Cross(axisU, axisV));
            axisV = Vector3.Normalize(Vector3.Cross(axisW, axisU));

            var ring = new Vector3[segments];
            double step = Math.PI * 2 / segments;
            for (int i = 0; i < segments; i++)
            {
                float a = (float)(step * i);
                ring[i] = center + axisU * (MathF.Cos(a) * radius) + axisV * (MathF.Sin(a) * radius);
            }

            for (int i = 0; i < segments; i++)
            {
                int j = (i + 1) % segments;
                Vector3 p0 = ring[i] - axisW * halfWidth;
                Vector3 p1 = ring[j] - axisW * halfWidth;
                Vector3 p2 = ring[j] + axisW * halfWidth;
                Vector3 p3 = ring[i] + axisW * halfWidth;
                prim.AddQuadrangle(new VERTEX(p0), new VERTEX(p1), new VERTEX(p2), new VERTEX(p3));
            }
        }

        // Main tub + nose (+X forward, Z up).
        AddBox(center: new Vector3(0, 0, 0.42f), half: new Vector3(2.4f, 0.65f, 0.38f));
        AddBox(center: new Vector3(1.85f, 0, 0.35f), half: new Vector3(0.55f, 0.35f, 0.22f));
        AddBox(center: new Vector3(-1.35f, 0, 0.48f), half: new Vector3(0.35f, 0.55f, 0.12f));

        AddBox(center: new Vector3(-0.15f, 0.85f, 0.25f), half: new Vector3(1.1f, 0.35f, 0.18f));
        AddBox(center: new Vector3(-0.15f, -0.85f, 0.25f), half: new Vector3(1.1f, 0.35f, 0.18f));

        AddBox(center: new Vector3(2.55f, 0, 0.12f), half: new Vector3(0.08f, 0.95f, 0.05f));

        AddBox(center: new Vector3(-2.45f, 0, 0.55f), half: new Vector3(0.06f, 0.85f, 0.08f));

        float wheelR = 0.36f;
        float wheelW = 0.28f;
        AddWheelPrism(center: new Vector3(1.65f, 1.05f, wheelR), radius: wheelR, halfWidth: wheelW * 0.5f, segments: 14,
            axisU: Vector3.UnitX, axisV: Vector3.UnitZ);
        AddWheelPrism(center: new Vector3(1.65f, -1.05f, wheelR), radius: wheelR, halfWidth: wheelW * 0.5f, segments: 14,
            axisU: Vector3.UnitX, axisV: Vector3.UnitZ);
        AddWheelPrism(center: new Vector3(-1.35f, 1.08f, wheelR), radius: wheelR, halfWidth: wheelW * 0.5f, segments: 14,
            axisU: Vector3.UnitX, axisV: Vector3.UnitZ);
        AddWheelPrism(center: new Vector3(-1.35f, -1.08f, wheelR), radius: wheelR, halfWidth: wheelW * 0.5f, segments: 14,
            axisU: Vector3.UnitX, axisV: Vector3.UnitZ);

        var scene = new SceneBuilder();
        scene.AddRigidMesh(mesh, Matrix4x4.Identity);

        ModelRoot model = scene.ToGltf2();
        model.SaveGLB(outPath);
        Console.WriteLine($"Wrote {outPath}");
        return 0;
    }
}
