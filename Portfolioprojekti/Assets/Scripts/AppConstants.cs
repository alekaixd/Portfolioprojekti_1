public static class AppConstants
{
    ///<summary>
    ///The reel names in unity's UI toolkit.
    ///</summary>
    public static string[] UIReelNames = { "Reel1", "Reel2", "Reel3", "Reel4", "Reel5" };

    static private int[] reelArray1 = new int[]
{ 7, 8, 3, 4, 0, 1, 6, 2, 1, 6, 0, 0, 5, 2, 2, 2, 0, 1, 4, 4, 2, 4, 6, 4, 3, 5, 3, 5, 4, 2, 0, 1, 5, 4, 5, 0, 2, 5, 1, 4, 1, 2, 0, 8, 7, 5, 3, 2, 3, 3, 4, 0, 0, 3, 1, 8, 7, 4, 3, 6, 1, 6, 8, 1, 1, 1, 2, 7, 1, 7, 2, 0, 0, 3, 3, 7, 0, 5, 2, 8, 7, 2, 3, 5, 3, 2, 5, 4, 4, 2, 6, 0, 5, 3, 1, 0, 2, 1, 5, 3, 6, 2, 3, 7, 4, 4, 0, 3, 5, 1, 0, 0, 1, 2, 3, 3, 0, 2, 7, 5, 4, 2, 0, 1, 1, 3, 1, 0, 3, 7, 1};
    static private int[] reelArray2 = new int[]
{ 4, 8, 1, 0, 6, 2, 2, 8, 6, 3, 6, 4, 3, 0, 2, 2, 2, 1, 4, 5, 2, 1, 5, 0, 2, 4, 3, 2, 2, 2, 3, 8, 5, 1, 7, 4, 0, 3, 0, 4, 8, 3, 3, 7, 2, 7, 1, 5, 3, 4, 1, 3, 1, 2, 3, 4, 1, 0, 3, 3, 3, 4, 1, 4, 7, 0, 0, 0, 1, 5, 2, 1, 3, 1, 2, 0, 5, 8, 7, 0, 7, 1, 2, 6, 7, 5, 1, 2, 0, 6, 3, 4, 0, 0, 1, 0, 5, 8, 2, 1, 2, 1, 1, 1, 0, 0, 5, 0, 8, 0, 0, 1, 2, 4, 3, 6, 3, 3, 3, 2, 5, 3};
    static private int[] reelArray3 = new int[]
{ 5, 1, 3, 2, 5, 1, 0, 8, 0, 3, 5, 3, 7, 0, 3, 6, 2, 1, 5, 4, 1, 7, 0, 4, 3, 8, 1, 1, 1, 2, 5, 3, 7, 7, 2, 2, 3, 0, 7, 0, 3, 5, 3, 5, 7, 3, 0, 6, 7, 3, 3, 2, 1, 2, 4, 2, 1, 3, 8, 3, 0, 0, 0, 2, 1, 4, 3, 2, 2, 4, 1, 4, 1, 1, 0, 0, 7, 6, 6, 4, 4, 6, 3, 6, 1, 4, 1, 2, 6, 6, 8, 2, 1, 0, 8, 2, 2, 4, 1, 3, 0, 5, 3, 1, 2, 8, 0, 7, 3, 3, 2, 0, 0, 1, 0, 0, 7, 1, 2, 0, 2, 2};
    static private int[] reelArray4 = new int[]
{ 5, 6, 5, 0, 2, 3, 6, 1, 6, 4, 7, 3, 0, 6, 2, 0, 8, 4, 2, 0, 0, 6, 1, 3, 1, 4, 1, 1, 8, 3, 0, 8, 4, 6, 1, 2, 0, 2, 3, 6, 1, 3, 4, 0, 3, 7, 7, 2, 4, 2, 5, 2, 3, 4, 2, 2, 3, 1, 6, 2, 3, 8, 3, 1, 5, 2, 2, 1, 1, 2, 3, 3, 0, 2, 3, 2, 3, 0, 1, 1, 5, 6, 4, 0, 2, 1, 7, 3, 5, 7, 0, 4, 6, 0, 0, 0, 3, 5, 1, 4, 6, 1, 0, 1, 0, 6 };
    static private int[] reelArray5 = new int[]
{ 0, 3, 6, 1, 6, 4, 6, 5, 0, 6, 6, 7, 0, 2, 3, 2, 0, 7, 3, 1, 3, 5, 3, 4, 2, 2, 2, 0, 0, 7, 6, 1, 2, 6, 8, 3, 2, 0, 6, 6, 6, 3, 8, 4, 6, 4, 4, 3, 3, 2, 2, 4, 5, 0, 5, 2, 4, 0, 1, 7, 4, 6, 0, 4, 3, 0, 0, 5, 1, 0, 1, 1, 1, 3, 4, 8, 6, 2, 7, 8, 3, 1, 1, 7, 3, 1, 6, 2, 7, 1, 7, 5, 2, 7, 8, 6, 5, 1, 7 };

    ///<summary>
    ///An array of arrays that holds all of the reel icons. Icon indexes go from 0 to 8.
    ///</summary>
    static public int[][] reelArrays = new int[][] { reelArray1, reelArray2, reelArray3, reelArray4, reelArray5 };

    static private int[] bonusReelArray1 = new int[]
{ 7, 4, 5, 4, 4, 6, 4, 4, 8, 5, 6, 4, 4, 5, 8, 5, 7, 7, 8, 4, 4, 6, 7, 4, 5 };
    static private int[] bonusReelArray2 = new int[]
{ 4, 4, 4, 6, 6, 8, 5, 5, 4, 8, 4, 5, 4, 5, 7, 4, 4, 5, 4, 4, 6, 8 };
    static private int[] bonusReelArray3 = new int[]
{ 8, 8, 4, 4, 5, 4, 7, 4, 6, 4, 4, 4, 4, 8, 5, 5, 4, 5, 7, 8, 7, 7, 6, 4, 6, 8, 5, 8 };
    static private int[] bonusReelArray4 = new int[]
{ 4, 7, 8, 8, 7, 5, 4, 5, 6, 4, 5, 4, 4, 4, 4, 8, 8, 6, 4, 4, 6, 5, 5, 4 };
    static private int[] bonusReelArray5 = new int[]
{ 4, 4, 6, 7, 4, 4, 7, 5, 6, 4, 7, 8, 7, 5, 5, 4, 4, 5, 5, 4, 6, 4, 4 };

    ///<summary>
    ///An array of arrays that holds all of the bonus game reel icons. Icon indexes go from 4 to 8.
    ///</summary>
    static public int[][] bonusReelArrays = new int[][] { bonusReelArray1, bonusReelArray2, bonusReelArray3, bonusReelArray4, bonusReelArray5 };

    ///<summary>
    ///Holds the paylines. 0 means top row, 1 means middle row and 2 means bottom row
    ///</summary>
    static public int[][] paylines = new int[][] {
        new int[] { 0, 0, 0, 0, 0 },
        new int[] { 1, 1, 1, 1, 1 },
        new int[] { 2, 2, 2, 2, 2 },
        new int[] { 0, 1, 2, 1, 0 },
        new int[] { 2, 1, 0, 1, 2 },
        new int[] { 0, 0, 1, 2, 2 },
        new int[] { 2, 2, 1, 0, 0 },
        new int[] { 1, 2, 2, 2, 1 },
        new int[] { 1, 0, 0, 0, 1 },
        new int[] { 2, 1, 1, 1, 0 },
        new int[] {0, 1, 1, 1, 2}};

    ///<summary>
    ///Holds arrays of how much the player wins with how many icons they get in a row.
    ///</summary>
    static public int[,] paytable = {
        {0, 0, 5, 30, 75},  {0, 0, 5, 30, 75}, {0, 0, 5, 30, 75}, {0, 0, 5, 30, 75},
        {0, 0, 15, 50, 200}, {0, 0, 25, 75, 300},
        {0, 5, 50, 300, 1000},    {0, 0, 0, 0, 0}, {0, 0, 0, 0, 5000}};

    ///<summary>
    ///Array of how many free spins the player gets with x amount of wilds in a row.
    ///</summary>
    static public int[] freeSpins = { 0, 0, 5, 15, 30 };
}
