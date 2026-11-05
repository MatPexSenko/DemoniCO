using UnityEditor;
using UnityEngine.UIElements;

namespace Dialogues
{
    public static class DialogueHelper
    {
        public static StyleSheet LoadNodeStyleSheet()
        {
            return AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Dialogues/Styles/DialogueNode.uss");
        }
        
        public static StyleSheet LoadGridStyleSheet()
        {
            return AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/Dialogues/Styles/DialogueGrid.uss");
        }
    }
}