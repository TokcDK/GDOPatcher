using Mutagen.Bethesda.Synthesis.Settings;
using Mutagen.Bethesda.WPF.Reflection.Attributes;

[ObjectNameMember(nameof(FileNameWithExtension))]
public class PatcherSettings
{
    [SynthesisSettingName("GDO esp name")]
    [SynthesisTooltip("Name of the Guard dialog overhaul esp file including extension")]
    public string FileNameWithExtension = "Guard Dialogue Overhaul.esp";
}
