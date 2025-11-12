using UnityEngine.Events;
using Template.BaseClasses;

namespace Template.Utils
{
    public class CommandManager : MonoBehaviourSingleton<CommandManager>
    {
        public UnityEvent OnSettingsChanged;

        public override void Awake()
        {
            base.Awake();

            if (OnSettingsChanged == null)
                OnSettingsChanged = new UnityEvent();
        }
    }
}

