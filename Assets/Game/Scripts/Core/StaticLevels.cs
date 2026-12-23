using System;
using System.Collections.Generic;
using System.Linq;

namespace BlockJam.Core
{
    /// <summary>
    /// The fixed levels, from easiest to hardest. Each comment gives the level number and the
    /// smallest number of drags that clears it, counting one drag as moving a block anywhere it
    /// can reach.
    /// </summary>
    public static class StaticLevels
    {
        public static IReadOnlyList<LevelData> CreateAll() => new[]
        {
            // 1: 3 drags
            Level(75, "RBG", "Red Top 2 2, Blue Left 1 2, Green Right 2 2",
                "AA..",
                "....",
                ".BB.",
                "...C",
                "...C"),

            // 2: 3 drags
            Level(75, "OPY", "Yellow Right 1 2, Orange Top 1 2, Purple Left 0 2",
                "AA..",
                ".A..",
                "...B",
                "...B",
                ".CCC"),

            // 3: 4 drags
            Level(75, "GYOG", "Orange Bottom 1 3, Green Left 2 3, Yellow Right 2 3",
                ".AA.",
                ".AA.",
                "BBC.",
                "BDC.",
                ".DD."),

            // 4: 5 drags
            Level(90, "BOOBG", "Green Left 0 3, Blue Left 3 2, Orange Bottom 2 3",
                ".AABB",
                ".A.BB",
                "....C",
                "DD.EC",
                ".D.EE"),

            // 5: 7 drags
            Level(105, "PGOGO", "Green Bottom 2 2, Orange Right 1 3, Purple Left 2 3",
                ".AAB.",
                "..BB.",
                "CC.DD",
                "CC..D",
                "EEE.."),

            // 6: 5 drags
            Level(90, "YYBPB", "Purple Bottom 2 2, Yellow Right 2 3, Blue Left 1 3",
                "AA...",
                ".BBB.",
                "..CDD",
                "EECDD",
                "E.C.."),

            // 7: 7 drags
            Level(105, "OBORGG", "Red Left 3 3, Blue Bottom 1 2, Orange Top 1 3, Green Right 0 2",
                "AAAB.",
                "C.ABB",
                "CCC.B",
                ".DD.E",
                ".DFFE",
                ".DF.."),

            // 8: 7 drags
            Level(105, "RRYOPP", "Purple Left 0 3, Yellow Bottom 0 3, Red Left 3 2, Orange Top 1 3",
                ".AABB",
                ".AAC.",
                ".D.CC",
                "DD.CE",
                ".FFFE",
                "..F.."),

            // 9: 7 drags
            Level(105, "GBRYGY", "Green Left 2 2, Yellow Right 2 2, Red Bottom 0 2, Blue Bottom 3 2",
                ".AAA.",
                "B...C",
                "BBDCC",
                ".BDC.",
                "E...F",
                "EE.FF"),

            // 10: 9 drags
            Level(120, "RPBBPY", "Blue Right 4 2, Purple Left 3 3, Yellow Bottom 1 3, Red Right 0 3",
                "..AA.",
                ".BBAA",
                ".BB..",
                "CCDDD",
                "ECDF.",
                "E.FFF"),

            // 11: 7 drags
            Level(105, "YPGOPOY", "Orange Right 0 4, Purple Top 1 2, Yellow Bottom 2 2, Green Left 3 3",
                ".ABBC",
                ".AABC",
                "D.EEC",
                "DDD..",
                ".....",
                "FFFGG",
                "FFFGG"),

            // 12: 8 drags
            Level(105, "ORPGOPG", "Green Left 2 4, Purple Right 2 4, Orange Top 0 2, Red Top 3 2",
                ".....",
                "AA.BB",
                "CA.BD",
                "CC.DD",
                "E...F",
                "EEGFF",
                ".EGF."),

            // 13: 9 drags
            Level(120, "BGBYOOY", "Yellow Left 0 4, Blue Right 2 2, Orange Bottom 1 3, Green Top 0 2",
                ".AAA.",
                ".BCA.",
                ".BCCD",
                ".BB.E",
                ".FFEE",
                "FFG..",
                "GGG.."),

            // 14: 9 drags
            Level(120, "BYPPBYO", "Blue Bottom 2 3, Orange Top 1 3, Yellow Right 2 3, Purple Left 1 2",
                ".AAA.",
                "BBCA.",
                "BDCCC",
                "BDEE.",
                "..FE.",
                "..FF.",
                "..GG."),

            // 15: 10 drags
            Level(120, "GYYOOGR", "Yellow Left 4 3, Green Right 4 3, Red Left 2 2, Orange Right 2 2",
                "ABBBC",
                "AABCC",
                "A...C",
                "DEEEF",
                "DDEFF",
                "..G..",
                ".GGG."),

            // 16: 8 drags
            Level(105, "POBBOPYY", "Purple Bottom 3 3, Yellow Left 1 4, Orange Top 1 2, Blue Right 0 4",
                "A.BBC.",
                "AABCC.",
                "A.DDEF",
                "..DDEF",
                ".G.HFF",
                ".GGHHH"),

            // 17: 10 drags
            Level(120, "GGPOBBOG", "Purple Top 2 2, Orange Top 4 2, Blue Bottom 1 2, Green Left 0 2",
                ".A.BBB",
                "CAAAD.",
                "CCEDD.",
                "F....G",
                "FFHHHG",
                "F..HGG"),

            // 18: 10 drags
            Level(120, "OYRGOYRG", "Red Left 0 4, Green Right 0 4, Orange Bottom 0 2, Yellow Bottom 4 2",
                ".AABB.",
                "CCABDD",
                ".CCDD.",
                ".E..F.",
                ".EGHF.",
                "GGGHHH"),

            // 19: 10 drags
            Level(120, "PORRPGOG", "Red Bottom 1 4, Orange Right 0 3, Purple Right 3 3, Green Left 3 3",
                "AA.B..",
                ".CCBB.",
                ".C.DDE",
                "FFFGDE",
                "F.GGG.",
                "...HHH"),

            // 20: 13 drags
            Level(150, "BOGBGOPP", "Blue Bottom 2 3, Purple Left 3 2, Orange Top 3 3, Green Left 0 3",
                ".ABCC.",
                "DABC.E",
                "D.BCEE",
                "DF...E",
                "GFFFHH",
                "GG...."),

            // 21: 10 drags
            Level(120, "YRGGRYPOO", "Red Left 5 2, Yellow Right 5 2, Green Top 0 2, Purple Top 4 2, Orange Left 2 3",
                "AB..CD",
                ".BBCC.",
                ".E..F.",
                "EEEFFF",
                ".G..H.",
                "GGIIHH",
                ".G..H."),

            // 22: 12 drags
            Level(150, "PRORBOPBG", "Orange Left 5 2, Blue Top 3 2, Red Bottom 2 3, Purple Right 4 2, Green Left 0 2",
                "AAA.BB",
                "CA..D.",
                "CEFDDD",
                ".EFFD.",
                "GE...H",
                ".IIIHH",
                ".III.H"),

            // 23: 12 drags
            Level(150, "PYRYGPORG", "Orange Right 2 3, Red Top 2 2, Purple Left 3 3, Green Bottom 1 3, Yellow Left 1 2",
                "..AABC",
                "..ADDC",
                "E.FFD.",
                "EEFF.G",
                "EH.I.G",
                "HHIIIG",
                ".H.I.."),

            // 24: 12 drags
            Level(150, "YGOPYGOPB", "Green Top 3 3, Orange Top 0 3, Yellow Left 1 3, Blue Right 1 3, Purple Bottom 3 2",
                "..AA..",
                "BB..CC",
                "DBEFCG",
                "DDEFGG",
                ".DHIG.",
                ".HHII.",
                "......"),

            // 25: 13 drags
            Level(150, "YYGBOOBPP", "Purple Top 0 2, Yellow Left 3 3, Orange Top 2 3, Green Right 4 2, Blue Right 1 3",
                ".ABBB.",
                "AABBB.",
                "CA.DEE",
                "C.DDDE",
                "FFG.HE",
                "FFG.HH",
                "IIG.H."),

            // 26: 10 drags
            Level(120, "YBYGOOGPP", "Purple Bottom 0 3, Yellow Top 2 4, Orange Bottom 3 2, Green Left 2 3, Blue Right 1 3",
                ".AA..B",
                "CCAABB",
                "C.DDDE",
                ".F.D.E",
                ".FF.GE",
                ".F.HII",
                ".HHHI."),

            // 27: 12 drags
            Level(150, "PGBRPYBYR", "Blue Left 5 2, Purple Right 5 2, Yellow Left 2 3, Green Right 2 3, Red Bottom 2 4",
                "..AB..",
                "AAABBB",
                ".CCDD.",
                ".CEED.",
                "FGGHHI",
                "FGGHHI",
                "......"),

            // 28: 14 drags
            Level(165, "GGPYRPOROY", "Red Bottom 1 2, Green Right 0 3, Purple Top 2 2, Yellow Right 5 3, Orange Left 1 3",
                "ABBB.C",
                "A..DDC",
                "A.DDCC",
                ".E.FF.",
                "EEGF..",
                ".HGII.",
                "HH..II",
                ".HJJJ."),

            // 29: 14 drags
            Level(165, "GPPOORGBRB", "Green Left 4 3, Blue Right 4 2, Orange Top 0 3, Purple Bottom 1 4, Red Right 1 3",
                ".AA...",
                ".BCCC.",
                ".D..CE",
                "FDGG.E",
                "FDGHHE",
                "IIIHH.",
                ".I.JJJ",
                "...JJJ"),

            // 30: 16 drags
            Level(180, "BGBGPYPOYO", "Yellow Left 4 4, Purple Right 4 4, Green Top 0 3, Orange Top 3 3, Blue Bottom 2 3",
                "..AB..",
                "..AB..",
                "CCCDDD",
                "EECDFF",
                "EEGGFF",
                ".HGGI.",
                "HHHIII",
                "..JJ.."),

            // 31: 12 drags
            Level(150, "BOGOYBPGPY", "Green Right 5 3, Blue Bottom 0 2, Purple Top 2 4, Yellow Left 2 3, Orange Left 5 2",
                "..AA..",
                "BBCCC.",
                "DBBEEE",
                "DDDEEE",
                ".FF...",
                ".FGGG.",
                "H...GI",
                "HHJIII"),

            // 32: 14 drags
            Level(165, "BGRRPOBOPG", "Red Right 3 3, Purple Top 0 2, Orange Left 5 2, Green Top 3 3, Blue Bottom 4 2",
                "AABBB.",
                "ACBDD.",
                "ACEDDF",
                "CCEDDF",
                "G.HHI.",
                "G.H.II",
                "GG....",
                "....JJ"),

            // 33: 14 drags
            Level(165, "YGPOYRGROP", "Red Left 5 3, Yellow Right 5 3, Purple Bottom 3 2, Orange Bottom 1 2, Green Top 1 3",
                "AAABBB",
                ".CCDD.",
                ".CCDD.",
                "EEFFGG",
                "E....G",
                "..HH..",
                "..HH..",
                "IIHHJJ"),

            // 34: 14 drags
            Level(165, "BPBOYPGGOY", "Orange Top 4 2, Green Right 5 3, Yellow Top 0 4, Blue Left 4 3, Purple Right 1 3",
                "AAB..C",
                "ABB..C",
                "DDBEFC",
                "D..EF.",
                "..EEFF",
                ".GG...",
                ".HG.II",
                "JHG.II"),

            // 35: 16 drags
            Level(180, "BBYRGORYGPO", "Green Bottom 4 2, Orange Top 4 3, Red Bottom 1 3, Yellow Top 1 2, Purple Right 5 2, Blue Left 1 4",
                "A.B..CC",
                "A.BBBCC",
                "A.D.E..",
                ".DDDEFF",
                "..GGGFF",
                "....HII",
                "..J.HIK",
                "JJJ.HKK"),

            // 36: 14 drags
            Level(165, "BPRYOYPBGGR", "Yellow Left 5 2, Red Right 5 2, Purple Bottom 0 3, Blue Bottom 4 3, Orange Left 0 2, Green Right 0 2",
                "AAA.BBB",
                "A.C.D.B",
                ".E...F.",
                "GEE.FFH",
                "GG...HH",
                "G.....H",
                "IIJJJKK",
                "IIJJJKK"),

            // 37: 16 drags
            Level(180, "PRGOPBYGYOB", "Purple Bottom 0 2, Blue Left 2 4, Red Left 6 2, Green Bottom 2 2, Orange Right 4 4, Yellow Top 1 3",
                "ABBB...",
                "AB.CDD.",
                "AA.C.D.",
                "EEFCGG.",
                "EFFFHG.",
                ".I.HHJJ",
                "IIIH..J",
                ".IKKK.."),

            // 38: 16 drags
            Level(180, "BBYPGOROGRP", "Green Left 4 4, Purple Right 2 4, Orange Left 0 2, Blue Bottom 2 3, Yellow Top 1 4, Red Right 6 2",
                "A..BB..",
                "ACDDBB.",
                "ACD....",
                ".CEEEFF",
                "GG.EHF.",
                "GG..HH.",
                "I.JJ.KK",
                "I.J...K"),

            // 39: 15 drags
            Level(165, "PGBRPGOBRYY", "Orange Left 5 3, Purple Right 5 3, Green Bottom 4 3, Yellow Bottom 0 3, Blue Left 2 3, Red Right 2 3",
                ".AABCC.",
                "DDBBBEE",
                ".DFFFE.",
                ".D.F.E.",
                ".......",
                ".G...H.",
                "GG...HH",
                "IGJJJHK"),

            // 40: 18 drags
            Level(195, "OPYGBYPRGBO", "Orange Bottom 4 2, Purple Bottom 1 3, Green Left 0 3, Yellow Right 2 3, Red Left 4 2, Blue Top 3 2",
                "ABBC.D.",
                "ABECDDD",
                "..EC.D.",
                "FEEGHHH",
                "FFGGHHH",
                "F..I..J",
                "KK.I.JJ",
                "KK.I..."),

            // 41: 14 drags
            Level(165, "PYGGROBYROB", "Orange Right 5 3, Yellow Left 3 3, Green Top 4 3, Purple Bottom 4 3, Red Right 2 3, Blue Top 0 3",
                "....AA.",
                "BBCDDAA",
                ".BCCD..",
                ".B..DEF",
                "..G.HEE",
                ".GG.H.E",
                "IIGJJKK",
                "...JJ.K"),

            // 42: 17 drags
            Level(180, "OGRYRPYPBGB", "Blue Top 1 2, Orange Top 4 2, Green Bottom 4 3, Red Bottom 0 3, Purple Left 2 3, Yellow Right 2 3",
                ".......",
                "ABB.CCD",
                "AAB.CDD",
                "AEBFCGD",
                "EEFFFGG",
                "E.HFI.G",
                "JHH.IIK",
                "J.....K"),

            // 43: 17 drags
            Level(180, "ROGYBOPPRGYR", "Green Right 2 3, Purple Left 3 4, Orange Left 1 2, Yellow Bottom 3 2, Red Top 2 4, Blue Bottom 1 2",
                "A.BBCCC",
                "AD.BE..",
                ".DD.EE.",
                ".FF.EGG",
                "....HGI",
                "JJKKHII",
                "J.KK.I.",
                "..KKLLL"),

            // 44: 18 drags
            Level(195, "YOBPPYBRGGOR", "Yellow Top 3 3, Orange Right 1 2, Purple Left 2 2, Blue Right 5 2, Red Top 0 2, Green Bottom 2 4",
                ".ABCCD.",
                ".ABCDDD",
                "AA.EE..",
                "F.EEGH.",
                "FIIIGHH",
                "FIII.H.",
                ".J.KK.L",
                "JJJKK.L"),

            // 45: 18 drags
            Level(195, "OYBYBRRGOGPP", "Orange Left 3 2, Yellow Right 3 2, Purple Left 0 3, Green Right 0 3, Red Bottom 4 3, Blue Bottom 0 3",
                ".......",
                ".AA.BB.",
                "CAA.BBD",
                "CCE.FDD",
                "GGEHFII",
                "GJEHFKI",
                ".J.H.K.",
                "JJLLLKK"),

            // 46: 16 drags
            Level(180, "BOPOBYYGRRPG", "Green Bottom 0 2, Blue Top 3 3, Purple Right 5 3, Orange Top 1 2, Yellow Bottom 4 2, Red Right 2 3",
                "..AAA..",
                "BBCCCDD",
                ".B.C.D.",
                "EE.FFD.",
                "EG.F.HH",
                ".G.FIII",
                "JGKKLLI",
                "JJ.KLL."),

            // 47: 18 drags
            Level(195, "YOBGYOBRPRPG", "Orange Right 0 4, Yellow Top 2 3, Green Top 5 2, Red Left 2 3, Purple Bottom 2 3, Blue Bottom 5 2",
                ".A.BBBC",
                "AADDEEC",
                "FFFDEG.",
                "..F.EGH",
                "I..JJGG",
                "IIIJKK.",
                "LL.JKK.",
                ".L....."),

            // 48: 18 drags
            Level(195, "PYGBRROGBYOP", "Blue Top 5 2, Green Top 0 2, Orange Left 3 4, Red Right 3 4, Yellow Left 1 2, Purple Right 1 2",
                "AAA.BBB",
                ".AC.DB.",
                ".CCEDD.",
                "FFFEGGG",
                "FFFEGGG",
                "H.....I",
                "H.JKL.I",
                "JJJKLLL"),

            // 49: 19 drags
            Level(195, "BBYORYROGPPG", "Red Right 4 3, Purple Left 5 2, Yellow Bottom 4 2, Orange Top 2 3, Green Left 2 3, Blue Bottom 1 3",
                "AABCC.D",
                "ABBBCED",
                "FF.G.E.",
                "FFGG.EE",
                "FFH.III",
                "JJHHKKK",
                ".J...K.",
                ".....LL"),

            // 50: 20 drags
            Level(210, "OBYPPOYBRRGG", "Green Top 1 2, Yellow Right 3 3, Red Left 4 3, Purple Bottom 1 3, Blue Top 3 3, Orange Left 1 2",
                "....AAA",
                "..BBBC.",
                ".DDBCCC",
                "ED...F.",
                "EDGGFFF",
                ".HHHIJJ",
                "KKHLIIJ",
                ".KLL.IJ")
        };

