namespace WmsGfxSpriteEditor.History.Tests.TestHelpers
{
    internal static class TestHistoryItem
    {
        public static HistoryItem Create(int spriteIndex)
        {
            return new HistoryItem { OperationType = OperationType.SpritePixelDataSnapshot, SpriteIndex = spriteIndex };
        }

        /// <summary>
        /// Makes a history with an item for each sprite index. The last one is the current item.
        /// </summary>
        public static History CreateHistory(params int[] spriteIndices)
        {
            History history = new();
            foreach (int spriteIndex in spriteIndices)
            {
                history.Add(Create(spriteIndex));
            }

            return history;
        }
    }
}
