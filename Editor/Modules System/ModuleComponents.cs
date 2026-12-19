using Evbishop.Runtime.ModulesSystem;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Evbishop.Editor.ModulesSystem
{
    public static class ModuleComponents
    {
        public const string ModulesField = "_modules";

        public static void Assign(Object target, object module)
        {
            if (target is not Component host)
                return;

            var needs = module.GetType().GetInterfaces()
                .Where(type => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(INeedComponent<>));
            foreach (var need in needs)
            {
                var componentType = need.GetGenericArguments()[0];
                var component = host.GetComponent(componentType);
                if (component == null && !componentType.IsAbstract)
                    component = Undo.AddComponent(host.gameObject, componentType);
                if (component != null)
                    need.GetProperty(nameof(INeedComponent<Component>.Component)).SetValue(module, component);
            }
        }
    }
}
