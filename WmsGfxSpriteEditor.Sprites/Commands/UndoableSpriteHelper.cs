using WmsGfxSpriteEditor.History;

namespace WmsGfxSpriteEditor.Sprites.Commands
{
    /// <summary>
    /// Helper class for sprite commands to provide undo/redo support via composition.
    /// </summary>
    internal class UndoableSpriteHelper
    {
        private readonly IHistory _history;

        public UndoableSpriteHelper(IHistory history)
        {
            _history = history ?? throw new ArgumentNullException(nameof(history));
        }

        public void ExecuteActionWithUndoRedo(ISprite sprite, Action actionToExecute)
        {
            // for undo
            SnapshotPixelDataIfChanged(sprite);

            // execute action that may change pixel data
            actionToExecute();

            // for redo
            SnapshotPixelDataIfChanged(sprite);
        }

        /// <summary>
        /// Take a snapshot of the sprite's pixel data, unless the current history item is already the same
        /// </summary>
        /// <param name="sprite"></param>
        public void SnapshotPixelDataIfChanged(ISprite sprite)
        {
            // Only the current item counts. If another sprite has been changed since this one was last saved, this one must be saved
            // again, or undoing its next change would go back to the other sprite instead.
            HistoryItem? currentItem = _history.Last(_ => true);
            UInt128 spriteHash = sprite.GetPixelDataHash();

            bool isAlreadySaved = currentItem?.OperationType == OperationType.SpritePixelDataSnapshot
                && currentItem.SpriteIndex == sprite.SpriteIndex
                && currentItem.PixelDataHash == spriteHash;

            if (!isAlreadySaved)
            {
                _history.Add(HistoryItem.CreateSpritePixelDataChangedHistoryItem(sprite.ClonePixelData(), spriteHash, sprite.SpriteIndex));
            }
        }
    }
}