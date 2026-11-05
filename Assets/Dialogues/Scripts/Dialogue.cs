using System;
using UnityEngine;

namespace Dialogues
{
    public sealed class Dialogue
    {
        public string CurrentCharacterName => _node.characterName;
        public string CurrentMessage => _node.message;
        public string[] CurrentChoices => _node.choices;
        public Sprite CurrentImage => _node.image;

        private readonly DialogueConfig config;
        private DialogueConfig.Node _node;

        public Dialogue(DialogueConfig config)
        {
            if (config.FindRootNode(out DialogueConfig.Node node))
            {
                this.config = config;
                _node = node;
            }
            else
            {
                throw new Exception("Root node is not found!");
            }
        }

        public bool MoveNext(int choiceIndex)
        {
            return this.config.FindNextNode(
                _node.id,
                choiceIndex,
                out _node
            );
        }
    }
}