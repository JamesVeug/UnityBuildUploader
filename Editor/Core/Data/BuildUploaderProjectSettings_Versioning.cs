using UnityEditor;
using UnityEngine;

namespace Wireframe
{
    public partial class BuildUploaderProjectSettings
    {
        private const int CurrentVersion = 2;

        private void Upgrade()
        {
            if (Version < 2)
            {
                CopyDefaultDescriptionToPrefix();
            }

            Version = CurrentVersion;
        }

        /// <summary>
        /// Before the Description Prefix, the version went in each user's Default Description in Preferences
        /// (v{version} - ), shared by all their projects. If the user who updates the package had changed theirs, it
        /// becomes this project's prefix so uploads keep the same text. It's left alone for projects still on an older
        /// version of the package.
        /// </summary>
        private void CopyDefaultDescriptionToPrefix()
        {
            const string oldDefaultDescriptionKey = "BuildUploader_DefaultDescriptionFormat";
            if (EditorPrefs.HasKey(oldDefaultDescriptionKey))
            {
                DescriptionPrefix = EditorPrefs.GetString(oldDefaultDescriptionKey);
                Debug.LogWarning("[Build Uploader] Description has been moved to the DescriptionPrefix");
            }
        }
    }
}
