using NUnit.Framework;

namespace Wireframe.UnitTest
{
    /// <summary>
    /// The format string dropdown edits the text field through EditorGUI's recycled text editor, which
    /// it reaches by reflection.
    /// </summary>
    [Category("BuildUploader.Core")]
    public class FormatStringAutocompleteTests
    {
        [Test]
        public void FindsEditorGUIsRecycledTextEditor()
        {
            Assert.IsNotNull(FormatStringAutocompleteTextArea.GetActiveTextEditor(),
                "EditorGUI.s_RecycledEditor was not found, so picking a suggestion can't move the cursor after it");
        }

        [Test]
        public void PickedSuggestionReplacesOnlyItsTokenAfterTheDropdownCloses()
        {
            const string before = "Hello world ";
            const string after = " and more";
            const string token = "{gitCommitMess";
            FormatStringAutocompleteTextArea field = new FormatStringAutocompleteTextArea("test");
            Assert.IsTrue(field.OpenAt(before + token + after, (before + token).Length, new Context()));

            // Clicking a suggestion closes the dropdown before the text is replaced.
            field.PickSuggestion(0);
            field.ForceClose();
            string result = field.ApplyPendingSelection(before + token + after);

            StringAssert.StartsWith(before + "{gitCommitMessage", result);
            StringAssert.EndsWith("}" + after, result);
        }

        [Test]
        public void PickedSuggestionLeavesTextThatNoLongerHasItsToken()
        {
            FormatStringAutocompleteTextArea field = new FormatStringAutocompleteTextArea("test");
            Assert.IsTrue(field.OpenAt("Hello {git", "Hello {git".Length, new Context()));

            field.PickSuggestion(0);

            Assert.AreEqual("Hi", field.ApplyPendingSelection("Hi"));
        }
    }
}
