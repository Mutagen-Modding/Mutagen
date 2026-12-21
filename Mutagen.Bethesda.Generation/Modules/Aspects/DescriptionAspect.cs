using Loqui.Generation;
using Mutagen.Bethesda.Plugins.Aspects;
using Mutagen.Bethesda.Strings;
using Noggog.StructuredStrings.CSharp;
using StringType = Mutagen.Bethesda.Generation.Fields.StringType;

namespace Mutagen.Bethesda.Generation.Modules.Aspects;

public class DescriptionAspect : AspectFieldInterfaceDefinition
{
    public DescriptionAspect()
        : base(
            "IHasDescription",
            AspectSubInterfaceDefinition.Factory(
                nameof(IHasDescription),
                (_, f) => Test(f, translated: null, nullable: true)),
            AspectSubInterfaceDefinition.Factory(
                nameof(IHasDescriptionRequired),
                (_, f) => Test(f, translated: null, nullable: null)),
            AspectSubInterfaceDefinition.Factory(
                nameof(ITranslatedDescription),
                (_, f) => Test(f, translated: true, nullable: true)),
            AspectSubInterfaceDefinition.Factory(
                nameof(ITranslatedDescriptionRequired),
                (_, f) => Test(f, translated: true, nullable: null)))
    {
        FieldActions = new()
        {
            new(LoquiInterfaceType.Direct, _ => "Description", (o, tg, sb) =>
            {
                if (tg is not StringType descField) throw new ArgumentException("Description is not a String", nameof(tg));
                var isTransl = descField.Translated.HasValue;

                if (isTransl)
                {
                    if (descField.Nullable)
                    {
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine("string IHasDescriptionRequiredGetter.Description => this.Description?.String ?? string.Empty;");
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine("string? IHasDescriptionGetter.Description => this.Description?.String;");
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine($"{nameof(ITranslatedStringGetter)}? {nameof(ITranslatedDescriptionGetter)}.Description => this.Description;");
                    }
                    else
                    {
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine($"{nameof(ITranslatedStringGetter)} {nameof(ITranslatedDescriptionRequiredGetter)}.Description => this.Description ?? {nameof(TranslatedString)}.Empty;");
                    }

                    if (descField.IsNullable)
                    {
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine($"{nameof(ITranslatedStringGetter)} {nameof(ITranslatedDescriptionRequiredGetter)}.Description => this.Description ?? string.Empty;");
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine($"string? {nameof(IHasDescription)}.Description");
                        using (sb.CurlyBrace())
                        {
                            sb.AppendLine("get => this.Description?.String;");
                            sb.AppendLine("set => this.Description = value;");
                        }
                    }
                    else
                    {
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine("string IHasDescriptionRequiredGetter.Description => this.Description?.String ?? string.Empty;");
                    }

                    sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                    sb.AppendLine("string IHasDescriptionRequired.Description");
                    using (sb.CurlyBrace())
                    {
                        sb.AppendLine("get => this.Description?.String ?? string.Empty;");
                        sb.AppendLine("set => this.Description = value;");
                    }
                    sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                    sb.AppendLine($"{nameof(TranslatedString)} {nameof(ITranslatedDescriptionRequired)}.Description");
                    using (sb.CurlyBrace())
                    {
                        sb.AppendLine("get => this.Description ?? string.Empty;");
                        sb.AppendLine("set => this.Description = value;");
                    }
                }
                else if (descField.Nullable)
                {
                    sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                    sb.AppendLine("string IHasDescriptionRequiredGetter.Description => this.Description ?? string.Empty;");
                    sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                    sb.AppendLine("string IHasDescriptionRequired.Description");
                    using (sb.CurlyBrace())
                    {
                        sb.AppendLine("get => this.Description ?? string.Empty;");
                        sb.AppendLine("set => this.Description = value;");
                    }
                }
            }),
            new(LoquiInterfaceType.IGetter, _ => "Description", (o, tg, sb) =>
            {
                if (tg is not StringType descField) throw new ArgumentException("Description is not a String", nameof(tg));
                var isTransl = descField.Translated.HasValue;
                if (isTransl)
                {
                    sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                    sb.AppendLine("string IHasDescriptionRequiredGetter.Description => this.Description?.String ?? string.Empty;");
                    if (descField.Nullable)
                    {
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine("string? IHasDescriptionGetter.Description => this.Description?.String;");
                        sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                        sb.AppendLine($"{nameof(ITranslatedStringGetter)} {nameof(ITranslatedDescriptionRequiredGetter)}.Description => this.Description ?? {nameof(TranslatedString)}.Empty;");
                    }
                }
                else if (descField.Nullable)
                {
                    sb.AppendLine("[DebuggerBrowsable(DebuggerBrowsableState.Never)]");
                    sb.AppendLine("string IHasDescriptionRequiredGetter.Description => this.Description ?? string.Empty;");
                }
            })
        };
    }

    public static bool Test(Dictionary<string, TypeGeneration> allFields, bool? translated, bool? nullable) =>
        allFields.TryGetValue("Description", out var field)
        && field is StringType str
        && (nullable == null || str.Nullable == nullable.Value)
        && (translated == null || str.Translated.HasValue == translated.Value);
}
