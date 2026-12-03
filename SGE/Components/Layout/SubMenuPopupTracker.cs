using AntDesign.Internal;
using Microsoft.AspNetCore.Components;

namespace SGE.Components.Layout;

// Captura el OverlayTrigger que Ant Design pasa en cascada al contenido de un SubMenu colapsado
// para poder cerrarlo de forma explícita al elegir una opción, navegar o salir con el cursor.
public sealed class SubMenuPopupTracker : ComponentBase, IDisposable
{
    [CascadingParameter(Name = "ParentTrigger")]
    public OverlayTrigger? ParentTrigger { get; set; }

    [Parameter]
    public string SubMenuKey { get; set; } = string.Empty;

    [Parameter]
    public Action<string, OverlayTrigger>? OnRegister { get; set; }

    [Parameter]
    public Action<string, OverlayTrigger>? OnUnregister { get; set; }

    private string _registeredKey = string.Empty;
    private OverlayTrigger? _registeredTrigger;

    protected override void OnParametersSet()
    {
        if (ReferenceEquals(_registeredTrigger, ParentTrigger) && _registeredKey == SubMenuKey)
            return;

        Unregister();

        if (ParentTrigger is not null && !string.IsNullOrEmpty(SubMenuKey))
        {
            _registeredKey = SubMenuKey;
            _registeredTrigger = ParentTrigger;
            OnRegister?.Invoke(_registeredKey, _registeredTrigger);
        }
    }

    public void Dispose()
    {
        Unregister();
    }

    private void Unregister()
    {
        if (_registeredTrigger is not null)
        {
            OnUnregister?.Invoke(_registeredKey, _registeredTrigger);
            _registeredTrigger = null;
            _registeredKey = string.Empty;
        }
    }
}
