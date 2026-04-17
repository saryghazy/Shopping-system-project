using System;
using System.Collections.Generic;
using Shopping_system_project.Core;

namespace Shopping_system_project.Logic
{
    public class UndoService
    {
        private readonly Stack<IAction> undoStack = new Stack<IAction>();
        private readonly Stack<IAction> redoStack = new Stack<IAction>();

        public void Save(IAction action)
        {
            if (action == null)
                return;

            undoStack.Push(action);
            redoStack.Clear(); 
        }

        public void Undo()
        {
            if (undoStack.Count == 0)
            {
                Console.WriteLine("Nothing to undo.");
                return;
            }

            var action = undoStack.Pop();
            action.Undo();

            redoStack.Push(action);
        }

        public void Redo()
        {
            if (redoStack.Count == 0)
            {
                Console.WriteLine("Nothing to redo.");
                return;
            }

            var action = redoStack.Pop();
            action.Execute();

            undoStack.Push(action);
        }
    }
}