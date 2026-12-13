using System.ComponentModel;

namespace AutoService.Enums
{
    public enum Qualification
    {
        [Description("Ученик")]
        Apprentice,

        [Description("Младший специалист")]
        Junior,

        [Description("Средний специалист")]
        Middle,

        [Description("Старший специалист")]
        Senior
    }
}
