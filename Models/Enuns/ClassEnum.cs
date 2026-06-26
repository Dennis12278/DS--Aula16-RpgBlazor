using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace RpgBlazor.Models.Enuns
{
    public enum ClassEnum
    {
        [Display(Name = " ⚔ Cavaleiro")]
        Cavaleiro =1,

        [Display(Name = "🔮 Mago")]
        Mago = 2,

        [Display(Name = "⛪ Clérigo")]
        Clerigo = 3
    }
}