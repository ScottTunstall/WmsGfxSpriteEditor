using WmsGfxSpriteEditor.Sprites;

namespace WmsGfxSpriteEditor.Roms.Robotron2084.Shared.Sprites
{
    /// <summary>
    /// Repository for Robotron Blue Label and Tie-Die sprite data.
    /// Provides access to sprite information from the ROM files.
    /// </summary>
    public class RobotronBlueLabelSpriteRepository : ISpriteRepository
    {
        private const int BitsPerPixel = 4;

        private readonly List<SpriteInfo> _sprites = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="RobotronBlueLabelSpriteRepository"/> class.
        /// Automatically loads the predefined Robotron sprite data upon construction.
        /// </summary>
        public RobotronBlueLabelSpriteRepository()
        {
            Load();
        }

        /// <summary>
        /// Gets the total number of sprites available in the repository.
        /// </summary>
        public int Count => _sprites.Count;

        /// <summary>
        /// Gets all available sprites in the repository.
        /// </summary>
        /// <returns>An immutable collection of all sprite information.</returns>
        public IReadOnlyCollection<SpriteInfo> GetAllSprites() => _sprites.AsReadOnly();

        /// <summary>
        /// Retrieves sprite information for a specific index in the repository.
        /// </summary>
        /// <param name="index">The zero-based index of the sprite to retrieve.</param>
        /// <returns>
        /// The <see cref="SpriteInfo"/> object if the index is valid; otherwise, <c>null</c>.
        /// </returns>
        public SpriteInfo? GetSpriteInfoByIndex(int index) => index >= 0 && index < _sprites.Count ? _sprites[index] : null;