        /// <param name="seconds">Time limit.</param>
        /// <param name="blockColors">First letter of the colour of block A, B, C and so on.</param>
        /// <param name="gates">Comma separated gates, each as "colour side start length".</param>
        /// <param name="rows">Text map of the board, see <see cref="LevelData.FromMap"/>.</param>
        private static LevelData Level(int seconds, string blockColors, string gates, params string[] rows)
        {
            var colors = new Dictionary<char, BlockColor>();
            for (var i = 0; i < blockColors.Length; i++)
                colors[(char)('A' + i)] = ParseColor(blockColors[i]);

            return LevelData.FromMap(seconds, rows, colors, gates.Split(',').Select(ParseGate).ToArray());
        }

        private static BlockColor ParseColor(char initial)
        {
            foreach (BlockColor color in Enum.GetValues(typeof(BlockColor)))
                if (color.ToString()[0] == initial)
                    return color;
            throw new ArgumentException($"No block colour starts with '{initial}'.", nameof(initial));
        }

        private static Gate ParseGate(string text)
        {
            var parts = text.Trim().Split(' ');
            return new Gate(
                (BlockColor)Enum.Parse(typeof(BlockColor), parts[0]),
                (BoardSide)Enum.Parse(typeof(BoardSide), parts[1]),
                int.Parse(parts[2]),
                int.Parse(parts[3]));
        }
    }
}
