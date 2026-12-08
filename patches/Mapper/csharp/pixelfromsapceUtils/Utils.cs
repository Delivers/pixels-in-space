using System.Linq;
using System.Text;
using Stride.Engine;
using Stride.Rendering;
using VL.Core.Import;


namespace Main;

public static class EntityDebug
{
    /// <summary>Lists an entity with its children, components, meshes and materials as text.</summary>
    public static string EntityInfo(Entity input)
    {
        if (input == null)
            return "KEINE ENTITY (null)";

        var sb = new StringBuilder();

        // climb up to see in which scene this entity really lives
        var root = input;
        while (root.Transform.Parent != null)
            root = root.Transform.Parent.Entity;
        sb.AppendLine(root.Scene != null ? "Szene: ja, Id " + root.Scene.Id : "Szene: KEINE");
        sb.AppendLine(root != input ? "Parent: " + input.Transform.Parent.Entity.Name : "Parent: keiner");

        Write(sb, input, 0);
        return sb.ToString();
    }

    static void Write(StringBuilder sb, Entity entity, int depth)
    {
        var pad = new string(' ', depth * 4);
        sb.AppendLine(pad + "Entity \"" + entity.Name + "\"  Position " + entity.Transform.WorldMatrix.TranslationVector);

        foreach (var component in entity.Components)
        {
            if (component is ModelComponent model)
                WriteModel(sb, model, pad + "  - ");
            else if (component is LightComponent light)
                sb.AppendLine(pad + "  - Licht: " + light.Type?.GetType().Name + ", Intensity " + light.Intensity + ", Enabled " + light.Enabled);
            else if (component is not TransformComponent)
                sb.AppendLine(pad + "  - " + component.GetType().Name);
        }

        foreach (var child in entity.Transform.Children)
            Write(sb, child.Entity, depth + 1);
    }

    static void WriteModel(StringBuilder sb, ModelComponent component, string pad)
    {
        sb.AppendLine(pad + "Modell: Enabled " + component.Enabled + ", Schatten " + component.IsShadowCaster + ", RenderGroup " + component.RenderGroup);

        if (component.Model == null)
        {
            sb.AppendLine(pad + "  KEIN MODEL (null)");
            return;
        }

        foreach (var mesh in component.Model.Meshes)
        {
            var elements = mesh.Draw?.VertexBuffers?.SelectMany(b => b.Declaration.VertexElements).Select(e => e.SemanticName + e.SemanticIndex);
            sb.AppendLine(pad + "  Mesh: DrawCount " + mesh.Draw?.DrawCount + ", Material-Index " + mesh.MaterialIndex + ", Daten " + (elements != null ? string.Join(" ", elements) : "KEINE"));

            var material = component.GetMaterial(mesh.MaterialIndex);
            if (material == null)
                sb.AppendLine(pad + "    KEIN MATERIAL (null)");
            else
                sb.AppendLine(pad + "    Material #" + material.GetHashCode() + ", Passes " + material.Passes.Count
                    + ", transparent " + material.Passes.Any(p => p.HasTransparency)
                    + ", braucht Licht " + material.Passes.Any(p => p.IsLightDependent));
        }
    }
}