namespace BlockJam.Core
{
    public enum BoardSide
    {
        Top,
        Bottom,
        Left,
        Right
    }

    /// <summary>
    /// An opening on the edge of the board. Start is the first cell it covers: a column for
    /// Top/Bottom gates, a row for Left/Right gates.
    /// </summary>
    public sealed class Gate
    {
        public BlockColor Color { get; }
        public BoardSide Side { get; }
        public int Start { get; }
        public int Length { get; }

        /// <summary>How many blocks have to leave before the ice on the gate breaks. 0 is a gate without ice.</summary>
        public int Ice { get; }

        public bool IsHorizontal => Side == BoardSide.Top || Side == BoardSide.Bottom;

        /// <summary>One-cell step that leaves the board through this gate.</summary>
        public GridPos Outward
        {
            get
            {
                switch (Side)
                {
                    case BoardSide.Top: return new GridPos(0, 1);
                    case BoardSide.Bottom: return new GridPos(0, -1);
                    case BoardSide.Left: return new GridPos(-1, 0);
                    default: return new GridPos(1, 0);
                }
            }
        }

        public Gate(BlockColor color, BoardSide side, int start, int length, int ice = 0)
        {
            Color = color;
            Side = side;
            Start = start;
            Length = length;
            Ice = ice;
        }

        public bool Covers(int start, int length) => start >= Start && start + length <= Start + Length;
    }
}
