using System;


namespace EventEase.Services
{
    // lightweight session state
    public class SessionState
    {
        public string CurrentUserName { get; private set; }
        public bool IsLoggedIn => !string.IsNullOrEmpty(CurrentUserName);


        public event Action OnChange;


        public void SetUser(string name)
        {
            CurrentUserName = name;
            NotifyStateChanged();
        }


        public void Clear()
        {
            CurrentUserName = null;
            NotifyStateChanged();
        }


        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
