using System;
using System.ComponentModel;

namespace AutoService.Enums
{
    [Flags]
    public enum WorkCategory
    {
        None = 0,
        [Description("Техническое обслуживание (ТО)")]
        Maintenance = 1,
        [Description("Ремонт двигателя")]
        EngineRepair = 2,
        [Description("Кузовной ремонт")]
        BodyRepair = 4,
        [Description("Электрика")]
        Electric = 8
    }
}