        /// <summary>
        /// Populates the repository with predefined Robotron sprite data.
        /// Clears any existing sprites and adds all Robotron sprites with their ROM offsets and dimensions.
        /// </summary>
        /// <remarks>
        /// Sprite data is sourced from https://www.seanriddle.com/robotronsprites.txt
        /// Each sprite entry contains:
        /// - Descriptive name
        /// - Memory offset in the ROM
        /// - Width in bytes (each byte contains 2 pixels)
        /// - Height in pixels
        /// - Bits Per Pixel
        /// All sprites default to linear storage format.
        /// </remarks>
        public void Load()
        {
            _sprites.Clear();

            // Data sourced from https://www.seanriddle.com/robotronsprites.txt
            // Format: Add(name, offset, widthInBytes, height)
            // All sprites use default linear format (isLinear = true)
            Add("familydeath", 1083, 6, 11);
            Add("1000", 1177, 6, 5);
            Add("2000", 1207, 6, 5);
            Add("3000", 1237, 6, 5);
            Add("4000", 1267, 6, 5);
            Add("5000", 1297, 6, 5);
            Add("mommy1", 1375, 4, 14);
            Add("mommy2", 1431, 4, 14);
            Add("mommy3", 1487, 4, 14);
            Add("mommy4", 1543, 4, 14);
            Add("mommy5", 1599, 4, 14);
            Add("mommy6", 1655, 4, 14);
            Add("mommy7", 1711, 4, 14);
            Add("mommy8", 1767, 4, 14);
            Add("mommy9", 1823, 4, 14);
            Add("mommy10", 1879, 4, 14);
            Add("mommy11", 1935, 4, 14);
            Add("mommy12", 1991, 4, 14);
            Add("daddy1", 2095, 5, 13);
            Add("daddy2", 2160, 5, 13);
            Add("daddy3", 2225, 5, 13);
            Add("daddy4", 2290, 5, 13);
            Add("daddy5", 2355, 5, 13);
            Add("daddy6", 2420, 5, 13);
            Add("daddy7", 2485, 5, 13);
            Add("daddy8", 2550, 5, 13);
            Add("daddy9", 2615, 5, 13);
            Add("daddy10", 2680, 5, 13);
            Add("daddy11", 2745, 5, 13);
            Add("daddy12", 2810, 5, 13);
            Add("mikey1", 2923, 3, 11);
            Add("mikey2", 2956, 3, 11);
            Add("mikey3", 2989, 3, 11);
            Add("mikey4", 3022, 3, 11);
            Add("mikey5", 3055, 3, 11);
            Add("mikey6", 3088, 3, 11);
            Add("mikey7", 3121, 3, 11);
            Add("mikey8", 3154, 3, 11);
            Add("mikey9", 3187, 3, 11);
            Add("mikey10", 3220, 3, 11);
            Add("mikey11", 3253, 3, 11);
            Add("mikey12", 3286, 3, 11);
            Add("hulk1", 3357, 7, 16);
            Add("hulk2", 3469, 7, 16);
            Add("hulk3", 3581, 7, 16);
            Add("hulk4", 3693, 7, 16);
            Add("hulk5", 3805, 7, 16);
            Add("hulk6", 3917, 7, 16);
            Add("hulk7", 4029, 7, 16);
            Add("hulk8", 4141, 7, 16);
            Add("hulk9", 4253, 7, 16);
            Add("sphereoid1", 5394, 8, 15);
            Add("sphereoid2", 5514, 8, 15);
            Add("sphereoid3", 5634, 8, 15);
            Add("sphereoid4", 5754, 8, 15);
            Add("sphereoid5", 5874, 8, 15);
            Add("sphereoid6", 5994, 8, 15);
            Add("sphereoid7", 6114, 8, 15);
            Add("sphereoid8", 6234, 8, 15);
            Add("enforcer1", 6378, 5, 11);
            Add("enforcer2", 6433, 5, 11);
            Add("enforcer3", 6488, 5, 11);
            Add("enforcer4", 6543, 5, 11);
            Add("enforcer5", 6598, 5, 11);
            Add("enforcer6", 6653, 5, 11);
            Add("enforcerbullet1", 6724, 4, 7);
            Add("enforcerbullet2", 6752, 4, 7);
            Add("enforcerbullet3", 6780, 4, 7);
            Add("enforcerbullet4", 6808, 4, 7);
            Add("player", 8044, 6, 16);
            Add("brain1", 8561, 7, 16);
            Add("brain2", 8673, 7, 16);
            Add("brain3", 8785, 7, 16);
            Add("brain4", 8897, 7, 16);
            Add("brain5", 9009, 7, 16);
            Add("brain6", 9121, 7, 16);
            Add("brain7", 9233, 7, 16);
            Add("brain8", 9345, 7, 16);
            Add("brain9", 9457, 7, 16);
            Add("brain10", 9569, 7, 16);
            Add("brain11", 9681, 7, 16);
            Add("brain12", 9793, 7, 16);
            Add("laser1", 13758, 3, 1);
            Add("laser2", 13761, 1, 6);
            Add("laser3", 13767, 3, 6);
            Add("laser4", 13785, 3, 6);
            Add("player1", 13851, 4, 12);
            Add("player2", 13899, 4, 12);
            Add("player3", 13947, 4, 12);
            Add("player4", 13995, 4, 12);
            Add("player5", 14043, 4, 12);
            Add("player6", 14091, 4, 12);
            Add("player7", 14139, 4, 12);
            Add("player8", 14187, 4, 12);
            Add("player9", 14235, 4, 12);
            Add("player10", 14283, 4, 12);
            Add("player11", 14331, 4, 12);
            Add("player12", 14379, 4, 12);
            Add("electrode1", 15253, 5, 9);
            Add("electrode2", 15298, 5, 9);
            Add("electrode3", 15343, 5, 9);
            Add("electrode4", 15388, 5, 9);
            Add("electrode5", 15433, 5, 9);
            Add("electrode6", 15478, 5, 9);
            Add("electrode7", 15523, 5, 9);
            Add("electrode8", 15568, 5, 9);
            Add("electrode9", 15613, 5, 9);
            Add("electrode10", 15658, 5, 9);
            Add("electrode11", 15703, 5, 9);
            Add("electrode12", 15748, 5, 9);
            Add("electrode13", 15793, 3, 9);
            Add("electrode14", 15820, 3, 9);
            Add("electrode15", 15847, 3, 9);
            Add("electrode16", 15874, 5, 9);
            Add("electrode17", 15919, 5, 9);
            Add("electrode18", 15964, 5, 9);
            Add("electrode19", 16009, 9, 7);
            Add("electrode20", 16072, 9, 7);
            Add("electrode21", 16135, 9, 7);
            Add("electrode22", 16198, 5, 9);
            Add("electrode23", 16243, 5, 9);
            Add("electrode24", 16288, 5, 9);
            Add("electrode25", 16333, 5, 10);
            Add("electrode26", 16383, 5, 10);
            Add("electrode27", 16433, 5, 10);
            Add("grunt1", 16499, 5, 13);
            Add("grunt2", 16564, 5, 13);
            Add("grunt3", 16629, 5, 13);
            Add("quark1", 20710, 8, 15);
            Add("quark2", 20830, 8, 15);
            Add("quark3", 20950, 8, 15);
            Add("quark4", 21070, 8, 15);
            Add("quark5", 21190, 8, 15);
            Add("quark6", 21310, 8, 15);
            Add("quark7", 21430, 8, 15);
            Add("quark8", 21550, 8, 15);
            Add("quark9", 21670, 8, 15);
            Add("tank1", 21790, 7, 16);
            Add("tank2", 21902, 7, 16);
            Add("tank3", 22014, 7, 16);
            Add("tank4", 22126, 7, 16);
            Add("tankshell", 20466, 4, 7);
            Add("smallfont0", 59947, 2, 5);
            Add("smallfont1", 59958, 2, 5);
            Add("smallfont2", 59969, 2, 5);
            Add("smallfont3", 59980, 2, 5);
            Add("smallfont4", 59991, 2, 5);
            Add("smallfont5", 60002, 2, 5);
            Add("smallfont6", 60013, 2, 5);
            Add("smallfont7", 60024, 2, 5);
            Add("smallfont8", 60035, 2, 5);
            Add("smallfont9", 60046, 2, 5);
            Add("smallfontA", 60119, 2, 5);
            Add("smallfontB", 60130, 2, 5);
            Add("smallfontC", 60141, 2, 5);
            Add("smallfontD", 60152, 2, 5);
            Add("smallfontE", 60163, 2, 5);
            Add("smallfontF", 60174, 2, 5);
            Add("smallfontG", 60185, 2, 5);
            Add("smallfontH", 60196, 2, 5);
            Add("smallfontI", 60207, 2, 5);
            Add("smallfontJ", 60218, 2, 5);
            Add("smallfontK", 60229, 2, 5);
            Add("smallfontL", 60240, 2, 5);
            Add("smallfontM", 60251, 3, 5);
            Add("smallfontN", 60267, 2, 5);
            Add("smallfontO", 60278, 2, 5);
            Add("smallfontP", 60289, 2, 5);
            Add("smallfontQ", 60300, 2, 5);
            Add("smallfontR", 60311, 2, 5);
            Add("smallfontS", 60322, 2, 5);
            Add("smallfontT", 60333, 2, 5);
            Add("smallfontU", 60344, 2, 5);
            Add("smallfontV", 60355, 2, 5);
            Add("smallfontW", 60366, 3, 5);
            Add("smallfontX", 60382, 2, 5);
            Add("smallfontY", 60393, 2, 5);
            Add("smallfontZ", 60404, 2, 5);
            Add("smallfont(", 60415, 2, 5);
            Add("smallfont)", 60426, 2, 5);
            Add("largefont0", 60563, 3, 6);
            Add("largefont1", 60582, 3, 6);
            Add("largefont2", 60601, 3, 6);
            Add("largefont3", 60620, 3, 6);
            Add("largefont4", 60639, 3, 6);
            Add("largefont5", 60658, 3, 6);
            Add("largefont6", 60677, 3, 6);
            Add("largefont7", 60696, 3, 6);
            Add("largefont8", 60715, 3, 6);
            Add("largefont9", 60734, 3, 6);
            Add("largefontA", 60864, 3, 6);
            Add("largefontB", 60883, 3, 6);
            Add("largefontC", 60902, 3, 6);
            Add("largefontD", 60921, 3, 6);
            Add("largefontE", 60940, 3, 6);
            Add("largefontF", 60959, 3, 6);
            Add("largefontG", 60978, 3, 6);
            Add("largefontH", 60997, 3, 6);
            Add("largefontI", 61016, 3, 6);
            Add("largefontJ", 61035, 3, 6);
            Add("largefontK", 61054, 3, 6);
            Add("largefontL", 61073, 3, 6);
            Add("largefontM", 61092, 3, 6);
            Add("largefontN", 61111, 3, 6);
            Add("largefontO", 61130, 3, 6);
            Add("largefontP", 61149, 3, 6);
            Add("largefontQ", 61168, 3, 6);
            Add("largefontR", 61187, 3, 6);
            Add("largefontS", 61206, 3, 6);
            Add("largefontT", 61225, 3, 6);
            Add("largefontU", 61244, 3, 6);
            Add("largefontV", 61263, 3, 6);
            Add("largefontW", 61282, 3, 6);
            Add("largefontX", 61301, 3, 6);
            Add("largefontY", 61320, 3, 6);
            Add("largefontZ", 61339, 3, 6);
            Add("largefont(", 61358, 2, 6);
            Add("largefont)", 61371, 2, 6);
            Add("largefont:", 61383, 1, 5);
            Add("largefontarrowleft", 61403, 3, 6);
        }

        /// <summary>
        /// Adds a sprite to the end of the list. Its index is its position in the list.
        /// </summary>
        /// <param name="name">The descriptive name.</param>
        /// <param name="offset">The offset of the pixel data in the ROM.</param>
        /// <param name="widthInBytes">The width in bytes (each byte contains 2 pixels).</param>
        /// <param name="height">The height in pixels.</param>
        private void Add(string name, int offset, int widthInBytes, int height)
        {
            _sprites.Add(new SpriteInfo(_sprites.Count, name, offset, widthInBytes, height, BitsPerPixel));
        }
    }
}