using WmsGfxSpriteEditor.History;

namespace WmsGfxSpriteEditor.Sprites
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
            sprite.ClearPixelDataDirtyFlag();

            // for undo
            SnapshotPixelData(sprite);

            // execute action that may change pixel data
            actionToExecute();

            // for redo - has sprite data changed?
            if (sprite.IsPixelDataDirty)
            {
                SnapshotPixelData(sprite);
                sprite.ClearPixelDataDirtyFlag();
            }
        }

        /// <summary>
        /// Take a snapshot of the sprite's pixel data, unless the current history item is already the same
        /// </summary>
        /// <param name="sprite">The sprite to snapshot.</param>
        public void SnapshotPixelData(ISprite sprite)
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