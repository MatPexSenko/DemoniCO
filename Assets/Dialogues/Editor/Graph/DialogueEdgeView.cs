using System;
using JetBrains.Annotations;
using UnityEditor.Experimental.GraphView;

namespace Dialogues
{
    public sealed class DialogueEdgeView : Edge
    {
        [UsedImplicitly]
        public DialogueEdgeView()
        {
        }
        
        public string GetInputId()
        {
            return ((DialogueNodeView) this.input.node).GetId();
        }

        public string GetOutputId()
        {
            return ((DialogueNodeView) this.output.node).GetId();
        }

        public int GetOutputIndex()
        {
            return ((DialogueNodeView) this.output.node).IndexOfOutputPort(this.output);
        }
    }
}

// private readonly DialogueNodeView inputNode;
// private readonly DialogueNodeView outputNode;
// private readonly int outputIndex;

// return this.inputNode.GetId();

//
// return this.outputNode.GetId();

// return this.outputIndex;


// public DialogueEdgeView(DialogueNodeView inputNode, DialogueNodeView outputNode, int outputIndex)
// {
//     this.inputNode = inputNode;
//     this.outputNode = outputNode;
//     this.outputIndex = outputIndex;
// }