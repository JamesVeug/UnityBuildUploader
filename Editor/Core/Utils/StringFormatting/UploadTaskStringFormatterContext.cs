namespace Wireframe
{
    public class UploadTaskStringFormatterContext : Context
    {
        private readonly IContextContainer _container;

        public UploadTaskStringFormatterContext(IContextContainer container)
        {
            this._container = container;
            AddCommand(TASK_PROFILE_NAME_KEY, () => _container.UploadName);
            AddCommand(TASK_DESCRIPTION_KEY, DescriptionWithPrefix);
            AddCommand(TASK_DESCRIPTION_NO_PREFIX_KEY, () => _container.UploadDescription);
            AddCommand(TASK_STATUS_KEY, () => _container.UploadStatus);
        }

        private string DescriptionWithPrefix()
        {
            string prefix = BuildUploaderProjectSettings.Instance.DescriptionPrefix;
            if (string.IsNullOrEmpty(prefix))
                return _container.UploadDescription;
            else
                return prefix.Trim() + " " + _container.UploadDescription;
        }

        public override bool TryFormatKeyLocally(string key, out string value)
        {
            if (base.TryFormatKeyLocally(key, out value))
            {
                return true;
            }
            
            foreach (UploadConfig config in _container.UploadConfigs)
            {
                if (config.Context.TryFormatKeyLocally(key, out value))
                {
                    return true;
                }
            }
            
            foreach (UploadConfig.UploadActionData action in _container.Actions)
            {
                if (action.WhenToExecute != UploadConfig.UploadActionData.UploadCompleteStatus.Never &&
                    action.UploadAction != null)
                {
                    if (action.UploadAction.Context.TryFormatKeyLocally(key, out value))
                    {
                        return true;
                    }
                }
            }
            
            value = null;
            return false;
        }
    }
}