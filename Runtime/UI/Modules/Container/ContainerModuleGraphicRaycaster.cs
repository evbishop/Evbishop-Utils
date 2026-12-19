using Evbishop.Runtime.Inspector;
using Evbishop.Runtime.ModulesSystem;
using System;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

namespace Evbishop.Runtime.UI.Modules.Container
{
    [Serializable]
    [DisplayName("Graphic Raycaster")]
    public class ContainerModuleGraphicRaycaster : ContainerModule, INeedComponent<GraphicRaycaster>
    {
        [field: SerializeField] public GraphicRaycaster Component { get; set; }
        [field: SerializeField, LabelText("Disable GR on hide")] public bool IsDisablingGraphicRaycasterOnHide { get; private set; } = true;
    }
}